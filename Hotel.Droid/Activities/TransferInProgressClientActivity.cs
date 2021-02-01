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
using Framework.Helpers;
using Hotel.Droid.Listeners;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class TransferInProgressClientActivity : AbstractActivity, ITransferInProgressActivity, IOnMapReadyCallback, ICurrentLocationListener
	{
		private CustomMapFragment mapFragment;
		private GoogleMap mMap;
		private Query firebaseCheckForInProgressTransferRequestsQuery;
		private IValueEventListener firebaseInProgressTransferRequestsEventListener;
		private LocationManager locationManager;
		private Subject<Location> currentLocationSubject;
		private IObservable<Location> currentLocationObservable;
		private IDisposable currentLocationSubscription;
		private Android.Locations.ILocationListener networkLocationListener;
		private Android.Locations.ILocationListener gpsLocationListener;
		private FusedLocationProviderClient fusedLocationProviderClient;
		private LocationCallbackBase fusedLocationProviderListener;
		private Marker clientMarker;
		private Marker driverMarker;
		private string currentTransferInProgressKey;
		private DatabaseReference firebaseTransferInProgressDriverLocationDatabaseReference;
		private IValueEventListener firebaseTransferInProgressDriverLocationChangeEventListener;
		private Query firebaseCheckForInstallationIdTransferRequestsQuery;
		private IValueEventListener firebaseInstallationIdTransferRequestsChildEventListener;
		private Subject<string> transferRequestInProgressDriverLocationSubject;
		private IObservable<string> transferRequestInProgressDriverLocationObservable;
		private IDisposable transferRequestInProgressDriverLocationSubscription;
		private Subject<TransferRequestInProgressLocationModel> heartBeatSubject;
		private IObservable<TransferRequestInProgressLocationModel> heartBeatObservable;
		private IDisposable heartBeatSubscription;
		private AlertDialog transferRequestInProgressDialog;
		private TransferRequestInProgressLocationModel driverLatestLocation;
		private TransferRequestInProgressLocationModel clientLatestLocation;
		private DatabaseReference firebaseStatusDatabaseReference;
		private IValueEventListener firebaseStatusChangeEventListener;
		private float defaultZoomLevel = 15f;
		private Snackbar messageSnackBar;
		private int transferRequestNoDriverResponseElapsedTime = default(int);
		private bool HasZoomedAfterBothLocationUpdates;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			//Set the locale
			//base.SetLocale();

			SetContentView(Resource.Layout.activity_transfer_in_progress_client);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarView == null || titleBarTextView == null)
				return;

			titleBarTextView.Text = GetString(Resource.String.TransferInProgress);
			this.SupportActionBar.CustomView = titleBarView;
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("CurrentTransferInProgressKey", this.currentTransferInProgressKey);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void Init()
		{
			if (!string.IsNullOrEmpty(this.Intent?.GetStringExtra("RequestKey")))
			{
				this.currentTransferInProgressKey = this.Intent.GetStringExtra("RequestKey");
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

			if (firebaseInProgressTransferRequestsEventListener != null)
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);

			firebaseInProgressTransferRequestsEventListener = null;

			if (firebaseTransferInProgressDriverLocationChangeEventListener != null)
				firebaseTransferInProgressDriverLocationDatabaseReference?.RemoveEventListener(firebaseTransferInProgressDriverLocationChangeEventListener);

			firebaseTransferInProgressDriverLocationChangeEventListener = null;

			if (firebaseInstallationIdTransferRequestsChildEventListener != null)
				firebaseCheckForInstallationIdTransferRequestsQuery?.RemoveEventListener(firebaseInstallationIdTransferRequestsChildEventListener);

			firebaseInstallationIdTransferRequestsChildEventListener = null;

			if (firebaseStatusChangeEventListener != null)
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);

			firebaseStatusChangeEventListener = null;

			networkLocationListener = null;
			gpsLocationListener = null;
			fusedLocationProviderListener = null;
			fusedLocationProviderClient = null;

			clientMarker?.Remove();
			clientMarker = null;

			driverMarker?.Remove();
			driverMarker = null;

			transferRequestInProgressDialog?.Dismiss();
			transferRequestInProgressDialog = null;

			messageSnackBar?.Dismiss();
			messageSnackBar = null;

			driverLatestLocation = null;
			clientLatestLocation = null;

			transferRequestNoDriverResponseElapsedTime = default(int);

			HasZoomedAfterBothLocationUpdates = default(bool);
		}

		private void DisposeHeartBeatSubscriptions()
		{
			this.heartBeatSubject?.Dispose();
			this.heartBeatSubject = null;
			this.heartBeatObservable = null;
			this.heartBeatSubscription?.Dispose();
			this.heartBeatSubscription = null;
		}

		private void DisposeTransferRequestInProgressSubscriptions()
		{
			this.transferRequestInProgressDriverLocationSubject?.Dispose();
			this.transferRequestInProgressDriverLocationSubject = null;

			this.transferRequestInProgressDriverLocationObservable = null;

			this.transferRequestInProgressDriverLocationSubscription?.Dispose();
			this.transferRequestInProgressDriverLocationSubscription = null;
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
			if (firebaseInProgressTransferRequestsEventListener != null)
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);

			if (firebaseInstallationIdTransferRequestsChildEventListener != null)
				firebaseCheckForInstallationIdTransferRequestsQuery?.RemoveEventListener(firebaseInstallationIdTransferRequestsChildEventListener);

			if (this.currentTransferInProgressKey != null)
			{
				if (firebaseCheckForInProgressTransferRequestsQuery == null)
				{
					firebaseCheckForInProgressTransferRequestsQuery =
								ServicesProvider.FirebaseClient.Instance
								.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
								.Child(this.currentTransferInProgressKey).Child("Status");
				}

				firebaseInProgressTransferRequestsEventListener = new FirebaseTransferRequestInProgressEventListener(this, Enums.TransferInProgressMode.Client);

				firebaseCheckForInProgressTransferRequestsQuery.AddListenerForSingleValueEvent(firebaseInProgressTransferRequestsEventListener);
			}
			else
			{
				if (firebaseCheckForInstallationIdTransferRequestsQuery == null)
				{
					string installationId = HotelApplication.Instance.InstallationId;

					this.firebaseCheckForInstallationIdTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
						.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
						.OrderByChild("InstallationId").EqualTo(installationId);
				}

				this.firebaseInstallationIdTransferRequestsChildEventListener = new FirebaseInstallationIdClientChildEventListener(this);

				this.firebaseCheckForInstallationIdTransferRequestsQuery.AddListenerForSingleValueEvent(firebaseInstallationIdTransferRequestsChildEventListener);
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
			this.heartBeatSubject = new Subject<TransferRequestInProgressLocationModel>();

			Func<Exception, IObservable<TransferRequestInProgressLocationModel>> heartBeatExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					if (this.clientLatestLocation != null)
					{
						string clientLatestLocationString = $"{this.clientLatestLocation.LatestLocation.Latitude}-{this.clientLatestLocation.LatestLocation.Longitude}";

						FirebaseTransferRequestInProgressUpdateLocationPostTask updateClientLocationTask = new FirebaseTransferRequestInProgressUpdateLocationPostTask(this.currentTransferInProgressKey, clientLatestLocationString, Enums.TransferInProgressMode.Client);
						updateClientLocationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
					}
					return this.heartBeatObservable;
				}
				else
				{
					DisposeHeartBeatSubscriptions();
					return Observable.Empty<TransferRequestInProgressLocationModel>();
				}
			};

			this.heartBeatObservable = this.heartBeatSubject.AsObservable().Timeout(TimeSpan.FromSeconds(29)).Catch(heartBeatExceptionHandler);
		}

		private void RequestTransferRequestStatusUpdates()
		{
			//Subscribe to Firebase to listen for updates on the Transfer Request Status			
			if (firebaseStatusChangeEventListener != null)
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);

			this.firebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
					.Child(this.currentTransferInProgressKey).Child("Status");

			this.firebaseStatusChangeEventListener = new FirebaseTransferRequestInProgressStatusChangeListener(this, this.currentTransferInProgressKey);

			this.firebaseStatusDatabaseReference.AddValueEventListener(firebaseStatusChangeEventListener);
		}

		private void RequestDriversLocationUpdates()
		{
			CreateTransferRequestInProgressSubscription();

			//Subscribe to Firebase to listen for updates on the Transfer Request In Progress
			//Any update comes push it to the local subject!
			if (this.firebaseTransferInProgressDriverLocationChangeEventListener != null)
				this.firebaseTransferInProgressDriverLocationDatabaseReference?.RemoveEventListener(firebaseTransferInProgressDriverLocationChangeEventListener);

			this.firebaseTransferInProgressDriverLocationDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
					.Child(this.currentTransferInProgressKey).Child("DriverLocation");

			this.firebaseTransferInProgressDriverLocationChangeEventListener = new FirebaseTransferRequestInProgressLocationChangeEventListener(this);

			this.firebaseTransferInProgressDriverLocationDatabaseReference.AddValueEventListener(firebaseTransferInProgressDriverLocationChangeEventListener);
		}

		private void CreateTransferRequestInProgressSubscription()
		{
			DisposeTransferRequestInProgressSubscriptions();

			this.transferRequestInProgressDriverLocationSubject = new Subject<string>();

			Func<Exception, IObservable<string>> timeoutExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					//if the driver's location has not updated or is null after one minute show message - options "keep waiting the driver.." - cancel!
					if (this.driverLatestLocation == null || ((DroidUtils.GetCurrentLocalDateTime() - this.driverLatestLocation.LatestUpdate).TotalMinutes >= 1))
					{
						Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
						{
							transferRequestNoDriverResponseElapsedTime += 1;

							string message = $"{transferRequestNoDriverResponseElapsedTime} " + GetString(Resource.String.TransferRefund);

							if (this.transferRequestInProgressDialog == null)
							{
								this.transferRequestInProgressDialog = UIHelper.GetAlert(this, GetString(Resource.String.TransferInProgress), message);
								this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Yes), new TransferInProgressClientAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
								this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Negative, GetString(Resource.String.No), new TransferInProgressClientAlertDialogListener(this, Enums.TransferRequestStatus.InProgress));
								this.transferRequestInProgressDialog.SetCancelable(false);
								if (UIHelper.IsActivityVisible(this))
									this.transferRequestInProgressDialog.Show();
							}
							else
							{
								this.transferRequestInProgressDialog.SetMessage(message);
								if (!this.transferRequestInProgressDialog.IsShowing)
								{
									this.transferRequestInProgressDialog.Show();
								}
							}
						});
					}
					return this.transferRequestInProgressDriverLocationObservable;
				}
				else
				{
					DisposeTransferRequestInProgressSubscriptions();
					return Observable.Empty<string>();
				}
			};

			this.transferRequestInProgressDriverLocationObservable = this.transferRequestInProgressDriverLocationSubject.AsObservable()
			.Timeout(TimeSpan.FromMinutes(1))
			.Catch(timeoutExceptionHandler);

			this.transferRequestInProgressDriverLocationSubscription = this.transferRequestInProgressDriverLocationObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					this.transferRequestInProgressDialog?.Dismiss();

					//Reset the timer
					transferRequestNoDriverResponseElapsedTime = default(int);

					string lat = response.Split("-")[0];
					string lng = response.Split("-")[1];
					LatLng driversLocation = new LatLng(double.Parse(lat.Replace(',', '.'), CultureInfo.InvariantCulture), double.Parse(lng.Replace(',', '.'), CultureInfo.InvariantCulture));

					Location driversLatestLocation = new Location("")
					{
						Latitude = driversLocation.Latitude,
						Longitude = driversLocation.Longitude
					};

					this.driverLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = driversLatestLocation };

					ZoomOutAfterDriversFirstLocation();

					//if the driver's latest location and the client's latest location difference is for some time less than five 5 meters wish the client "enjoy your ride"?
					//No!For the line above hear the status change and when changed to complete/or driver canceled prompt message

					float? distance = EvaluateDriverAndClientDistance();
					if (distance != null)
					{
						if ((int)distance <= 5)
						{
							this.messageSnackBar?.Dismiss();
						}
						else if (distance <= 3000)
						{
							string message = null;
							if (distance >= 1000 && distance <= 3000)
							{
								string distanceInKm = ((decimal)(distance / 1000.0)).ToString("N1", CultureInfo.InvariantCulture);

								message = $"Driver is less than {distanceInKm} Km away";
							}
							else if (distance < 1000)
							{
								int distanceInMeters = (int)(Math.Floor((decimal)distance));

								message = $"Driver is {distanceInMeters} meters away";
							}

							if (this.messageSnackBar == null)
							{
								this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
								this.messageSnackBar.Show();
							}
							else
							{
								TextView snackBarTextView = this.messageSnackBar.View.FindViewById<TextView>(Resource.Id.snackbar_text);
								if (snackBarTextView != null && snackBarTextView.Text != message)
								{
									this.messageSnackBar.SetText(message);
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

			if (this.clientLatestLocation != null && this.driverLatestLocation != null)
			{
				LatLngBounds.Builder builder = new LatLngBounds.Builder();
				builder.Include(new LatLng(this.driverLatestLocation.LatestLocation.Latitude, this.driverLatestLocation.LatestLocation.Longitude));
				builder.Include(new LatLng(this.clientLatestLocation.LatestLocation.Latitude, this.clientLatestLocation.LatestLocation.Longitude));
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
					Crashes.TrackError(ex);
				}

				this.HasZoomedAfterBothLocationUpdates = true;
			}
		}

		private float? EvaluateDriverAndClientDistance()
		{
			if (this.driverLatestLocation != null && this.clientLatestLocation != null)
			{
				float distanceInMeters = this.driverLatestLocation.LatestLocation.DistanceTo(this.clientLatestLocation.LatestLocation);
				return distanceInMeters;
			}
			return null;
		}

		private bool InitializeLocationManager()
		{
			if (locationManager == null)
				locationManager = this.GetSystemService(Context.LocationService) as LocationManager;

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
			GoogleApiAvailability apiAvailability = GoogleApiAvailability.Instance;
			int resultCode = apiAvailability.IsGooglePlayServicesAvailable(this);
			if (resultCode == ConnectionResult.Success)
			{
				this.fusedLocationProviderClient = LocationServices.GetFusedLocationProviderClient(this);
				this.fusedLocationProviderListener = new FusedLocationListener(this);
				this.fusedLocationProviderClient.RequestLocationUpdates(new LocationRequest(), this.fusedLocationProviderListener, null);
			}
		}

		private void HandleCurrentLocation(Location location)
		{
			string clientLatestLocationString = $"{location.Latitude.ToString(CultureInfo.InvariantCulture)}-{location.Longitude.ToString(CultureInfo.InvariantCulture)}";

			Location latestLocation = new Location("") { Latitude = location.Latitude, Longitude = location.Longitude };

			if (this.clientLatestLocation == null)
			{
				CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(new LatLng(location.Latitude, location.Longitude), defaultZoomLevel);
				mMap?.MoveCamera(cameraUpdate);
			}

			this.clientLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = latestLocation };

			AddMarkerOnMap(Enums.TransferInProgressMode.Client, new LatLng(location.Latitude,location.Longitude));

			FirebaseTransferRequestInProgressUpdateLocationPostTask updateClientLocationTask = new FirebaseTransferRequestInProgressUpdateLocationPostTask(this.currentTransferInProgressKey, clientLatestLocationString, Enums.TransferInProgressMode.Client);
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
				(new UpdateTransferRequestStatusTask(this, this.currentTransferInProgressKey, Enums.TransferRequestStatus.UserCanceled, Enums.TransferInProgressMode.Client))
					.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
			else if (action == Enums.TransferRequestStatus.Completed)
			{
				DisposeSubscriptions();
				Finish();
			}
			else if (action == Enums.TransferRequestStatus.InProgress)
			{
				this.transferRequestInProgressDialog?.Dismiss();
			}
		}

		private void AddMarkerOnMap(Enums.TransferInProgressMode mode, LatLng setLatLng)
		{
			Func<MarkerOptions> GetMarkerOptions = () =>
			{
				MarkerOptions currentLocationMarkerOptions = new MarkerOptions();
				currentLocationMarkerOptions.SetPosition(setLatLng);

				Bitmap bitmap = BitmapFactory.DecodeResource(this.Resources,
					mode == Enums.TransferInProgressMode.Client
						? Resource.Drawable.client_inprogress
						: Resource.Drawable.taxi_inprogress);

				if (bitmap != null)
				{
					Bitmap smallMarker = Bitmap.CreateScaledBitmap(bitmap, 125, 125, false);
					BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);

					currentLocationMarkerOptions.SetIcon(smallMarkerIcon);
				}

				currentLocationMarkerOptions.Draggable(false);

				return currentLocationMarkerOptions;
			};

			if (mode == Enums.TransferInProgressMode.Client)
			{
				if (this.clientMarker == null)
				{
					this.clientMarker = mMap?.AddMarker(GetMarkerOptions());
				}
				else
				{
					this.clientMarker.Position = setLatLng;
				}
			}
			else
			{
				if (this.driverMarker == null)
				{
					this.driverMarker = mMap?.AddMarker(GetMarkerOptions());
				}
				else
				{
					this.driverMarker.Position = setLatLng;
				}
			}
		}

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			this.mMap = googleMap;

			CheckForInProgressTransferRequests();
		}

		public void HandleCheckForInProgressTransferRequests(bool? inprogressTransferRequest)
		{
			if (firebaseInProgressTransferRequestsEventListener != null)
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);

			if (inprogressTransferRequest != null)
			{
				InitTransferInProgressFlow();
			}
			else
			{
				this.transferRequestInProgressDialog?.Dismiss();
				this.transferRequestInProgressDialog = UIHelper.GetAlert(this, GetString(Resource.String.TransferInProgress), GetString(Resource.String.NoInProgressTransferRequestFound));
				this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferInProgressClientAlertDialogListener(this, null));
				this.transferRequestInProgressDialog.SetCancelable(false);
				if (UIHelper.IsActivityVisible(this))
					this.transferRequestInProgressDialog.Show();
			}
		}

		public void HandleInstallationIdClientTransferRequests(string key, bool process)
		{
			if (firebaseInstallationIdTransferRequestsChildEventListener != null)
				firebaseCheckForInstallationIdTransferRequestsQuery?.RemoveEventListener(firebaseInstallationIdTransferRequestsChildEventListener);

			if (process)
			{
				this.currentTransferInProgressKey = key;
				InitTransferInProgressFlow();
			}
			else
			{
				this.transferRequestInProgressDialog?.Dismiss();
				this.transferRequestInProgressDialog = UIHelper.GetAlert(this, GetString(Resource.String.TransferInProgress), GetString(Resource.String.NoInProgressTransferRequestFound));
				this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferInProgressClientAlertDialogListener(this, null));
				this.transferRequestInProgressDialog.SetCancelable(false);
				if (UIHelper.IsActivityVisible(this))
					this.transferRequestInProgressDialog.Show();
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
				this.transferRequestInProgressDriverLocationSubject.OnNext(otherLocationString);
		}

		public void HandleTransferRequestInProgressStatusChange(string status, string key)
		{
			TransferRequest transferRequestModel = TransferRequestModelsFactory.FromFirebaseObject(status, key);

			string message = null;

			if (transferRequestModel.Status == Enums.TransferRequestStatus.InProgress)
			{

			}
			else if (transferRequestModel.Status == Enums.TransferRequestStatus.DriverCanceled)
			{
				message = GetString(Resource.String.ProgressTransferRequestDriverCanceled);
			}
			else if (transferRequestModel.Status == Enums.TransferRequestStatus.Completed)
			{
				message = GetString(Resource.String.ProgressTransferRequestDriverCompleted);
			}

			if (!string.IsNullOrEmpty(message))
			{
				if (this.transferRequestInProgressDialog == null)
				{
					this.transferRequestInProgressDialog = UIHelper.GetAlert(this, GetString(Resource.String.TransferInProgress), message);
					this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferInProgressClientAlertDialogListener(this, transferRequestModel.Status));
					this.transferRequestInProgressDialog.SetCancelable(false);
					if (UIHelper.IsActivityVisible(this))
						this.transferRequestInProgressDialog.Show();
				}
				else
				{
					this.transferRequestInProgressDialog.SetMessage(message);
					if (!this.transferRequestInProgressDialog.IsShowing)
					{
						this.transferRequestInProgressDialog.Show();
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
				this.weakActivity.TryGetTarget(out TransferInProgressClientActivity activity);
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
				this.weakActivity.TryGetTarget(out TransferInProgressClientActivity activity);
				if (activity != null && snapshot?.Value != null)
				{
					List<TransferRequest> transferRequestModels = new List<TransferRequest>();
					foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
					{
						string destinationLat = childSnapshot.Child("DestinationLat").Value.ToString();
						string destinationLng = childSnapshot.Child("DestinationLng").Value.ToString();
						string id = childSnapshot.Child("Id").Value.ToString();
						string installationId = childSnapshot.Child("InstallationId").Value.ToString();
						string pickUpLat = childSnapshot.Child("PickUpLat").Value.ToString();
						string pickUpLng = childSnapshot.Child("PickUpLng").Value.ToString();
						long requestTime = long.Parse(childSnapshot.Child("RequestTime").Value.ToString());
						string status = childSnapshot.Child("Status").Value.ToString();
						string scheduleTime = childSnapshot.Child("ScheduleTime").Value.ToString();
						string reservationCode = childSnapshot.Child("ReservationCode").Value.ToString();
						string partnerInstallationId = childSnapshot.Child("PartnerInstallationId").Value.ToString();
						string pickupAddress = childSnapshot.Child("PickUpAddress").Value.ToString();
						string destinationAddress = childSnapshot.Child("DestinationAddress").Value.ToString();
						string total = childSnapshot.Child("Total").Value.ToString();
						string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
						string inProgressKey = snapshot.Child("InProgressKey").Value.ToString();

						TransferRequest model = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinationLat, destinationLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, partnerInstallationId, userIdentifier);
						model.InProgressKey = inProgressKey;
						model.Key = childSnapshot.Key;

						transferRequestModels.Add(model);
					}

					TransferRequest inprogressOrPaidTransferRequest = transferRequestModels.OrderByDescending(item => DroidUtils.GetDateFromUnixTimeMilliseconds(item.RequestTime)).FirstOrDefault(model => (model.Status == Enums.TransferRequestStatus.Paid) || model.Status == Enums.TransferRequestStatus.InProgress);

					activity.HandleInstallationIdClientTransferRequests(inprogressOrPaidTransferRequest?.Key, inprogressOrPaidTransferRequest != null);
				}
			}
		}
	}
}