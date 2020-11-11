using System;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Firebase.Database;
using Android.Gms.Maps;
using Android.Gms.Location;
using Android.Locations;
using System.Reactive.Subjects;
using Android.Gms.Common;
using System.Reactive.Linq;
using System.Threading;
using Android.Gms.Maps.Model;
using Android.Graphics;
using System.Globalization;
using System.Reactive.Concurrency;
using AndroidX.ConstraintLayout.Widget;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(TransferRequestsMonitorActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class TransferInProgressDriverActivity : AbstractActivity, ITransferInProgressActivity, IOnMapReadyCallback, ICurrentLocationListener
	{
		private CustomMapFragment mapFragment;
		private GoogleMap mMap;

		private Query FirebaseCheckForInProgressTransferRequestsQuery;
		private IValueEventListener FirebaseInProgressTransferRequestsEventListener;

		private LocationManager locationManager;
		private Subject<Location> currentLocationSubject;
		private IObservable<Location> currentLocationObservable;
		private IDisposable currentLocationSubscription;

		private Android.Locations.ILocationListener networkLocationListener;
		private Android.Locations.ILocationListener gpsLocationListener;
		private FusedLocationProviderClient fusedLocationProviderClient;
		private LocationCallbackBase fusedLocationProviderListener;

		private Subject<TransferRequestInProgressLocationModel> HeartBeatSubject;
		private IObservable<TransferRequestInProgressLocationModel> HeartBeatObservable;
		private IDisposable HeartBeatSubscription;

		private TransferRequestInProgressLocationModel DriverLatestLocation;
		private TransferRequestInProgressLocationModel ClientLatestLocation;

		private Marker ClientMarker;
		private Marker DriverMarker;

		private DatabaseReference FirebaseTransferInProgressClientLocationDatabaseReference;
		private IValueEventListener FirebaseTransferInProgressClientLocationChangeEventListener;

		private Subject<string> TransferRequestInProgressClientLocationSubject;
		private IObservable<string> TransferRequestInProgressClientLocationObservable;
		private IDisposable TransferRequestInProgressClientLocationSubscription;

		private DatabaseReference FirebaseStatusDatabaseReference;
		private IValueEventListener FirebaseStatusChangeEventListener;

		private float defaultZoomLevel = 15f;

		private Snackbar MessageSnackBar { get; set; }

		private string CurrentTransferInProgressKey;

		private AlertDialog TransferRequestInProgressDialog;

		private int TransferRequestNoClientResponseEllapsedTime = default(int);

		private bool HasZoomedAfterBothLocationUpdates = false;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

            //Set the locale
            //base.SetLocale();

            SetContentView(Resource.Layout.activity_transfer_in_progress_driver);

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				View titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Transfer In Progress";
				this.SupportActionBar.CustomView = titleBarView;
			}
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
            Bundle existingExtras = this.Intent.Extras ?? new Bundle();
            existingExtras.PutString("CurrentTransferInProgressKey", this.CurrentTransferInProgressKey);
            this.Intent.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void Init()
		{
            if (!string.IsNullOrEmpty(this.Intent.GetStringExtra("RequestKey")))
            {
                this.CurrentTransferInProgressKey = this.Intent.GetStringExtra("RequestKey");
            }

            if (this.CurrentTransferInProgressKey == null)
            {
                Finish();
            }

            mapFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.transfer_in_progress_driver_map_container) as CustomMapFragment;
			ParentView = FindViewById<ConstraintLayout>(Resource.Id.transfer_in_progress_driver_constraint);
			if (mMap == null)
			{
				mapFragment?.GetMapAsync(this);
			}
			else
			{
				CheckForInProgressTransferRequests();
			}
		}

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			mMap = googleMap;

			CheckForInProgressTransferRequests();
		}

		private void CheckForInProgressTransferRequests()
		{
			if (FirebaseInProgressTransferRequestsEventListener != null)
			{
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);
			}

			if (FirebaseCheckForInProgressTransferRequestsQuery == null)
			{
				FirebaseCheckForInProgressTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
										.GetReference("TransferRequests")
										.Child(this.CurrentTransferInProgressKey).Child("Status");
			}

			FirebaseInProgressTransferRequestsEventListener = new FirebaseTransferRequestInProgressEventListener(this,Enums.TransferInProgressMode.Driver);

			FirebaseCheckForInProgressTransferRequestsQuery.AddListenerForSingleValueEvent(FirebaseInProgressTransferRequestsEventListener);
		}

		public void HandleCheckForInProgressTransferRequests(bool? inprogressTransferRequest)
		{
			if (FirebaseInProgressTransferRequestsEventListener != null)
			{
				//Remove the InProgressListener
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);
			}

			if (inprogressTransferRequest != null && inprogressTransferRequest == true)
			{
				InitTransferInProgressFlow();
			}
			else
			{
				this.TransferRequestInProgressDialog?.Dismiss();
				this.TransferRequestInProgressDialog = UIHelper.GetAlert(this, "In Progress Transfer Request", "No In Progress Transfer Request Found or the Status has changed!");
				this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferInProgressDriverAlertDialogListener(this, null));
				this.TransferRequestInProgressDialog.SetCancelable(false);
				this.TransferRequestInProgressDialog.Show();
			}
		}

		private void HandleTransferRequestInProgressDialogSelection(Enums.TransferRequestStatus? action)
		{
			if (action == null || action == Enums.TransferRequestStatus.UserCanceled)
			{
				DisposeSubscriptions();
				Finish();
			}
			else if (action == Enums.TransferRequestStatus.DriverCanceled)
			{
				(new UpdateTransferRequestStatusTask(this, this.CurrentTransferInProgressKey, Enums.TransferRequestStatus.DriverCanceled,Enums.TransferInProgressMode.Driver))
					.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private void HandleSnackBarClick()
		{
			(new UpdateTransferRequestStatusTask(this, this.CurrentTransferInProgressKey, Enums.TransferRequestStatus.Completed, Enums.TransferInProgressMode.Driver))
				.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void InitTransferInProgressFlow()
		{
			if (InitializeLocationManager())
			{
				RequestLocationUpdates();
				RequestClientLocationUpdates();
				RequestTransferRequestStatusUpdates();
				CreateHeartBeat();
			}
		}

		private void CreateHeartBeat()
		{
			this.HeartBeatSubject = new Subject<TransferRequestInProgressLocationModel>();

			Func<Exception, IObservable<TransferRequestInProgressLocationModel>> heartBeatExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					if (this.DriverLatestLocation != null)
					{
						string clientLatestLocationString = string.Format("{0}-{1}", this.DriverLatestLocation.LatestLocation.Latitude.ToString(), this.DriverLatestLocation.LatestLocation.Longitude.ToString());

						FirebaseTransferRequestInProgressUpdateLocationPostTask updateClientLocationTask = new FirebaseTransferRequestInProgressUpdateLocationPostTask(this.CurrentTransferInProgressKey, clientLatestLocationString, Enums.TransferInProgressMode.Driver);
						updateClientLocationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
					}
					return this.HeartBeatObservable;
				}
				else
				{
					DisposeHeartBeatSubscriptions();
					return System.Reactive.Linq.Observable.Empty<TransferRequestInProgressLocationModel>();
				}
			};

			this.HeartBeatObservable = this.HeartBeatSubject.AsObservable().Timeout(TimeSpan.FromSeconds(29)).Catch(heartBeatExceptionHandler);
		}

		private void RequestClientLocationUpdates()
		{
			CreateTransferRequestInProgressSubscription(this.CurrentTransferInProgressKey);

			//Subscribe to Firebase to listen for updates on the Transfer Request In Progress
			//Any update comes push it to the local subject!
			if (FirebaseTransferInProgressClientLocationChangeEventListener != null)
			{
				FirebaseTransferInProgressClientLocationDatabaseReference?.RemoveEventListener(FirebaseTransferInProgressClientLocationChangeEventListener);
			}

			FirebaseTransferInProgressClientLocationDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference("TransferRequests")
					.Child(this.CurrentTransferInProgressKey).Child("ClientLocation");

			FirebaseTransferInProgressClientLocationChangeEventListener = new FirebaseTransferRequestInProgressLocationChangeEventListener(this);

			FirebaseTransferInProgressClientLocationDatabaseReference.AddValueEventListener(FirebaseTransferInProgressClientLocationChangeEventListener);
		}

		private void CreateTransferRequestInProgressSubscription(string key)
		{
			DisposeTransferRequestInProgressSubscriptions();

			this.TransferRequestInProgressClientLocationSubject = new Subject<string>();

			Func<Exception, IObservable<string>> myExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					//if the client's location has not updated or is null after one minute show message - options "keep waiting the client.." - cancel!
					if (this.ClientLatestLocation == null || ((DroidUtils.GetCurrentLocalDateTime() - this.ClientLatestLocation.LatestUpdate).TotalMinutes >= 1))
					{
						Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
						{
							TransferRequestNoClientResponseEllapsedTime += 1;

							string message = string.Format("{0} minute(s) passed and the client's location has not been updated. Do you want to cancel the request?", TransferRequestNoClientResponseEllapsedTime);

							if (this.TransferRequestInProgressDialog == null)
							{
								this.TransferRequestInProgressDialog = UIHelper.GetAlert(this, "Transfer Request in Progress", message);
								this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "Cancel", new TransferInProgressDriverAlertDialogListener(this, Enums.TransferRequestStatus.DriverCanceled));
								this.TransferRequestInProgressDialog.SetCancelable(false);
								this.TransferRequestInProgressDialog.Show();
							}
							else
							{
								this.TransferRequestInProgressDialog.SetMessage(message);
								if (!this.TransferRequestInProgressDialog.IsShowing)
								{
									this.TransferRequestInProgressDialog.Show();
								}
							}
						});
					}
					return this.TransferRequestInProgressClientLocationObservable;
				}
				else
				{
					DisposeTransferRequestInProgressSubscriptions();
					return System.Reactive.Linq.Observable.Empty<string>();
				}
			};

			this.TransferRequestInProgressClientLocationObservable = this.TransferRequestInProgressClientLocationSubject.AsObservable()
			.Timeout(TimeSpan.FromMinutes(1))
			.Catch(myExceptionHandler);

			this.TransferRequestInProgressClientLocationSubscription = this.TransferRequestInProgressClientLocationObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					this.TransferRequestInProgressDialog?.Dismiss();

					//Reset the timer
					TransferRequestNoClientResponseEllapsedTime = default(int);

					string lat = response.Split("-")[0];
					string lng = response.Split("-")[1];
					LatLng clientsLocation = new LatLng(latitude: double.Parse(lat.Replace(',', '.'), CultureInfo.InvariantCulture), longitude: double.Parse(lng.Replace(',', '.'), CultureInfo.InvariantCulture));

					Location clientsLatestLocation = new Location("")
					{
						Latitude = clientsLocation.Latitude,
						Longitude = clientsLocation.Longitude
					};

					this.ClientLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = clientsLatestLocation };

					ZoomOutAfterClientFirstLocation();

					AddMarkerOnMap(Enums.TransferInProgressMode.Client, clientsLocation);

					//if the client's latest location and the driver's latest location difference is for some time less than five 25 meters ask the driver to complete the Transfer Request
					float? distance = EvaluateDriverAndClientDistance();
					if (distance != null)
					{
						string distanceInKm = ((decimal)(distance / 1000.0)).ToString("N1", CultureInfo.InvariantCulture);

						if ((int)distance <= 25)
						{
							this.TransferRequestInProgressDialog?.Dismiss();

							string message = "You are less than 25 meters away from the client - Complete the request?";
							//Show snackbar
							if (this.MessageSnackBar == null)
							{
								this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
								this.MessageSnackBar.SetActionTextColor(Color.White);
								this.MessageSnackBar.Show();
							}
							else
							{
								TextView snackbarTextView = this.MessageSnackBar.View.FindViewById<TextView>(Resource.Id.snackbar_text);
								if (snackbarTextView != null)
								{
									this.MessageSnackBar.SetText(message);
								}
							}

							this.MessageSnackBar.SetAction("OK", new SnackBarClickListener(this));
						}
						else if (distance <= 3000)
						{
							string message = null;
							if (distance >= 1000 && distance <= 3000)
							{
								message = $"Client is less than {distanceInKm} Km away";
							}
							else if (distance < 1000)
							{
								int distanceInMeters = (int)(Math.Floor((decimal)distance));

								message = $"Client is {distanceInMeters} meters away";
							}

							//Show snackbar
							if (this.MessageSnackBar == null)
							{
								this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
								this.MessageSnackBar.SetActionTextColor(Color.White);
								this.MessageSnackBar.Show();
							}
							else
							{
								TextView snackbarTextView = this.MessageSnackBar.View.FindViewById<TextView>(Resource.Id.snackbar_text);
								if (snackbarTextView != null && snackbarTextView.Text != message)
								{
									this.MessageSnackBar.SetText(message);
								}
							}
						}
					}
				});
		}

		private void ZoomOutAfterClientFirstLocation()
		{
			if (this.HasZoomedAfterBothLocationUpdates)
			{
				return;
			}

			if (this.DriverLatestLocation != null && this.ClientLatestLocation != null)
			{
				LatLngBounds.Builder builder = new LatLngBounds.Builder();

				builder.Include(new LatLng(this.ClientLatestLocation.LatestLocation.Latitude, this.ClientLatestLocation.LatestLocation.Longitude));
				builder.Include(new LatLng(this.DriverLatestLocation.LatestLocation.Latitude, this.DriverLatestLocation.LatestLocation.Longitude));

				LatLngBounds bounds = builder.Build();
				try
				{
					//Zoom out so that the route is visible
					int padding = 150; // offset from edges of the map in pixels
					CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngBounds(bounds, padding);
					mMap?.AnimateCamera(cameraUpdate);
				}
				catch (Exception ex)
				{
					Exception lks = ex;
				}

				this.HasZoomedAfterBothLocationUpdates = true;
			}
		}

		private float? EvaluateDriverAndClientDistance()
		{
			if (this.DriverLatestLocation != null && this.ClientLatestLocation != null)
			{
				float distanceInMetres = this.DriverLatestLocation.LatestLocation.DistanceTo(this.ClientLatestLocation.LatestLocation);
				return distanceInMetres;
			}
			return null;
		}

		private void RequestTransferRequestStatusUpdates()
		{
			//Subscribe to Firebase to listen for updates on the Transfer Request Status			
			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}

			FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference("TransferRequests")
					.Child(this.CurrentTransferInProgressKey).Child("Status");

			FirebaseStatusChangeEventListener = new FirebaseTransferRequestInProgressStatusChangeListener(this, this.CurrentTransferInProgressKey);

			FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
		}

		private void HandleCurrentLocation(Location location)
		{
			string driverLatestLocationString = string.Format("{0}-{1}", location.Latitude.ToString(), location.Longitude.ToString());

			if (this.DriverLatestLocation == null)
			{
				CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(new LatLng(location.Latitude, location.Longitude), defaultZoomLevel);
				mMap?.MoveCamera(cameraUpdate);
			}

			Location driverLatestLocation = new Location("");
			driverLatestLocation.Latitude = location.Latitude;
			driverLatestLocation.Longitude = location.Longitude;

			this.DriverLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = driverLatestLocation };

			AddMarkerOnMap(Enums.TransferInProgressMode.Driver, new LatLng(latitude: location.Latitude, longitude: location.Longitude));

			FirebaseTransferRequestInProgressUpdateLocationPostTask updateClientLocationTask = new FirebaseTransferRequestInProgressUpdateLocationPostTask(this.CurrentTransferInProgressKey, driverLatestLocationString, Enums.TransferInProgressMode.Driver);
			updateClientLocationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void AddMarkerOnMap(Enums.TransferInProgressMode mode, LatLng setLatLng)
		{
			Func<MarkerOptions> GetMarkerOptions = () =>
			{
				MarkerOptions currentlocationMarkerOptions = new MarkerOptions();
				currentlocationMarkerOptions.SetPosition(setLatLng);

				Bitmap smallMarker = Bitmap.CreateScaledBitmap(BitmapFactory.DecodeResource(this.Resources, mode == Enums.TransferInProgressMode.Client ? Resource.Drawable.client_inprogress : Resource.Drawable.taxi_inprogress), 125, 125, false);
				BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);

				currentlocationMarkerOptions.SetIcon(smallMarkerIcon);
				currentlocationMarkerOptions.Draggable(false);

				return currentlocationMarkerOptions;
			};

			if (mode == Enums.TransferInProgressMode.Client)
			{
				if (this.ClientMarker == null)
				{
					this.ClientMarker = mMap?.AddMarker(GetMarkerOptions());
				}
				else
				{
					this.ClientMarker.Position = setLatLng;
				}
			}
			else
			{
				if (this.DriverMarker == null)
				{
					this.DriverMarker = mMap?.AddMarker(GetMarkerOptions());
				}
				else
				{
					this.DriverMarker.Position = setLatLng;
				}
			}
		}

		private void DisposeHeartBeatSubscriptions()
		{
			this.HeartBeatSubject?.Dispose();
			this.HeartBeatSubject = null;
			this.HeartBeatObservable = null;
			this.HeartBeatSubscription?.Dispose();
			this.HeartBeatSubscription = null;
		}

		private void DisposeSubscriptions()
		{
			DisposeLocationSubscriptions();

			DisposeTransferRequestInProgressSubscriptions();

			DisposeHeartBeatSubscriptions();

			if (FirebaseInProgressTransferRequestsEventListener != null)
			{
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);
			}

			if (FirebaseTransferInProgressClientLocationChangeEventListener != null)
			{
				FirebaseTransferInProgressClientLocationDatabaseReference?.RemoveEventListener(FirebaseTransferInProgressClientLocationChangeEventListener);
			}
			FirebaseTransferInProgressClientLocationChangeEventListener = null;

			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}

			FirebaseStatusChangeEventListener = null;

			networkLocationListener = null;
			gpsLocationListener = null;
			fusedLocationProviderListener = null;
			fusedLocationProviderClient = null;

			ClientMarker?.Remove();
			ClientMarker = null;

			DriverMarker?.Remove();
			DriverMarker = null;

			TransferRequestInProgressDialog?.Dismiss();
			TransferRequestInProgressDialog = null;

			MessageSnackBar?.Dismiss();
			MessageSnackBar = null;

			DriverLatestLocation = null;
			ClientLatestLocation = null;

			TransferRequestNoClientResponseEllapsedTime = default(int);
		}

		public void HandleStatusUpdate(Enums.TransferRequestStatus newStatus, bool failed)
		{
			if (!failed)
			{
				if (newStatus == Enums.TransferRequestStatus.Completed)
				{
					Finish();
				}
				else if (newStatus == Enums.TransferRequestStatus.DriverCanceled)
				{
					Finish();
				}
			}
		}

		public void RequestLocationUpdates()
		{
			DisposeLocationSubscriptions();

			this.currentLocationSubject = new Subject<Location>();
			this.currentLocationObservable = this.currentLocationSubject.AsObservable();

			this.currentLocationSubscription = this.currentLocationObservable
				.Throttle(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsCurrentLocationDuration))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => { HandleCurrentLocation(obj); });

			//NetworkLocation Listener
			networkLocationListener = new NetworkLocationListener(this);
			locationManager?.RequestLocationUpdates(LocationManager.NetworkProvider, 0, 0f, networkLocationListener);

			//GPS Location Listener
			gpsLocationListener = new GPSLocationListener(this);
			locationManager?.RequestLocationUpdates(LocationManager.GpsProvider, 0, 0f, gpsLocationListener);

			//Google API-Fused Location API
			GoogleApiAvailability apiAvailability = GoogleApiAvailability.Instance;
			int resultCode = apiAvailability.IsGooglePlayServicesAvailable(this);
			if (resultCode == ConnectionResult.Success)
			{
				this.fusedLocationProviderClient = LocationServices.GetFusedLocationProviderClient(this);
				this.fusedLocationProviderListener = new FusedLocationListener(this);
				this.fusedLocationProviderClient.RequestLocationUpdates(new LocationRequest(), this.fusedLocationProviderListener, null);
			}
		}

		public void HandleTransferInProgressOtherLocationChange(string clientLocationString)
		{
			this.TransferRequestInProgressClientLocationSubject.OnNext(clientLocationString);
		}

		public void HandleTransferRequestInProgressStatusChange(string status, string key)
		{
			TransferRequest transferRequestModel = TransferRequestModelsFactory.FromFirebaseObject(status, key);

			string message = null;

			if (transferRequestModel.Status == Enums.TransferRequestStatus.InProgress)
			{

			}
			else if (transferRequestModel.Status == Enums.TransferRequestStatus.UserCanceled)
			{
				message = "The client canceled the request!";
			}

			if (!string.IsNullOrEmpty(message))
			{
				if (this.TransferRequestInProgressDialog == null)
				{
					this.TransferRequestInProgressDialog = UIHelper.GetAlert(this, "Transfer Request in Progress", message);
					this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferInProgressDriverAlertDialogListener(this, transferRequestModel.Status));
					this.TransferRequestInProgressDialog.SetCancelable(false);
					this.TransferRequestInProgressDialog.Show();
				}
				else
				{
					this.TransferRequestInProgressDialog.SetMessage(message);
					if (!this.TransferRequestInProgressDialog.IsShowing)
					{
						this.TransferRequestInProgressDialog.Show();
					}
				}
			}
		}

		public void LocationUpdate(Location location)
		{
			currentLocationSubject?.OnNext(location);
		}

		public bool InitializeLocationManager()
		{
			if (locationManager == null)
			{
				locationManager = this.GetSystemService(Context.LocationService) as LocationManager;
			}

			if (locationManager != null)
			{
				if (!locationManager.IsProviderEnabled(LocationManager.GpsProvider))
				{
					UIHelper.ShowSnackBar(this, GetString(Resource.String.no_gps_message), Snackbar.LengthLong);
					return false;
				}
			}
			else
			{
				return false;
			}

			return true;
		}

		public void DisposeLocationSubscriptions()
		{
			if (networkLocationListener != null)
			{
				locationManager?.RemoveUpdates(networkLocationListener);
				this.networkLocationListener = null;
			}

			if (gpsLocationListener != null)
			{
				locationManager?.RemoveUpdates(gpsLocationListener);
				this.gpsLocationListener = null;
			}

			if (fusedLocationProviderClient != null && fusedLocationProviderListener != null)
			{
				fusedLocationProviderClient.RemoveLocationUpdates(fusedLocationProviderListener);
				this.fusedLocationProviderListener = null;
			}

			this.currentLocationSubscription?.Dispose();
			this.currentLocationObservable = null;
			this.currentLocationSubject?.Dispose();
		}

		public void DisposeTransferRequestInProgressSubscriptions()
		{
			this.TransferRequestInProgressClientLocationSubject?.Dispose();
			this.TransferRequestInProgressClientLocationSubject = null;

			this.TransferRequestInProgressClientLocationObservable = null;

			this.TransferRequestInProgressClientLocationSubscription?.Dispose();
			this.TransferRequestInProgressClientLocationSubscription = null;
		}
		
		private class TransferInProgressDriverAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<TransferInProgressDriverActivity> weakActivity;
			private Enums.TransferRequestStatus? action;

			public TransferInProgressDriverAlertDialogListener(TransferInProgressDriverActivity activity, Enums.TransferRequestStatus? status)
			{
				this.weakActivity = new WeakReference<TransferInProgressDriverActivity>(activity);
				this.action = status;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out TransferInProgressDriverActivity activity);
				activity?.HandleTransferRequestInProgressDialogSelection(this.action);
			}
		}

		private class SnackBarClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<TransferInProgressDriverActivity> weakActivity;

			public SnackBarClickListener(TransferInProgressDriverActivity activity)
			{
				this.weakActivity = new WeakReference<TransferInProgressDriverActivity>(activity);
			}

			public void OnClick(View v)
			{
				this.weakActivity.TryGetTarget(out TransferInProgressDriverActivity activity);
				activity?.HandleSnackBarClick();
			}
		}
	}
}