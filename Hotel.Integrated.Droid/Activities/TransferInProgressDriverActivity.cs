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
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Factories;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Framework.Helpers;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Microsoft.AppCenter.Crashes;
using System.Threading.Tasks;
using Android;
using Android.Runtime;
using System.Linq;
using System.Collections.Generic;
using System.Net.Http;
using Xamarin.Essentials;
using Location = Android.Locations.Location;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
	[Activity(ParentActivity = typeof(TransferRequestsMonitorActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class TransferInProgressDriverActivity : AbstractActivity, ITransferInProgressActivity, IOnMapReadyCallback, ICurrentLocationListener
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
		private Subject<TransferRequestInProgressLocationModel> heartBeatSubject;
		private IObservable<TransferRequestInProgressLocationModel> heartBeatObservable;
		private IDisposable heartBeatSubscription;
		private TransferRequestInProgressLocationModel driverLatestLocation;
		private TransferRequestInProgressLocationModel clientLatestLocation;
		private Marker clientMarker;
		private Marker driverMarker;
		private DatabaseReference firebaseTransferInProgressClientLocationDatabaseReference;
		private IValueEventListener firebaseTransferInProgressClientLocationChangeEventListener;
		private Subject<string> transferRequestInProgressClientLocationSubject;
		private IObservable<string> transferRequestInProgressClientLocationObservable;
		private IDisposable transferRequestInProgressClientLocationSubscription;
		private DatabaseReference firebaseStatusDatabaseReference;
		private IValueEventListener firebaseStatusChangeEventListener;
		private float defaultZoomLevel = 15f;
		private Snackbar messageSnackBar;
		private string currentRequestKey;
		private string currentInProgressKey;
		private AlertDialog transferRequestInProgressDialog;
		private int transferRequestNoClientResponseElapsedTime = default(int);
		private bool hasZoomedAfterBothLocationUpdates;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_transfer_in_progress_driver);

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

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("RequestKey", this.currentRequestKey);
			this.Intent?.PutExtras(existingExtras);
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
			if (string.IsNullOrEmpty(this.Intent?.GetStringExtra("RequestKey")))
			{
				Finish();
			}
			else
			{
				this.currentRequestKey = this.Intent.GetStringExtra("RequestKey");

				mapFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.transfer_in_progress_driver_map_container) as CustomMapFragment;
				ParentView = FindViewById<ConstraintLayout>(Resource.Id.transfer_in_progress_driver_constraint);
				if (mMap == null)
				{
					mapFragment?.GetMapAsync(this);
				}
				else
				{ 
					GetTransferRequest();
				}
			}
		}

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			mMap = googleMap;

			GetTransferRequest();
		}

		private void GetTransferRequest()
		{
			if (firebaseInProgressTransferRequestsEventListener != null)
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);

			if (this.currentRequestKey == null)
				Finish();

			if (firebaseCheckForInProgressTransferRequestsQuery == null)
			{
				firebaseCheckForInProgressTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
										.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
										.Child(this.currentRequestKey);
			}

			firebaseInProgressTransferRequestsEventListener = new FirebaseTransferRequestEventListener(this);
			firebaseCheckForInProgressTransferRequestsQuery.AddListenerForSingleValueEvent(firebaseInProgressTransferRequestsEventListener);
		}

		public void HandleTransferRequest(TransferRequest model)
		{
			if (model.Status == Enums.TransferRequestStatus.InProgress)
			{
				this.currentRequestKey = model.Key;
				this.currentInProgressKey = model.InProgressKey;
				InitTransferInProgressFlow();
			}
			else
			{
				this.transferRequestInProgressDialog?.Dismiss();
				this.transferRequestInProgressDialog = UIHelper.GetAlert(this, GetString(Resource.String.TransferInProgress), GetString(Resource.String.NoInProgressTransferRequestFoundForDriver));
				this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferInProgressDriverAlertDialogListener(this, null));
				this.transferRequestInProgressDialog.SetCancelable(false);
				if (UIHelper.IsActivityVisible(this))
					this.transferRequestInProgressDialog.Show();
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
				Task.Run(async () => {
					Tuple<Enums.TransferRequestStatus, bool> result = await UpdateTransferRequestStatus(this.currentRequestKey, Enums.TransferRequestStatus.DriverCanceled, Enums.TransferInProgressMode.Driver);
					await MainThread.InvokeOnMainThreadAsync(() => {
						HandleStatusUpdate(result.Item1, result.Item2);
					});
				});
			}
		}

		private void HandleSnackBarClick()
		{
			Task.Run(async () => {
				Tuple<Enums.TransferRequestStatus, bool> result = await UpdateTransferRequestStatus(this.currentRequestKey, Enums.TransferRequestStatus.Completed, Enums.TransferInProgressMode.Driver);
				await MainThread.InvokeOnMainThreadAsync(() => {
					HandleStatusUpdate(result.Item1, result.Item2);
				});
			});
		}

		private void InitTransferInProgressFlow()
		{ 
			if (InitializeLocationManager() && CheckGPSPermission())
			{
				RequestLocationUpdates();
				RequestClientLocationUpdates();
				RequestTransferRequestStatusUpdates();
				CreateHeartBeat();
			}
		}		 

		public bool CheckGPSPermission()
		{
			if (this.CheckSelfPermission(Manifest.Permission.AccessFineLocation) != Permission.Granted)
			{
				this.RequestPermissions(new[] { Manifest.Permission.AccessFineLocation }, Resources.GetInteger(Resource.Integer.MY_PERMISSIONS_REQUEST_ACCESS_LOCATION));
				return false;
			}
			return true;
		}

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Permission[] grantResults)
		{
			base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
			if (requestCode == Resources.GetInteger(Resource.Integer.MY_PERMISSIONS_REQUEST_ACCESS_LOCATION))
			{
				if (grantResults.Any() && grantResults[0] == Permission.Granted)
				{
					InitTransferInProgressFlow();
				}
				else
				{
					UIHelper.ShowSnackBar(this, GetString(Resource.String.no_gps_permission_message), Snackbar.LengthLong);
				}
			}
		}

		private void CreateHeartBeat()
		{
			this.heartBeatSubject = new Subject<TransferRequestInProgressLocationModel>();

			Func<Exception, IObservable<TransferRequestInProgressLocationModel>> heartBeatExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					if (this.driverLatestLocation != null)
					{
						string driverLatestLocationString = $"{this.driverLatestLocation.LatestLocation.Latitude}-{this.driverLatestLocation.LatestLocation.Longitude}";

						Task.Run(() => {
							FirebaseTransferRequestInProgressUpdateLocationPost(this.currentInProgressKey, driverLatestLocationString, Enums.TransferInProgressMode.Driver);
						});						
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

		private void RequestClientLocationUpdates()
		{
			CreateTransferRequestInProgressSubscription();

			//Subscribe to Firebase to listen for updates on the Transfer Request In Progress
			//Any update comes push it to the local subject!
			if (firebaseTransferInProgressClientLocationChangeEventListener != null)
				firebaseTransferInProgressClientLocationDatabaseReference?.RemoveEventListener(firebaseTransferInProgressClientLocationChangeEventListener);

			firebaseTransferInProgressClientLocationDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference(Utils.GetFirebaseCollectionName<TransferInProgressRequest>())
					.Child(this.currentInProgressKey).Child("ClientLocation");

			firebaseTransferInProgressClientLocationChangeEventListener = new FirebaseTransferRequestInProgressLocationChangeEventListener(this);

			firebaseTransferInProgressClientLocationDatabaseReference.AddValueEventListener(firebaseTransferInProgressClientLocationChangeEventListener);
		}

		private void CreateTransferRequestInProgressSubscription()
		{
			DisposeTransferRequestInProgressSubscriptions();

			this.transferRequestInProgressClientLocationSubject = new Subject<string>();

			Func<Exception, IObservable<string>> timeoutExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					//if the client's location has not updated or is null after one minute show message - options "keep waiting the client.." - cancel!
					if (this.clientLatestLocation == null || ((DroidUtils.GetCurrentLocalDateTime() - this.clientLatestLocation.LatestUpdate).TotalMinutes >= 1))
					{
						Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
						{
							transferRequestNoClientResponseElapsedTime += 1;

							string message = $"{transferRequestNoClientResponseElapsedTime} " + GetString(Resource.String.InProgressTransferRequestNoClientUpdate);

							if (this.transferRequestInProgressDialog == null)
							{
								this.transferRequestInProgressDialog = UIHelper.GetAlert(this, GetString(Resource.String.TransferInProgress), message);
								this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Cancel), new TransferInProgressDriverAlertDialogListener(this, Enums.TransferRequestStatus.DriverCanceled));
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
					return this.transferRequestInProgressClientLocationObservable;
				}
				else
				{
					DisposeTransferRequestInProgressSubscriptions();
					return Observable.Empty<string>();
				}
			};

			this.transferRequestInProgressClientLocationObservable = this.transferRequestInProgressClientLocationSubject.AsObservable()
			.Timeout(TimeSpan.FromMinutes(1))
			.Catch(timeoutExceptionHandler);

			this.transferRequestInProgressClientLocationSubscription = this.transferRequestInProgressClientLocationObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
				{
					//Hide any timeout pop ups 
					this.transferRequestInProgressDialog?.Dismiss();

					//Reset the timer
					transferRequestNoClientResponseElapsedTime = default(int);

					string lat = response.Split("-")[0];
					string lng = response.Split("-")[1];
					LatLng clientsLocation = new LatLng(double.Parse(lat.Replace(',', '.'), CultureInfo.InvariantCulture), double.Parse(lng.Replace(',', '.'), CultureInfo.InvariantCulture));

					Location clientsLatestLocation = new Location("")
					{
						Latitude = clientsLocation.Latitude,
						Longitude = clientsLocation.Longitude
					};

					this.clientLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = clientsLatestLocation };

					ZoomOutAfterClientFirstLocation();

					AddMarkerOnMap(Enums.TransferInProgressMode.Client, clientsLocation);

					//if the client's latest location and the driver's latest location difference is for some time less than five 25 meters ask the driver to complete the Transfer Request
					float? distance = EvaluateDriverAndClientDistance();
					if (distance != null)
					{
						string distanceInKm = ((decimal)(distance / 1000.0)).ToString("N1", CultureInfo.InvariantCulture);

						if ((int)distance <= 25)
						{
							this.transferRequestInProgressDialog?.Dismiss();

							string message = GetString(Resource.String.InProgressTransferRequestDriverComplete);

							if (this.messageSnackBar == null)
							{
								this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
								this.messageSnackBar.SetActionTextColor(Color.White);
								this.messageSnackBar.Show();
							}
							else
							{
								TextView snackBarTextView = this.messageSnackBar.View.FindViewById<TextView>(Resource.Id.snackbar_text);
								if (snackBarTextView != null)
								{
									this.messageSnackBar.SetText(message);
								}
							}

							this.messageSnackBar.SetAction(GetString(Resource.String.OK), new SnackBarClickListener(this));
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

							if (this.messageSnackBar == null)
							{
								this.messageSnackBar = UIHelper.GetSnackBar(this.ParentView, message, Snackbar.LengthIndefinite);
								this.messageSnackBar.SetActionTextColor(Color.White);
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
				});
		}

		private void ZoomOutAfterClientFirstLocation()
		{
			if (this.hasZoomedAfterBothLocationUpdates)
			{
				return;
			}

			if (this.driverLatestLocation != null && this.clientLatestLocation != null)
			{
				LatLngBounds.Builder builder = new LatLngBounds.Builder();

				builder.Include(new LatLng(this.clientLatestLocation.LatestLocation.Latitude, this.clientLatestLocation.LatestLocation.Longitude));
				builder.Include(new LatLng(this.driverLatestLocation.LatestLocation.Latitude, this.driverLatestLocation.LatestLocation.Longitude));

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

				this.hasZoomedAfterBothLocationUpdates = true;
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

		private void RequestTransferRequestStatusUpdates()
		{
			//Subscribe to Firebase to listen for updates on the Transfer Request Status			
			if (firebaseStatusChangeEventListener != null)
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);

			firebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
					.Child(this.currentRequestKey).Child("Status");

			firebaseStatusChangeEventListener = new FirebaseTransferRequestInProgressStatusChangeListener(this, this.currentRequestKey);
			firebaseStatusDatabaseReference.AddValueEventListener(firebaseStatusChangeEventListener);
		}

		private void HandleCurrentLocation(Location location)
		{
			string driverLatestLocationString = $"{location.Latitude}-{location.Longitude}";

			if (this.driverLatestLocation == null)
			{
				CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(new LatLng(location.Latitude, location.Longitude), defaultZoomLevel);
				mMap?.MoveCamera(cameraUpdate);
			}

			Location latestLocation = new Location("") { Latitude = location.Latitude, Longitude = location.Longitude };

			this.driverLatestLocation = new TransferRequestInProgressLocationModel { LatestUpdate = DroidUtils.GetCurrentLocalDateTime(), LatestLocation = latestLocation };

			AddMarkerOnMap(Enums.TransferInProgressMode.Driver, new LatLng(location.Latitude, location.Longitude));

			Task.Run(() => {
				FirebaseTransferRequestInProgressUpdateLocationPost(this.currentInProgressKey, driverLatestLocationString, Enums.TransferInProgressMode.Driver);
			});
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

		private void DisposeHeartBeatSubscriptions()
		{
			this.heartBeatSubject?.Dispose();
			this.heartBeatSubject = null;
			this.heartBeatObservable = null;
			this.heartBeatSubscription?.Dispose();
			this.heartBeatSubscription = null;
		}

		private void DisposeSubscriptions()
		{
			DisposeLocationSubscriptions();

			DisposeTransferRequestInProgressSubscriptions();

			DisposeHeartBeatSubscriptions();

			if (firebaseInProgressTransferRequestsEventListener != null)
			{
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);
			}

			if (firebaseTransferInProgressClientLocationChangeEventListener != null)
			{
				firebaseTransferInProgressClientLocationDatabaseReference?.RemoveEventListener(firebaseTransferInProgressClientLocationChangeEventListener);
			}
			firebaseTransferInProgressClientLocationChangeEventListener = null;

			if (firebaseStatusChangeEventListener != null)
			{
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);
			}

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

			transferRequestNoClientResponseElapsedTime = default(int);
		}

		private void FirebaseTransferRequestInProgressUpdateLocationPost(string transferInProgressKey, string transferInProgressLocation, Enums.TransferInProgressMode clientordrivermode)
		{
			try
			{
				DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetFirebaseCollectionName<TransferInProgressRequest>()).Child(transferInProgressKey);
				Dictionary<string, Java.Lang.Object> updateData = new Dictionary<string, Java.Lang.Object>();
				updateData.Add(clientordrivermode == Enums.TransferInProgressMode.Client ? "ClientLocation" : "DriverLocation", transferInProgressLocation);
				databaseReference.UpdateChildren(updateData);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);

			}
		}

		private async Task<Tuple<Enums.TransferRequestStatus, bool>> UpdateTransferRequestStatus(string updateItemkey, Enums.TransferRequestStatus newStatus, Enums.TransferInProgressMode mode)
		{
			bool resultResponse = false;

			HotelHttpClient httpClient = null;
			try
			{
				httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				string serverAPIToken = await Xamarin.Essentials.SecureStorage.GetAsync("ServerAPIToken");
				httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

				string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
				httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

				HttpResponseMessage response = await httpClient.GetAsync(Urls.GetTransferRequestStatusUpdateUrl(updateItemkey, ((int)newStatus).ToString(), mode == Enums.TransferInProgressMode.Client ? "NaN" : HotelApplication.Instance.InstallationId)); ;
				resultResponse = response.IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
			finally
			{
				httpClient?.Dispose();
			}

			return new Tuple<Enums.TransferRequestStatus, bool>(newStatus, resultResponse);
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
				this.fusedLocationProviderClient.RequestLocationUpdates(Android.Gms.Location.LocationRequest.Create(), this.fusedLocationProviderListener, null);
			}
		}

		public void HandleTransferInProgressOtherLocationChange(string clientLocationString)
		{
			this.transferRequestInProgressClientLocationSubject.OnNext(clientLocationString);
		}

		public void HandleTransferRequestInProgressStatusChange(string status, string key)
		{
			TransferRequest transferRequestModel = TransferRequestModelsFactory.FromStatusAndKey(status, key);

			string message = null;

			if (transferRequestModel.Status == Enums.TransferRequestStatus.InProgress)
			{

			}
			else if (transferRequestModel.Status == Enums.TransferRequestStatus.UserCanceled)
			{
				message = GetString(Resource.String.InProgressTransferRequestClientCanceled);
			}

			if (!string.IsNullOrEmpty(message))
			{
				if (this.transferRequestInProgressDialog == null)
				{
					this.transferRequestInProgressDialog = UIHelper.GetAlert(this, GetString(Resource.String.TransferInProgress), message);
					this.transferRequestInProgressDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferInProgressDriverAlertDialogListener(this, transferRequestModel.Status));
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
			this.transferRequestInProgressClientLocationSubject?.Dispose();
			this.transferRequestInProgressClientLocationSubject = null;

			this.transferRequestInProgressClientLocationObservable = null;

			this.transferRequestInProgressClientLocationSubscription?.Dispose();
			this.transferRequestInProgressClientLocationSubscription = null;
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

		private class FirebaseTransferRequestEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<TransferInProgressDriverActivity> weakActivity;

			public FirebaseTransferRequestEventListener(TransferInProgressDriverActivity activity)
			{
				this.weakActivity = new WeakReference<TransferInProgressDriverActivity>(activity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakActivity.TryGetTarget(out TransferInProgressDriverActivity activity);
				if (activity != null && snapshot?.Value != null)
				{
					TransferRequest model = TransferRequestModelsFactory.FromSnapshot(snapshot);
					activity.HandleTransferRequest(model);
				}
			}
		}

	}
}