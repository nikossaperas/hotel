using System;
using System.Collections.Generic;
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
using System.Linq;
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
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class TransferInProgressClientActivity : AbstractActivity, ITransferInProgressActivity, IOnMapReadyCallback, ICurrentLocationListener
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

		private Marker ClientMarker;
		private Marker DriverMarker;

		private string CurrentTransferInProgressKey;

		private DatabaseReference FirebaseTransferInProgressDriverLocationDatabaseReference;
		private IValueEventListener FirebaseTransferInProgressDriverLocationChangeEventListener;

		private Query FirebaseCheckForInstallationIdTransferRequestsQuery;
		private IValueEventListener FirebaseInstallationIdTransferRequestsChildEventListener;

		private Subject<string> TransferRequestInProgressDriverLocationSubject;
		private IObservable<string> TransferRequestInProgressDriverLocationObservable;
		private IDisposable TransferRequestInProgressDriverLocationSubscription;

		private Subject<TransferRequestInProgressLocationModel> HeartBeatSubject;
		private IObservable<TransferRequestInProgressLocationModel> HeartBeatObservable;
		private IDisposable HeartBeatSubscription;

		private AlertDialog TransferRequestInProgressDialog;

		private TransferRequestInProgressLocationModel DriverLatestLocation;
		private TransferRequestInProgressLocationModel ClientLatestLocation;

		private DatabaseReference FirebaseStatusDatabaseReference;
		private IValueEventListener FirebaseStatusChangeEventListener;

		private float defaultZoomLevel = 15f;

		private Snackbar MessageSnackBar { get; set; }

		private int TransferRequestNoDriverResponseEllapsedTime = default(int);

		private bool HasZoomedAfterBothLocationUpdates = false;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

            //Set the locale
            //base.SetLocale();

            SetContentView(Resource.Layout.activity_transfer_in_progress_client);

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Transfer In Progress";
				this.SupportActionBar.CustomView = titleBarView;
			}
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
            var existingExtras = this.Intent.Extras ?? new Bundle();
            existingExtras.PutString("CurrentTransferInProgressKey", this.CurrentTransferInProgressKey);
            this.Intent.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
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
            
            mapFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.transfer_in_progress_client_map_container) as CustomMapFragment;
			ParentView = FindViewById<ConstraintLayout>(Resource.Id.transfer_in_progress_client_constraint);
			if (mMap == null)
			{
				mapFragment?.GetMapAsync(this);
			}
			else
			{
				CheckForInProgressTransferRequests();
			}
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
			FirebaseInProgressTransferRequestsEventListener = null;

			if (FirebaseTransferInProgressDriverLocationChangeEventListener != null)
			{
				FirebaseTransferInProgressDriverLocationDatabaseReference?.RemoveEventListener(FirebaseTransferInProgressDriverLocationChangeEventListener);
			}
			FirebaseTransferInProgressDriverLocationChangeEventListener = null;

			if (FirebaseInstallationIdTransferRequestsChildEventListener != null)
			{
				FirebaseCheckForInstallationIdTransferRequestsQuery?.RemoveEventListener(FirebaseInstallationIdTransferRequestsChildEventListener);
			}
			FirebaseInstallationIdTransferRequestsChildEventListener = null;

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

			TransferRequestNoDriverResponseEllapsedTime = default(int);

			HasZoomedAfterBothLocationUpdates = default(bool);
		}

		private void DisposeHeartBeatSubscriptions()
		{
			this.HeartBeatSubject?.Dispose();
			this.HeartBeatSubject = null;
			this.HeartBeatObservable = null;
			this.HeartBeatSubscription?.Dispose();
			this.HeartBeatSubscription = null;
		}

		private void DisposeTransferRequestInProgressSubscriptions()
		{
			this.TransferRequestInProgressDriverLocationSubject?.Dispose();
			this.TransferRequestInProgressDriverLocationSubject = null;

			this.TransferRequestInProgressDriverLocationObservable = null;

			this.TransferRequestInProgressDriverLocationSubscription?.Dispose();
			this.TransferRequestInProgressDriverLocationSubscription = null;
		}

		private void DisposeLocationSubscriptions()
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
		
		private void CheckForInProgressTransferRequests()
		{
			if (FirebaseInProgressTransferRequestsEventListener != null)
			{
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);
			}

			if (FirebaseInstallationIdTransferRequestsChildEventListener != null)
			{
				FirebaseCheckForInstallationIdTransferRequestsQuery?.RemoveEventListener(FirebaseInstallationIdTransferRequestsChildEventListener);
			}

			if (this.CurrentTransferInProgressKey != null)
			{
				if (FirebaseCheckForInProgressTransferRequestsQuery == null)
				{
					FirebaseCheckForInProgressTransferRequestsQuery =
								ServicesProvider.FirebaseClient.Instance
								.GetReference("TransferRequests")
								.Child(this.CurrentTransferInProgressKey).Child("Status");
				}

				FirebaseInProgressTransferRequestsEventListener = new FirebaseTransferRequestInProgressEventListener(this, Enums.TransferInProgressMode.Client);

				FirebaseCheckForInProgressTransferRequestsQuery.AddListenerForSingleValueEvent(FirebaseInProgressTransferRequestsEventListener);
			}
			else
			{
				if (FirebaseCheckForInstallationIdTransferRequestsQuery == null)
				{
					var installationId = HotelApplication.Instance.InstallationId;

					FirebaseCheckForInstallationIdTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
						.GetReference("TransferRequests")
						.OrderByChild("InstallationId").EqualTo(installationId);
				}

				FirebaseInstallationIdTransferRequestsChildEventListener = new FirebaseInstallationIdClientChildEventListener(this);

				FirebaseCheckForInstallationIdTransferRequestsQuery.AddListenerForSingleValueEvent(FirebaseInstallationIdTransferRequestsChildEventListener);
			}
		}

		private void InitTransferInProgressFlow()
		{
			//Listen for the clients current position!
			if (InitializeLocationManager())
			{
				RequestLocationUpdates();
				RequestDriversLocationUpdates();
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
					if (this.ClientLatestLocation != null)
					{
						var clientLatestLocationString = string.Format("{0}-{1}", this.ClientLatestLocation.LatestLocation.Latitude.ToString(), this.ClientLatestLocation.LatestLocation.Longitude.ToString());

						var updateClientLocationTask = new FirebaseTransferRequestInProgressUpdateLocationPostTask(this.CurrentTransferInProgressKey, clientLatestLocationString, Enums.TransferInProgressMode.Client);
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

		private void RequestDriversLocationUpdates()
		{
			CreateTransferRequestInProgressSubscription(this.CurrentTransferInProgressKey);

			//Subscribe to Firebase to listen for updates on the Transfer Request In Progress
			//Any update comes push it to the local subject!
			if (FirebaseTransferInProgressDriverLocationChangeEventListener != null)
			{
				FirebaseTransferInProgressDriverLocationDatabaseReference?.RemoveEventListener(FirebaseTransferInProgressDriverLocationChangeEventListener);
			}

			FirebaseTransferInProgressDriverLocationDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference("TransferRequests")
					.Child(this.CurrentTransferInProgressKey).Child("DriverLocation");

			FirebaseTransferInProgressDriverLocationChangeEventListener = new FirebaseTransferRequestInProgressLocationChangeEventListener(this);

			FirebaseTransferInProgressDriverLocationDatabaseReference.AddValueEventListener(FirebaseTransferInProgressDriverLocationChangeEventListener);
		}

		private void CreateTransferRequestInProgressSubscription(string key)
		{
			DisposeTransferRequestInProgressSubscriptions();

			this.TransferRequestInProgressDriverLocationSubject = new Subject<string>();

			Func<Exception, IObservable<string>> myExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					//if the driver's location has not updated or is null after one minute show message - options "keep waiting the driver.." - cancel!
					if (this.DriverLatestLocation == null || ((DroidUtils.GetCurrentLocalDateTime() - this.DriverLatestLocation.LatestUpdate).TotalMinutes >= 1))
					{
						Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
						{
							TransferRequestNoDriverResponseEllapsedTime += 1;

							var message = $"{TransferRequestNoDriverResponseEllapsedTime} minute(s) passed and the driver's location has not been updated. Do you want to cancel your request? - You will be eligible for a refund";

							if (this.TransferRequestInProgressDialog == null)
							{
								this.TransferRequestInProgressDialog = UIHelper.GetAlert(this, "Transfer Request in Progress", message);
								this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "Yes", new TransferInProgressClientAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
								this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Negative, "No", new TransferInProgressClientAlertDialogListener(this, Enums.TransferRequestStatus.InProgress));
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
					return this.TransferRequestInProgressDriverLocationObservable;
				}
				else
				{
					DisposeTransferRequestInProgressSubscriptions();
					return System.Reactive.Linq.Observable.Empty<string>();
				}
			};

			this.TransferRequestInProgressDriverLocationObservable = this.TransferRequestInProgressDriverLocationSubject.AsObservable()
			.Timeout(TimeSpan.FromMinutes(1))
			.Catch(myExceptionHandler);

			this.TransferRequestInProgressDriverLocationSubscription = this.TransferRequestInProgressDriverLocationObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					this.TransferRequestInProgressDialog?.Dismiss();

					//Reset the timer
					TransferRequestNoDriverResponseEllapsedTime = default(int);

					var lat = response.Split("-")[0];
					var lng = response.Split("-")[1];
					var driversLocation = new LatLng(latitude: double.Parse(lat.Replace(',', '.'), CultureInfo.InvariantCulture), longitude: double.Parse(lng.Replace(',', '.'), CultureInfo.InvariantCulture));

					var driversLatestLocation = new Location("")
					{
						Latitude = driversLocation.Latitude,
						Longitude = driversLocation.Longitude
					};

					this.DriverLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = driversLatestLocation };

					ZoomOutAfterDriversFirstLocation();

					//if the driver's latest location and the client's latest location difference is for some time less than five 5 meters wish the client "enjoy your ride"!
					//No!For the line above hear the status change and when changed to complete/or driver canceled prompt message

					var distance = EvaluateDriverAndClientDistance();
					if (distance != null)
					{
						if ((int)distance <= 5)
						{
							this.MessageSnackBar?.Dismiss();
						}
						else if (distance <= 3000)
						{
							string message = null;
							if (distance >= 1000 && distance <= 3000)
							{
								var distanceInKm = ((decimal)(distance / 1000.0)).ToString("N1", CultureInfo.InvariantCulture);

								message = $"Driver is less than {distanceInKm} Km away";
							}
							else if (distance < 1000)
							{
								var distanceInMeters = (int)(Math.Floor((decimal)distance));

								message = $"Driver is {distanceInMeters} meters away";
							}

							//Show snackbar
							if (this.MessageSnackBar == null)
							{
								this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
								this.MessageSnackBar.Show();
							}
							else
							{
								var snackbarTextView = this.MessageSnackBar.View.FindViewById<TextView>(Resource.Id.snackbar_text);
								if (snackbarTextView != null && snackbarTextView.Text != message)
								{
									this.MessageSnackBar.SetText(message);
								}
							}
						}
					}

					AddMarkerOnMap(Enums.TransferInProgressMode.Driver, driversLocation);
				});
		}

		private void ZoomOutAfterDriversFirstLocation()
		{
			if (this.HasZoomedAfterBothLocationUpdates)
			{
				return;
			}

			if (this.ClientLatestLocation != null && this.DriverLatestLocation != null)
			{
				LatLngBounds.Builder builder = new LatLngBounds.Builder();
				builder.Include(new LatLng(this.DriverLatestLocation.LatestLocation.Latitude, this.DriverLatestLocation.LatestLocation.Longitude));
				builder.Include(new LatLng(this.ClientLatestLocation.LatestLocation.Latitude, this.ClientLatestLocation.LatestLocation.Longitude));
				LatLngBounds bounds = builder.Build();
				try
				{
					//Zoom out so that the route is visible
					int padding = 150; // offset from edges of the map in pixels
					CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngBounds(bounds, padding);
					mMap?.AnimateCamera(cameraUpdate);
				}
				catch (Exception)
				{

				}

				this.HasZoomedAfterBothLocationUpdates = true;
			}
		}

		private float? EvaluateDriverAndClientDistance()
		{
			if (this.DriverLatestLocation != null && this.ClientLatestLocation != null)
			{
				var distanceInMetres = this.DriverLatestLocation.LatestLocation.DistanceTo(this.ClientLatestLocation.LatestLocation);
				return distanceInMetres;
			}
			return null;
		}

		private bool InitializeLocationManager()
		{
			if (locationManager == null)
			{
				locationManager = this.GetSystemService(Context.LocationService) as LocationManager;
			}

			if (locationManager != null)
			{
				if (!locationManager.IsProviderEnabled(LocationManager.GpsProvider))
				{
					UIHelper.ShowSnackBar(this, GetString(Resource.String.no_gps_message),Snackbar.LengthLong);
					return false;
				}
			}
			else
			{
				return false;
			}

			return true;
		}

		private void RequestLocationUpdates()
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
			var apiAvailability = GoogleApiAvailability.Instance;
			var resultCode = apiAvailability.IsGooglePlayServicesAvailable(this);
			if (resultCode == ConnectionResult.Success)
			{
				this.fusedLocationProviderClient = LocationServices.GetFusedLocationProviderClient(this);
				this.fusedLocationProviderListener = new FusedLocationListener(this);
				this.fusedLocationProviderClient.RequestLocationUpdates(new LocationRequest(), this.fusedLocationProviderListener, null);
			}
		}

		private void HandleCurrentLocation(Location location)
		{
			var clientLatestLocationString = string.Format("{0}-{1}", location.Latitude.ToString(), location.Longitude.ToString());

			var clientLatestLocation = new Location("") { Latitude = location.Latitude, Longitude = location.Longitude };

			if (this.ClientLatestLocation == null)
			{
				CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(new LatLng(location.Latitude, location.Longitude), defaultZoomLevel);
				mMap?.MoveCamera(cameraUpdate);
			}

			this.ClientLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = clientLatestLocation };

			AddMarkerOnMap(Enums.TransferInProgressMode.Client, new LatLng(latitude: location.Latitude, longitude: location.Longitude));

			var updateClientLocationTask = new FirebaseTransferRequestInProgressUpdateLocationPostTask(this.CurrentTransferInProgressKey, clientLatestLocationString, Enums.TransferInProgressMode.Client);
			updateClientLocationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void HandleTransferRequestInProgressDialogSelection(Enums.TransferRequestStatus? action)
		{
			if (action == null || action == Enums.TransferRequestStatus.DriverCanceled)
			{
				DisposeSubscriptions();
				Finish();
			}
			else if (action == Enums.TransferRequestStatus.UserCanceled)
			{
				(new UpdateTransferRequestStatusTask(this, this.CurrentTransferInProgressKey, Enums.TransferRequestStatus.UserCanceled,Enums.TransferInProgressMode.Client))
					.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else if (action == Enums.TransferRequestStatus.Completed)
			{
				DisposeSubscriptions();
				Finish();
			}
			else if (action == Enums.TransferRequestStatus.InProgress)
			{
				this.TransferRequestInProgressDialog?.Dismiss();
			}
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

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			mMap = googleMap;

			CheckForInProgressTransferRequests();
		}

		public void HandleCheckForInProgressTransferRequests(bool? inprogressTransferRequest)
		{
			if (FirebaseInProgressTransferRequestsEventListener != null)
			{
				//Remove the InProgressListener
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);
			}

			if (inprogressTransferRequest != null)
			{
				InitTransferInProgressFlow();
			}
			else
			{
				this.TransferRequestInProgressDialog?.Dismiss();
				this.TransferRequestInProgressDialog = UIHelper.GetAlert(this, "Pending Transfer Request", "No In Progress Transfer Request Found!");
				this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferInProgressClientAlertDialogListener(this, null));
				this.TransferRequestInProgressDialog.SetCancelable(false);
				this.TransferRequestInProgressDialog.Show();
			}
		}

		public void HandleInstallationIdClientTransferRequests(string key, bool process)
		{
			if (FirebaseInstallationIdTransferRequestsChildEventListener!=null)
			{
				//Remove the InstallationIdListener
				FirebaseCheckForInstallationIdTransferRequestsQuery?.RemoveEventListener(FirebaseInstallationIdTransferRequestsChildEventListener);
			}

			if (process)
			{
				this.CurrentTransferInProgressKey = key;
				InitTransferInProgressFlow();
			}
			else
			{
				this.TransferRequestInProgressDialog?.Dismiss();
				this.TransferRequestInProgressDialog = UIHelper.GetAlert(this, "Pending Transfer Request", "No In Progress Transfer Request Found!");
				this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferInProgressClientAlertDialogListener(this, null));
				this.TransferRequestInProgressDialog.SetCancelable(false);
				this.TransferRequestInProgressDialog.Show();
			}
		}

		public void HandleStatusUpdate(Enums.TransferRequestStatus newStatus, bool failed)
		{
			if (!failed)
			{
				if (newStatus == Enums.TransferRequestStatus.UserCanceled)
				{
					DisposeSubscriptions();
					Finish();
				}
			}
		}

		public void LocationUpdate(Location location)
		{
			if (currentLocationSubject != null && !currentLocationSubject.IsDisposed)
			{
				currentLocationSubject.OnNext(location);
			}
		}

		public void HandleTransferInProgressOtherLocationChange(string otherLocationString)
		{
			//Add the new driver location to the subject
			if (!string.IsNullOrEmpty(otherLocationString))
			{
				this.TransferRequestInProgressDriverLocationSubject.OnNext(otherLocationString);
			}
		}

		public void HandleTransferRequestInProgressStatusChange(string status, string key)
		{
			var transferRequestModel = TransferRequestModelsFactory.FromFirebaseObject(status, key);

			string message = null;

			if (transferRequestModel.Status == Enums.TransferRequestStatus.InProgress)
			{

			}
			else if (transferRequestModel.Status == Enums.TransferRequestStatus.DriverCanceled)
			{
				message = "The driver canceled your request!";
			}
			else if (transferRequestModel.Status == Enums.TransferRequestStatus.Completed)
			{
				message = "Enjoy your ride!";
			}

			if (!string.IsNullOrEmpty(message))
			{
				if (this.TransferRequestInProgressDialog == null)
				{
					this.TransferRequestInProgressDialog = UIHelper.GetAlert(this, "Transfer Request in Progress", message);
					this.TransferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferInProgressClientAlertDialogListener(this, transferRequestModel.Status));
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

		private class TransferInProgressClientAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<TransferInProgressClientActivity> weakActivity;
			private Enums.TransferRequestStatus? action;

			public TransferInProgressClientAlertDialogListener(TransferInProgressClientActivity activity, Enums.TransferRequestStatus? status)
			{
				this.weakActivity = new WeakReference<TransferInProgressClientActivity>(activity);
				this.action = status;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out var activity);
				activity?.HandleTransferRequestInProgressDialogSelection(this.action);
			}
		}

		private class FirebaseInstallationIdClientChildEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<TransferInProgressClientActivity> weakActivity;

			public FirebaseInstallationIdClientChildEventListener(TransferInProgressClientActivity activity)
			{
				this.weakActivity = new WeakReference<TransferInProgressClientActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out var activity);
				if (activity != null && snapshot?.Value != null)
				{
					var transferRequestModels = new List<TransferRequest>();
					foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
					{
						var destinationLat = childSnapshot.Child("DestinationLat").Value.ToString();
						var destinationLng = childSnapshot.Child("DestinationLng").Value.ToString();
						var id = childSnapshot.Child("Id").Value.ToString();
						var installationId = childSnapshot.Child("InstallationId").Value.ToString();
						var pickUpLat = childSnapshot.Child("PickUpLat").Value.ToString();
						var pickUpLng = childSnapshot.Child("PickUpLng").Value.ToString();
						var requestTime = long.Parse(childSnapshot.Child("RequestTime").Value.ToString());
						var status = childSnapshot.Child("Status").Value.ToString();
						var scheduleTime = childSnapshot.Child("ScheduleTime").Value.ToString();
						var reservationCode = childSnapshot.Child("ReservationCode").Value.ToString();
						var driverInstallationId = childSnapshot.Child("DriverInstallationId").Value.ToString();
						var pickupAddress = childSnapshot.Child("PickUpAddress").Value.ToString();
						var destinationAddress = childSnapshot.Child("DestinationAddress").Value.ToString();
						var total = childSnapshot.Child("Total").Value.ToString();
						var userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();

						var model = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinationLat, destinationLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, userIdentifier, driverInstallationId);
						model.Key = childSnapshot.Key;

						transferRequestModels.Add(model);
					}

					var inprogressOrPaidTransferRequest = transferRequestModels.OrderByDescending(item => DroidUtils.GetDateFromUnixTimeMilliseconds(item.RequestTime)).FirstOrDefault(model => (model.Status == Enums.TransferRequestStatus.Paid) || model.Status == Enums.TransferRequestStatus.InProgress);

					activity.HandleInstallationIdClientTransferRequests(inprogressOrPaidTransferRequest?.Key, inprogressOrPaidTransferRequest != null);
				}
			}
		}
	}
}