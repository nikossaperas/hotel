using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Gms.Common;
using Android.Gms.Location;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.Graphics;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using Firebase.Database;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AppCenter.Crashes;
using Android.Support.V4.View;
using Android.Views.Animations;
using System.Reactive.Concurrency;
using Com.Airbnb.Lottie;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Factories;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Java.Lang.Reflect;
using Java.Util;
using Xamarin.Essentials;
using Location = Android.Locations.Location;
using Object = Java.Lang.Object;
using Framework.Helpers;
using Hotel.Droid.Listeners;
using Hotel.Droid.Services;
using Locale = Java.Util.Locale;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class TransferRequestActivity : AbstractActivity, ICurrentLocationListener, IOnMapReadyCallback
	{
		private GoogleMap mMap;
		private LocationManager locationManager;
		private Android.Locations.ILocationListener networkLocationListener;
		private Android.Locations.ILocationListener gpsLocationListener;
		private FusedLocationProviderClient fusedLocationProviderClient;
		private LocationCallbackBase fusedLocationProviderListener;

		private GetAddressTask getAddressTask;
		private FirebaseTransferRequestsPostTask firebaseTransferRequestTask;
		private GetRouteTask getRouteTask;

		private CustomMapFragment mapFragment;
		private AppCompatImageView mapCenterPointer;
		private RadioButton currentLocationCheckbox;
		private RadioButton locationFromMapCheckbox;
		private RadioButton hotelCheckbox;
		private AppCompatImageView backToPickUpLocation;
		private LottieAnimationView mapCenterAnimationView;
		private HorizontalScrollView horizontalScrollView;

		private ViewPager viewPager;
		private Subject<Location> currentLocationSubject;
		private IObservable<Location> currentLocationObservable;
		private IDisposable currentLocationSubscription;

		private LatLng pickUpLatLong;
		private LatLng destinationLatLong;
		private string pickUpAddress;
		private string destinationAddress;
		private Marker pickUpMarker;
		private Marker destinationMarker;
		private Android.Gms.Maps.Model.Polyline routePolyline;

		private bool pickUpLocationIsFromMap;
		private float defaultZoomLevel = 15f;
		private LatLng hotelLatLong = new LatLng(Constants.HotelLatitude, Constants.HotelLongitude);

		private Enums.TransferRequestMode currentMode = Enums.TransferRequestMode.PickUp;

		private Subject<TransferRequest> transferRequestSubject;
		private IObservable<TransferRequest> transferRequestObservable;
		private IDisposable transferRequestSubscription;
		private string transferRequestCost;
		private TransferRequest transferRequest;

		private CustomAlertDialog transferRequestDialog;
		private int transferRequestNoDriverResponseElapsedTime = default(int);

		private DatabaseReference firebaseStatusDatabaseReference;
		private IValueEventListener firebaseStatusChangeEventListener;

		private Query firebaseCheckForInProgressTransferRequestsQuery;
		private IValueEventListener firebaseInProgressTransferRequestsEventListener;

		public TransferRequestActivity()
		{
			// Required empty public constructor
		}

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_transfer_request);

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

			titleBarTextView.Text = GetString(Resource.String.TransferRequest);
			this.SupportActionBar.CustomView = titleBarView;
		}


		public void Init()
		{
			this.ParentView = this.FindViewById<View>(Resource.Id.activity_transfer_request_constraint_layout);

			this.mapCenterPointer = FindViewById<AppCompatImageView>(Resource.Id.transfer_request_map_center_pointer);
			this.mapCenterAnimationView = FindViewById<LottieAnimationView>(Resource.Id.transfer_request_map_center_pointer_animation);
			this.currentLocationCheckbox = FindViewById<RadioButton>(Resource.Id.transfer_request_use_current_location_checkbox);
			this.locationFromMapCheckbox = FindViewById<RadioButton>(Resource.Id.transfer_request_location_from_map_checkbox);
			this.hotelCheckbox = FindViewById<RadioButton>(Resource.Id.transfer_request_ilianthos_houses_checkbox);
			this.backToPickUpLocation = FindViewById<AppCompatImageView>(Resource.Id.transfer_request_back);
			this.mapFragment = SupportFragmentManager.FindFragmentById(Resource.Id.transfer_request_map_container) as CustomMapFragment;
			this.horizontalScrollView = FindViewById<HorizontalScrollView>(Resource.Id.transfer_request_horizontal_scrollView_pager_wrapper);
			this.viewPager = FindViewById<ViewPager>(Resource.Id.transfer_request_viewpager);

			if (this.mapCenterPointer == null || this.mapCenterAnimationView == null || this.currentLocationCheckbox == null ||
				this.locationFromMapCheckbox == null || this.hotelCheckbox == null || this.backToPickUpLocation == null ||
				this.mapFragment == null || this.horizontalScrollView == null || this.viewPager == null)
				return;

			backToPickUpLocation.SetOnClickListener(new BackClickListener(this));
			mapFragment.mTouchView?.SetTouchListener(new MapTouchListener(this));
			horizontalScrollView.Enabled = false;
			viewPager.Adapter = new TransferRequestPagerAdapter(new ButtonClickListener(this));

			//Slowing down the pager scrolling
			try
			{
				Field mScroller = Java.Lang.Class.FromType(typeof(ViewPager)).GetDeclaredField("mScroller");
				mScroller.Accessible = true;
				FixedSpeedScroller scroller = new FixedSpeedScroller(this, new DecelerateInterpolator());
				mScroller.Set(viewPager, scroller);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}


			if (mMap == null)
			{
				mapFragment?.GetMapAsync(this);
			}

			if (networkLocationListener == null || gpsLocationListener == null || fusedLocationProviderListener == null)
			{
				this.transferRequest = null;

				this.pickUpLatLong = null;
				this.pickUpAddress = string.Empty;
				this.pickUpMarker?.Remove();
				this.pickUpMarker = null;

				this.destinationLatLong = null;
				this.destinationAddress = string.Empty;
				this.destinationMarker?.Remove();
				this.destinationMarker = null;

				this.routePolyline?.Remove();
				this.routePolyline = null;

				currentLocationCheckbox.SetOnClickListener(null);
				currentLocationCheckbox.Checked = true;
				currentLocationCheckbox.SetOnClickListener(new CurrentLocationCheckBoxCheckChangesListener(this));

				locationFromMapCheckbox.SetOnClickListener(null);
				locationFromMapCheckbox.Checked = false;
				locationFromMapCheckbox.SetOnClickListener(new CurrentLocationCheckBoxCheckChangesListener(this));

				hotelCheckbox.SetOnClickListener(null);
				hotelCheckbox.Checked = false;
				hotelCheckbox.SetOnClickListener(new CurrentLocationCheckBoxCheckChangesListener(this));

				SetPickUpLocationUI(true);

				if (ServicesProvider.FirebaseClient.Instance == null)
				{
					UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error_message), Snackbar.LengthLong);
				}
				else
				{
					if (ServicesProvider.FirebaseClient.User == null)
					{
						InitTransferRequestFlow();
					}
					else
					{
						CheckForInProgressTransferRequests();
					}
				}
			}
		}

		private void EnableProgressBar()
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter?.EnableProgressBar((int)this.currentMode);
		}

		private void DisableProgressBar()
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter?.DisableProgressBar((int)this.currentMode);
		}

		private void DisableButton()
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter?.DisableButton((int)this.currentMode);
		}

		private void EnableButton()
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter?.EnableButton((int)this.currentMode);
		}

		private void SetText(string text, string text2 = null, string text3 = null)
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter?.SetText((int)this.currentMode, text, text2, text3);
		}

		public void CustomPickUpLocationStartSetting()
		{
			if (currentMode == Enums.TransferRequestMode.RequestTransfer)
			{
				return;
			}

			//Uncheck Current location checkbox
			locationFromMapCheckbox.Checked = true;
			GetLocationFromMap();

			this.routePolyline?.Remove();
			this.routePolyline = null;
		}

		public void CustomPickUpLocationWhileSetting()
		{
			if (currentMode == Enums.TransferRequestMode.RequestTransfer)
			{
				return;
			}

			if (currentMode == Enums.TransferRequestMode.PickUp)
			{
				this.pickUpMarker?.Remove();
			}
			else if (currentMode == Enums.TransferRequestMode.Destination)
			{
				this.destinationMarker?.Remove();
			}


			mapCenterPointer.SetImageResource(Resource.Drawable.ic_menu_small_circle_solid_red);
			//Start map center Animation 
			MapCenterAnimation(true);
		}

		private void MapCenterAnimation(bool show)
		{
			if (show)
			{
				if (mapCenterAnimationView.Visibility == ViewStates.Gone)
				{
					mapCenterAnimationView.Visibility = ViewStates.Visible;
					mapCenterAnimationView.Progress = 0f;
					mapCenterAnimationView.Speed = 2;
					mapCenterAnimationView.RepeatCount = LottieDrawable.Infinite;
					mapCenterAnimationView.PlayAnimation();
				}
			}
			else
			{
				mapCenterAnimationView.Visibility = ViewStates.Gone;
				mapCenterAnimationView.Progress = 0f;
				mapCenterAnimationView.PauseAnimation();
			}
		}

		public void CustomPickUpLocationSet()
		{
			if (mMap == null || currentMode == Enums.TransferRequestMode.RequestTransfer)
			{
				return;
			}

			mapCenterPointer.Visibility = ViewStates.Gone;
			//Cancel map center Animation 
			MapCenterAnimation(false);

			//Show the progress bar
			EnableProgressBar();

			this.getAddressTask?.Cancel(true);

			//get middle of map and set pick up location
			Location location = new Location("")
			{
				Latitude = mMap.CameraPosition.Target.Latitude,
				Longitude = mMap.CameraPosition.Target.Longitude
			};

			this.getAddressTask = new GetAddressTask(this, location);
			this.getAddressTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void RadioButtonsClickChanged(int id)
		{
			switch (id)
			{
				case Resource.Id.transfer_request_use_current_location_checkbox:
					{
						//Show the progress bar
						EnableProgressBar();

						//Set text to default
						this.pickUpAddress = string.Empty;
						SetText(GetString(Resource.String.TransferRequestPickUpLocationCurrentLocation));

						this.pickUpLocationIsFromMap = false;

						if (InitializeLocationManager() && CheckGPSPermission())
						{
							RequestLocationUpdates();
						}
						break;
					}

				case Resource.Id.transfer_request_ilianthos_houses_checkbox:
					{
						SetMapOnHotel(false);
						break;
					}
				case Resource.Id.transfer_request_location_from_map_checkbox:
					{
						GetLocationFromMap();
						break;
					}
				default:
					{
						break;
					}
			}
		}

		private void GetLocationFromMap()
		{
			if (currentMode == Enums.TransferRequestMode.PickUp)
			{
				//Dispose subscriptions 
				DisposeLocationSubscriptions();

				this.pickUpLocationIsFromMap = true;

				//Set text to default
				SetText(GetString(Resource.String.MoveMap));

				this.pickUpMarker?.Remove();
			}
			else if (currentMode == Enums.TransferRequestMode.Destination)
			{
				//Set text to default
				SetText(GetString(Resource.String.MoveMap));

				this.destinationMarker?.Remove();
			}

			//Set and show the pointer
			mapCenterPointer.SetImageResource(Resource.Drawable.ic_menu_small_circle_solid_red);
			mapCenterPointer.Visibility = ViewStates.Visible;

			//Disable next button
			DisableButton();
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

			//NetworkLcation Listener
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

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			mMap = googleMap;

			SetMapOnHotel(true);
		}

		public void SetMapOnHotel(bool initialization)
		{
			CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(hotelLatLong, defaultZoomLevel);
			mMap.MoveCamera(cameraUpdate);

			if (!initialization)
			{
				this.getAddressTask?.Cancel(true);

				Location hotelLocation = new Location("");
				hotelLocation.Latitude = hotelLatLong.Latitude;
				hotelLocation.Longitude = hotelLatLong.Longitude;
				this.getAddressTask = new GetAddressTask(this, hotelLocation);
				this.getAddressTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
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
					//Show the progress bar
					EnableProgressBar();
					RequestLocationUpdates();
				}
				else
				{
					UIHelper.ShowSnackBar(this, GetString(Resource.String.no_gps_permission_message), Snackbar.LengthLong);
				}
			}
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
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

			this.getAddressTask?.Cancel(true);
			this.getAddressTask = null;

			this.getRouteTask?.Cancel(true);
			this.getRouteTask = null;

			this.currentLocationSubscription?.Dispose();
			this.currentLocationObservable = null;
			this.currentLocationSubject?.Dispose();
		}

		public void DisposeFirebaseSubscriptions()
		{
			if (firebaseInProgressTransferRequestsEventListener != null)
			{
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);
			}
			firebaseInProgressTransferRequestsEventListener = null;

			if (firebaseStatusChangeEventListener != null)
			{
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);
			}
			firebaseStatusChangeEventListener = null;
		}

		public void DisposeTransferRequestSubscriptions()
		{
			this.firebaseTransferRequestTask?.Cancel(true);
			this.firebaseTransferRequestTask = null;

			this.transferRequestSubject?.Dispose();
			this.transferRequestSubject = null;

			this.transferRequestObservable = null;

			this.transferRequestSubscription?.Dispose();
			this.transferRequestSubscription = null;
		}

		public void DisposeSubscriptions()
		{
			DisposeLocationSubscriptions();

			DisposeTransferRequestSubscriptions();

			DisposeFirebaseSubscriptions();

			this.transferRequest = null;
			this.pickUpLocationIsFromMap = false;

			this.transferRequestDialog?.Dismiss();
			this.transferRequestDialog = null;

			this.transferRequestNoDriverResponseElapsedTime = default(int);

			this.mapCenterAnimationView?.CancelAnimation();
		}

		public void LocationUpdate(Location location)
		{
			if (!currentLocationSubject.IsDisposed && currentLocationSubject != null)
			{
				currentLocationSubject.OnNext(location);
			}
		}

		private void HandleCurrentLocation(Location location)
		{
			DisposeLocationSubscriptions();

			this.getAddressTask = new GetAddressTask(this, location);
			this.getAddressTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleLocationAndAddress(string address, Location location)
		{
			LatLng setLatLng = new LatLng(location.Latitude, location.Longitude);

			//Determine if they go back home
			string finalAddress = address;

			if (string.IsNullOrEmpty(finalAddress))
			{
				if (currentMode == Enums.TransferRequestMode.PickUp)
				{
					finalAddress = GetString(Resource.String.PointAOnMap);
				}
				if (currentMode == Enums.TransferRequestMode.Destination)
				{
					finalAddress = GetString(Resource.String.PointBOnMap);
				}
			}

			if (location.Latitude == hotelLatLong.Latitude && location.Longitude == hotelLatLong.Longitude)
			{
				finalAddress = Constants.HotelName;
			}

			//Set the location text
			//var formattedAddress = finalAddress;
			SetText(finalAddress);

			//Set the Map
			CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(setLatLng, mMap.CameraPosition.Zoom);
			mMap.MoveCamera(cameraUpdate);

			//Hide the progress bar
			DisableProgressBar();

			//Add Marker
			Marker currentLocationMarker = AddMarkerOnMap(currentMode, setLatLng);
			currentLocationMarker.ShowInfoWindow();

			//Change the middle icon color and hide it
			mapCenterPointer.SetImageResource(Resource.Drawable.ic_menu_small_circle_solid);
			mapCenterPointer.Visibility = ViewStates.Gone;

			if (currentMode == Enums.TransferRequestMode.PickUp)
			{
				this.pickUpLatLong = setLatLng;
				this.pickUpAddress = finalAddress;
				this.pickUpMarker?.Remove();
				this.pickUpMarker = currentLocationMarker;
			}
			else if (currentMode == Enums.TransferRequestMode.Destination)
			{
				this.destinationLatLong = setLatLng;
				this.destinationAddress = finalAddress;
				this.destinationMarker?.Remove();
				this.destinationMarker = currentLocationMarker;
			}

			//Enable next button
			EnableButton();
		}

		private void SetPickUpLocationUI(bool initialization)
		{
			DisableProgressBar();

			currentMode = Enums.TransferRequestMode.PickUp;
			viewPager.CurrentItem = (int)currentMode;

			currentLocationCheckbox.Visibility = ViewStates.Visible;
			currentLocationCheckbox.Checked = !this.pickUpLocationIsFromMap;

			locationFromMapCheckbox.Visibility = ViewStates.Visible;
			locationFromMapCheckbox.Checked = this.pickUpLocationIsFromMap;

			hotelCheckbox.Visibility = ViewStates.Gone;
			backToPickUpLocation.Visibility = ViewStates.Gone;

			SetText(string.IsNullOrEmpty(this.pickUpAddress) ? GetString(Resource.String.CurrentLocation) : this.pickUpAddress);

			if (initialization)
			{
				DisableButton();
			}
			else
			{
				//Move the map to the set pickup position
				mMap.MoveCamera(CameraUpdateFactory.NewLatLngZoom(new LatLng(this.pickUpLatLong.Latitude, this.pickUpLatLong.Longitude), mMap.CameraPosition.Zoom));
				this.pickUpMarker?.Remove();

				//Re add the marker	
				this.pickUpMarker = AddMarkerOnMap(Enums.TransferRequestMode.PickUp, this.pickUpLatLong);
				this.pickUpMarker.ShowInfoWindow();

				mapCenterPointer.SetImageResource(Resource.Drawable.ic_menu_small_circle_solid);

				this.routePolyline?.Remove();
				this.routePolyline = null;

				EnableButton();
			}
		}

		private void SetDestinationLocationUI()
		{
			DisableProgressBar();

			locationFromMapCheckbox.Visibility = ViewStates.Visible;
			currentLocationCheckbox.Visibility = ViewStates.Gone;
			hotelCheckbox.Visibility = ViewStates.Visible;
			backToPickUpLocation.Visibility = ViewStates.Visible;

			Enums.TransferRequestMode previousMode = currentMode;

			currentMode = Enums.TransferRequestMode.Destination;
			viewPager.CurrentItem = (int)currentMode;

			if (previousMode == Enums.TransferRequestMode.PickUp)
			{
				locationFromMapCheckbox.Checked = true;
				GetLocationFromMap();
				this.pickUpMarker?.Remove();
			}
			else if (previousMode == Enums.TransferRequestMode.RequestTransfer)
			{
				EnableButton();
			}

			SetText(string.IsNullOrEmpty(this.destinationAddress) ? GetString(Resource.String.MoveMap) : this.destinationAddress);
		}

		private void SetRequestTransferUI()
		{
			DisableProgressBar();

			locationFromMapCheckbox.Visibility = ViewStates.Gone;
			currentLocationCheckbox.Visibility = ViewStates.Gone;
			hotelCheckbox.Visibility = ViewStates.Gone;
			backToPickUpLocation.Visibility = ViewStates.Visible;

			currentMode = Enums.TransferRequestMode.RequestTransfer;
			viewPager.CurrentItem = (int)currentMode;

			//Evaluate the Cost!
			Location destinationLocation = new Location("")
			{
				Latitude = this.destinationLatLong.Latitude,
				Longitude = this.destinationLatLong.Longitude
			};

			Location pickUpLocation = new Location("")
			{
				Latitude = this.pickUpLatLong.Latitude,
				Longitude = this.pickUpLatLong.Longitude
			};

			int distanceInMeters = (int)destinationLocation.DistanceTo(pickUpLocation);
			double distanceInKm = (distanceInMeters * 0.001);
			this.transferRequestCost = ((int)(distanceInKm * Constants.TransferCostPerKilometer)).ToString();//Charge: 3 Euro per km

			EnableButton();
			SetText(this.pickUpAddress, this.destinationAddress, $"Cost \n {this.transferRequestCost} €");
		}

		protected override void OnStop()
		{
			CancelCurrentTransferRequest();
			DisposeSubscriptions();
			base.OnStop();
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
		}

		public void OnBackClicked()
		{
			//Close any open dialogs
			transferRequestDialog?.Dismiss();
			transferRequestDialog = null;

			//Dispose any Transfer Request Subscriptions
			DisposeTransferRequestSubscriptions();

			if (currentMode == Enums.TransferRequestMode.Destination)
			{
				//Clean any Destination info
				this.destinationAddress = string.Empty;
				this.destinationMarker?.Remove();
				this.destinationLatLong = null;
				this.routePolyline?.Remove();
				this.routePolyline = null;
				SetPickUpLocationUI(false);
			}

			if (currentMode == Enums.TransferRequestMode.RequestTransfer)
			{
				SetDestinationLocationUI();
			}
		}

		public async void OnButtonClicked()
		{
			if (currentMode == Enums.TransferRequestMode.PickUp)
			{
				SetDestinationLocationUI();
			}
			else if (currentMode == Enums.TransferRequestMode.Destination)
			{
				RequestRoute();
				SetRequestTransferUI();
			}
			else if (currentMode == Enums.TransferRequestMode.RequestTransfer)
			{
				if (decimal.Parse(this.transferRequestCost) == 0)
					return;

				if (!(await ServicesProvider.Account.ValidReservation()))
				{
					this.transferRequestDialog?.Dismiss();
					this.transferRequestDialog = new CustomAlertDialog(this, GetString(Resource.String.NotLoggedInText), cancelAnimation: true);
					this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
					this.transferRequestDialog.SetCancelable(true);
					this.transferRequestDialog.Show();
				}
				else if (await ServicesProvider.Account.HasReservationExpired())
				{
					this.transferRequestDialog?.Dismiss();
					this.transferRequestDialog = new CustomAlertDialog(this, GetString(Resource.String.ExpiredReservation), cancelAnimation: true);
					this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
					this.transferRequestDialog.SetCancelable(true);
					this.transferRequestDialog.Show();
				}
				else
				{
					if (ServicesProvider.FirebaseClient.User == null)
					{
						await Task.Run(async () =>
						{
							await ServicesProvider.FirebaseClient.Authorize();

							if (!(HotelApplication.Instance.GetCurrentActivity() is TransferRequestActivity) ||
								HotelApplication.Instance.IsAppInBackground)
							{
								return;
							}

							MainThread.BeginInvokeOnMainThread(() =>
								{
									if (ServicesProvider.FirebaseClient.User == null)
									{

										this.transferRequestDialog?.Dismiss();
										this.transferRequestDialog = new CustomAlertDialog(this, GetString(Resource.String.general_error), cancelAnimation: true);
										this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
										this.transferRequestDialog.SetCancelable(true);
										this.transferRequestDialog.Show();
									}
									else
									{
										DisableButton();
										EnableProgressBar();
										RequestTransfer();
									}
								});

						});
					}
					else
					{
						DisableButton();
						EnableProgressBar();
						RequestTransfer();
					}
				}
			}
		}

		private void RequestTransfer()
		{
			string appCenterInstallId = HotelApplication.Instance.InstallationId;

			string total = $"{decimal.Parse(this.transferRequestCost):0.00}";

			this.transferRequest = TransferRequestModelsFactory.NewTransferRequest(appCenterInstallId, this.pickUpLatLong, this.destinationLatLong, total, this.pickUpAddress, this.destinationAddress);

			this.firebaseTransferRequestTask = new FirebaseTransferRequestsPostTask(this, this.transferRequest);
			this.firebaseTransferRequestTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void RequestRoute()
		{
			Location pickUpLocation = new Location("")
			{
				Latitude = this.pickUpLatLong.Latitude,
				Longitude = this.pickUpLatLong.Longitude
			};

			Location destinationLocation = new Location("")
			{
				Latitude = this.destinationLatLong.Latitude,
				Longitude = this.destinationLatLong.Longitude
			};

			this.getRouteTask = new GetRouteTask(this, pickUpLocation, destinationLocation);
			this.getRouteTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void CheckForInProgressTransferRequests()
		{
			if (firebaseInProgressTransferRequestsEventListener != null)
			{
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);
			}

			if (firebaseCheckForInProgressTransferRequestsQuery == null)
			{
				string installationId = HotelApplication.Instance.InstallationId;

				firebaseCheckForInProgressTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
										.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
										.OrderByChild("InstallationId_Status").EqualTo($"{installationId}_{((int)Enums.TransferRequestStatus.InProgress)}").LimitToFirst(1);
			}

			firebaseInProgressTransferRequestsEventListener = new FirebaseTransferRequestInProgressEventListener(this);

			firebaseCheckForInProgressTransferRequestsQuery.AddListenerForSingleValueEvent(firebaseInProgressTransferRequestsEventListener);
		}

		private void HandleCheckForInProgressTransferRequests(TransferRequest inprogressTransferRequest)
		{
			//Remove the InProgressListener
			if (firebaseInProgressTransferRequestsEventListener != null)
				firebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(firebaseInProgressTransferRequestsEventListener);

			if (inprogressTransferRequest != null)
			{
				this.transferRequestDialog?.Dismiss();
				this.transferRequestDialog = new CustomAlertDialog(this, GetString(Resource.String.PendingTransferRequest), cancelAnimation: true);
				this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferAlertDialogListener(this, Enums.TransferRequestStatus.InProgress));
				this.transferRequestDialog.SetCancelable(false);
				this.transferRequestDialog.Show();
			}
			else
			{
				InitTransferRequestFlow();
			}
		}

		private void InitTransferRequestFlow()
		{
			if (InitializeLocationManager() && CheckGPSPermission())
			{
				//Show the progress bar
				EnableProgressBar();
				RequestLocationUpdates();
			}
		}

		private void HandleRoute(List<LatLng> routePoints)
		{
			if (routePoints.Any())
			{
				PolylineOptions options = new PolylineOptions();
				options.Visible(true);

				routePoints.ForEach(routePoint => { options.Add(routePoint); });

				this.routePolyline?.Remove();
				this.routePolyline = mMap?.AddPolyline(options);

				LatLngBounds.Builder builder = new LatLngBounds.Builder();
				routePoints.ForEach(routePoint => { builder.Include(routePoint); });
				LatLngBounds bounds = builder.Build();

				//Zoom out so that the route is visible
				int padding = 150; // offset from edges of the map in pixels
				CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngBounds(bounds, padding);
				mMap?.AnimateCamera(cameraUpdate);
			}

			//Remove and re-ad the markers
			this.pickUpMarker?.Remove();
			this.destinationMarker?.Remove();
			this.pickUpMarker = AddMarkerOnMap(Enums.TransferRequestMode.PickUp, this.pickUpLatLong);
			this.destinationMarker = AddMarkerOnMap(Enums.TransferRequestMode.Destination, this.destinationLatLong);
		}

		private Marker AddMarkerOnMap(Enums.TransferRequestMode mode, LatLng setLatLng)
		{
			MarkerOptions currentLocationMarkerOptions = new MarkerOptions();
			currentLocationMarkerOptions.SetPosition(setLatLng);
			currentLocationMarkerOptions.SetTitle(mode == Enums.TransferRequestMode.PickUp ? GetString(Resource.String.PickUpLocation) : GetString(Resource.String.DestinationLocation));

			Bitmap bitmap = BitmapFactory.DecodeResource(this.Resources,
				mode == Enums.TransferRequestMode.PickUp ? Resource.Drawable.pick_up : Resource.Drawable.destination);

			if (bitmap != null)
			{
				Bitmap smallMarker = Bitmap.CreateScaledBitmap(bitmap, 125, 125, false);
				BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);
				currentLocationMarkerOptions.SetIcon(smallMarkerIcon);
			}

			currentLocationMarkerOptions.Draggable(false);

			Marker currentLocationMarker = mMap.AddMarker(currentLocationMarkerOptions);
			return currentLocationMarker;
		}

		private void HandleFirebaseTransferResponse(string key)
		{
			//Send Notification to Transfer Request Partner
			PostTransferRequestNotificationTask notificationTask = new PostTransferRequestNotificationTask(key);
			notificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);

			CreateTransferRequestSubscription(key);

			//Subscribe to Firebase to listen for updates on the Transfer Request
			//Any update comes push it to the local subject!
			if (firebaseStatusChangeEventListener != null)
			{
				firebaseStatusDatabaseReference?.RemoveEventListener(firebaseStatusChangeEventListener);
			}

			firebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer))
					.Child(key).Child("Status");

			firebaseStatusChangeEventListener = new FirebaseTransferRequestStatusChangeListener(this, key);

			firebaseStatusDatabaseReference.AddValueEventListener(firebaseStatusChangeEventListener);
		}

		private void HandleTransferRequestStatusChange(string status, string key)
		{
			TransferRequest transferRequestModel = TransferRequestModelsFactory.FromFirebaseObject(status, key);

			this.transferRequest.Status = transferRequestModel.Status;

			if (transferRequestModel.Status == Enums.TransferRequestStatus.Received)
			{

			}
			else
			{
				DisableProgressBar();
				this.transferRequestSubject.OnNext(transferRequestModel);
			}
		}

		private async void HandleTransferRequestDialogSelection(Enums.TransferRequestStatus action)
		{
			//Pressed Ok! when the driver accepted the request
			if (action == Enums.TransferRequestStatus.Accepted)
			{
				string currentFirebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

				Intent paymentActivityIntent = new Intent(Application.Context, typeof(StripePaymentActivity));

				paymentActivityIntent.PutExtra("RequestKey", this.transferRequest.Key);
				paymentActivityIntent.PutExtra("RequestType", Enums.PaymentType.TransferRequest);
				paymentActivityIntent.PutExtra("FirebaseUserToken", currentFirebaseUserToken);
				paymentActivityIntent.PutExtra("ClosePaymentAfterResponse", (!string.IsNullOrEmpty(this.transferRequest.ScheduleTime)).ToString());

				this.StartActivity(paymentActivityIntent);
			}
			else if (action == Enums.TransferRequestStatus.UserCanceled)
			{
				//Pressed Cancel - do not wait any more and cancel the request
				DisposeFirebaseSubscriptions();

				//Update the status of the transfer request to canceled
				if (!string.IsNullOrEmpty(this.transferRequest.Key))
				{
					FirebaseTransferRequestUpdateStatusTask cancelRequestTransferTask = new FirebaseTransferRequestUpdateStatusTask(this.transferRequest.Key, HotelApplication.Instance.InstallationId, Enums.TransferRequestStatus.UserCanceled);
					cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
				}

				this.transferRequestNoDriverResponseElapsedTime = default(int);

				DisposeTransferRequestSubscriptions();

				EnableButton();
				DisableProgressBar();
			}
			else if (action == Enums.TransferRequestStatus.Declined)
			{
				//The diver denied the request
			}
			else if (action == Enums.TransferRequestStatus.InProgress)
			{
				Intent transferInProgressClientActivity = new Intent(this, typeof(TransferInProgressClientActivity));
				StartActivity(transferInProgressClientActivity);
			}

			this.transferRequestDialog?.Dismiss();
			this.transferRequestDialog = null;
		}

		private void CreateTransferRequestSubscription(string key)
		{
			DisposeTransferRequestSubscriptions();

			this.transferRequestSubject = new Subject<TransferRequest>();
			this.transferRequest.Key = key;

			Func<Exception, IObservable<TransferRequest>> timeOutExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					this.transferRequestNoDriverResponseElapsedTime += 15;
					int minutes = (TimeSpan.FromSeconds(this.transferRequestNoDriverResponseElapsedTime)).Minutes;

					bool keepWaiting = minutes < 3;

					MainThread.BeginInvokeOnMainThread(() =>
					{
						string minutesString = string.Empty;

						if (minutes >= 1)
						{
							minutesString = minutes.ToString();
							if (this.transferRequestNoDriverResponseElapsedTime % 60 == 30)
							{
								minutesString += ".5";
							}
							else if ((this.transferRequestNoDriverResponseElapsedTime - 15) > 0 && (this.transferRequestNoDriverResponseElapsedTime - 15) % 60 == 30)
							{
								minutesString += ".5";
							}
						}

						if (keepWaiting)
						{
							string replacementmessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.transferRequestNoDriverResponseElapsedTime} seconds";

							string message = "{0} " + GetString(Resource.String.TransferRequestCancelOption);

							if (this.transferRequestDialog == null)
							{
								this.transferRequestDialog = new CustomAlertDialog(this, String.Format(message, "15 seconds"), cancelAnimation: false);
								this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.Cancel), new TransferAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
								this.transferRequestDialog.SetCancelable(false);
								this.transferRequestDialog.Show();
							}
							else
							{
								if (this.transferRequestDialog.IsShowing)
								{
									this.transferRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
								}
								else
								{
									this.transferRequestDialog.SetMessageAndAnimation(String.Format(message, "15 seconds"), cancelAnimation: false);
									this.transferRequestDialog.Show();
								}
							}
						}
						//After 3 minutes do not let the user wait any more - promt cancel dialog
						else
						{
							if (this.transferRequestDialog == null)
							{
								this.transferRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
							}

							this.transferRequestDialog.SetMessageAndResetAnimation(GetString(Resource.String.TransferRequestStuffNotAvailable));

							Button positiveButton = this.transferRequestDialog.GetButton((int)DialogButtonType.Positive);
							this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
							if (positiveButton != null)
							{
								positiveButton.Text = GetString(Resource.String.OK);
							}

							this.transferRequestDialog.SetCancelable(false);
							this.transferRequestDialog.Show();
						}
					});

					if (keepWaiting)
					{
						return this.transferRequestObservable;
					}
					else
					{
						DisposeFirebaseSubscriptions();
						DisposeTransferRequestSubscriptions();

						return System.Reactive.Linq.Observable.Empty<TransferRequest>();
					}
				}
				else
				{
					DisposeFirebaseSubscriptions();
					DisposeTransferRequestSubscriptions();

					return System.Reactive.Linq.Observable.Empty<TransferRequest>();
				}
			};

			this.transferRequestObservable = this.transferRequestSubject.AsObservable()
				.Timeout(TimeSpan.FromSeconds(15))
				.Catch(timeOutExceptionHandler);

			this.transferRequestSubscription = this.transferRequestObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
			{
				//Hide any timeout pop ups 
				if (this.transferRequestDialog == null)
				{
					this.transferRequestDialog = new CustomAlertDialog(this, string.Empty, cancelAnimation: true);
				}

				if (response.Status == Enums.TransferRequestStatus.Accepted)
				{
					DisposeFirebaseSubscriptions();
					DisposeTransferRequestSubscriptions();

					this.transferRequestDialog.SetMessageAndAnimation(GetString(Resource.String.TransferRequestAccepted), cancelAnimation: true);
					Button positiveButton = this.transferRequestDialog.GetButton((int)DialogButtonType.Positive);
					this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferAlertDialogListener(this, Enums.TransferRequestStatus.Accepted));
					if (positiveButton != null)
					{
						positiveButton.Text = GetString(Resource.String.OK);
					}
					this.transferRequestDialog.Show();
				}
				else if (response.Status == Enums.TransferRequestStatus.Received)
				{

				}
				else if (response.Status == Enums.TransferRequestStatus.Declined)
				{
					DisposeFirebaseSubscriptions();
					DisposeTransferRequestSubscriptions();

					this.transferRequestDialog.SetMessageAndAnimation(GetString(Resource.String.TransferRequestDeclined), cancelAnimation: true);
					this.transferRequestDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new TransferAlertDialogListener(this, Enums.TransferRequestStatus.Declined));
					Button positiveButton = this.transferRequestDialog.GetButton((int)DialogButtonType.Positive);
					if (positiveButton != null)
					{
						positiveButton.Text = GetString(Resource.String.OK);
					}
					this.transferRequestDialog.Show();
					EnableButton();
				}
			});
		}

		private void CancelCurrentTransferRequest()
		{
			if (this.transferRequest?.Status != Enums.TransferRequestStatus.Received)
				return;

			//Update the status of the service request to canceled
			if (!string.IsNullOrEmpty(this.transferRequest?.Key))
			{
				FirebaseTransferRequestUpdateStatusTask cancelRequestTransferTask = new FirebaseTransferRequestUpdateStatusTask(this.transferRequest.Key, HotelApplication.Instance.InstallationId, Enums.TransferRequestStatus.UserCanceled);
				cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private class MapTouchListener : Object, View.IOnTouchListener
		{
			private WeakReference<TransferRequestActivity> weekTransferRequestFragment;

			public MapTouchListener(TransferRequestActivity transferRequestActivity)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
			}

			public bool OnTouch(View v, MotionEvent e)
			{
				this.weekTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				if (transferRequestFragment != null)
				{
					switch (e.Action)
					{
						case MotionEventActions.Down:
							{
								transferRequestFragment.CustomPickUpLocationStartSetting();
								break;
							}

						case MotionEventActions.Move:
							{
								transferRequestFragment.CustomPickUpLocationWhileSetting();
								break;
							}
						case MotionEventActions.Up:
							{
								transferRequestFragment.CustomPickUpLocationSet();
								break;
							}
					}
				}
				return false;
			}
		}

		private class CurrentLocationCheckBoxCheckChangesListener : Object, View.IOnClickListener
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;

			public CurrentLocationCheckBoxCheckChangesListener(TransferRequestActivity transferRequestActivity)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
			}

			public void OnClick(View v)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				if (transferRequestFragment != null)
				{
					bool isChecked = ((RadioButton)v).Checked;
					if (isChecked)
					{
						transferRequestFragment.RadioButtonsClickChanged(v.Id);
					}
				}
			}
		}

		private class BackClickListener : Object, View.IOnClickListener
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;

			public BackClickListener(TransferRequestActivity transferRequestActivity)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
			}

			public void OnClick(View v)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				transferRequestFragment?.OnBackClicked();

			}
		}

		private class ButtonClickListener : Object, View.IOnClickListener
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;

			public ButtonClickListener(TransferRequestActivity transferRequestActivity)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
			}

			public void OnClick(View v)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				transferRequestFragment?.OnButtonClicked();
			}
		}

		private class GetAddressTask : AsyncTask
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;
			private Location location;
			private string evaluatedAddress;

			public GetAddressTask(TransferRequestActivity transferRequestActivity, Location location)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
				this.location = location;
			}

			protected override Object DoInBackground(params Object[] @params)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				if (transferRequestFragment != null && location != null)
				{
					Func<Task> getAddress = async () =>
					{
						try
						{
							//GetPlaceMarksAsync method does not support Locale at the moment
							//IEnumerable<Placemark> addresses = await Geocoding.GetPlacemarksAsync(this.location.Latitude, this.location.Longitude);
							//Placemark mostProbableAddress = addresses?.FirstOrDefault();

							IList<Address> addressList;
							using (Geocoder geoCoder = new Geocoder(Platform.AppContext, Locale.English))
							{
								addressList = await geoCoder.GetFromLocationAsync(this.location.Latitude, this.location.Longitude, 1);
							}

							Address mostProbableAddress = addressList?.FirstOrDefault();
							if (mostProbableAddress  != null)
							{
								string firstPart = mostProbableAddress .Thoroughfare == mostProbableAddress .FeatureName ?
									mostProbableAddress .Thoroughfare
										: $"{mostProbableAddress .Thoroughfare} {mostProbableAddress .FeatureName}";

									this.evaluatedAddress = $"{firstPart} - {mostProbableAddress .Locality}";
							}
						}
						catch (Exception ex)
						{
							Crashes.TrackError(ex);
						}
					};

					getAddress().Wait();
				}

				return null;
			}

			protected override void OnPostExecute(Object result)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				transferRequestFragment?.HandleLocationAndAddress(this.evaluatedAddress, this.location);
			}
		}

		private class GetRouteTask : AsyncTask
		{
			private WeakReference<TransferRequestActivity> weekTransferRequestFragment;
			private Location pickupLocation;
			private Location destinationLocation;
			private List<LatLng> routepoints;

			public GetRouteTask(TransferRequestActivity transferRequestActivity, Location pickupLocation, Location destinationLocation)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
				this.pickupLocation = pickupLocation;
				this.destinationLocation = destinationLocation;
				this.routepoints = new List<LatLng>();
			}

			protected override Object DoInBackground(params Object[] @params)
			{
				TransferRequestActivity transferRequestActivity;
				this.weekTransferRequestFragment.TryGetTarget(out transferRequestActivity);
				if (transferRequestActivity != null)
				{
					try
					{

						Func<Task> getRoutePoints = async () =>
						{
							string lat1 = this.pickupLocation.Latitude.ToString(CultureInfo.InvariantCulture);
							string lon1 = this.pickupLocation.Longitude.ToString(CultureInfo.InvariantCulture);
							string lat2 = this.destinationLocation.Latitude.ToString(CultureInfo.InvariantCulture);
							string lon2 = this.destinationLocation.Longitude.ToString(CultureInfo.InvariantCulture);

							HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
							Task<HttpResponseMessage> getRoutesTask = httpClient.GetAsync(Urls.GetMapsRoutePointsUrl(lat1, lon1, lat2, lon2));

							HttpResponseMessage resultsResponse = await getRoutesTask;

							string responseString = await resultsResponse.Content.ReadAsStringAsync();

							GoogleDirectionsObject responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<GoogleDirectionsObject>(responseString);

							this.routepoints = PolylineDecoder.DecodePolylinePoints(responseObject.routes.First().overview_polyline.points);
						};

						getRoutePoints().Wait();
					}
					catch (Exception ex)
					{
						Crashes.TrackError(ex);
					}
				}

				return null;
			}

			protected override void OnPostExecute(Object result)
			{
				this.weekTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				transferRequestFragment?.HandleRoute(this.routepoints);
			}
		}

		private class FirebaseTransferRequestsPostTask : AsyncTask
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;
			private TransferRequest transferRequestModel;
			private string newTransferRequestKey;

			public FirebaseTransferRequestsPostTask(TransferRequestActivity transferRequestActivity, TransferRequest model)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
				this.transferRequestModel = model;
			}

			protected override Object DoInBackground(params Object[] @params)
			{
				try
				{
					DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer)).Push();

					HashMap haspmapModel = TransferRequestModelsFactory.ToHashMap(this.transferRequestModel);

					string reservationCode = null;
					string email = string.Empty;
					string roomNumber = string.Empty;
					Func<Task> GetReservationCode = async () =>
					{
						reservationCode = await SecureStorage.GetAsync("ReservationCode");
						email = await SecureStorage.GetAsync("Email");
						roomNumber = await SecureStorage.GetAsync("RoomNumber");
					};

					GetReservationCode().Wait();

					haspmapModel.Put("RoomNumber", int.Parse(roomNumber));
					haspmapModel.Put("ReservationCode", reservationCode);

					string userIdentifier = !string.IsNullOrEmpty(roomNumber)
						? $"Room Number:{roomNumber} {(string.IsNullOrEmpty(email) ? "" : $" ({email})")}"
						: $"Email: {email}";

					haspmapModel.Put("UserIdentifier", userIdentifier);

					databaseReference.SetValue(haspmapModel);
					this.newTransferRequestKey = databaseReference.Key;

					return null;
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
					return null;
				}
			}

			protected override void OnPostExecute(Object result)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				transferRequestFragment?.HandleFirebaseTransferResponse(this.newTransferRequestKey);
			}
		}

		private class FirebaseTransferRequestStatusChangeListener : Object, IValueEventListener
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;
			private string key;

			public FirebaseTransferRequestStatusChangeListener(TransferRequestActivity transferRequestActivity, string key)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				transferRequestFragment?.HandleTransferRequestStatusChange(snapshot.Value.ToString(), this.key);
			}
		}

		private class FirebaseTransferRequestInProgressEventListener : Object, IValueEventListener
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;

			public FirebaseTransferRequestInProgressEventListener(TransferRequestActivity transferRequestActivity)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				if (transferRequestFragment != null)
				{
					TransferRequest inprogressTransferRequest = null;
					if (snapshot?.Value != null)
					{
						List<TransferRequest> transferRequestModels = new List<TransferRequest>();
						foreach (DataSnapshot childSnapshot in snapshot.Children.ToEnumerable())
						{

							string destinatinLat = childSnapshot.Child("DestinationLat").Value.ToString();
							string destinatinLng = childSnapshot.Child("DestinationLng").Value.ToString();
							string id = childSnapshot.Child("Id").Value.ToString();
							string installationId = childSnapshot.Child("InstallationId").Value.ToString();
							string pickUpLat = childSnapshot.Child("PickUpLat").Value.ToString();
							string pickUpLng = childSnapshot.Child("PickUpLng").Value.ToString();
							long requestTime = long.Parse(childSnapshot.Child("RequestTime").Value.ToString());
							string status = childSnapshot.Child("Status").Value.ToString();
							string scheduleTime = childSnapshot.Child("ScheduleTime").Value.ToString();
							string reservationCode = childSnapshot.Child("ReservationCode").Value.ToString();
							string driverInstallationId = childSnapshot.Child("DriverInstallationId").Value.ToString();
							string pickupAddress = childSnapshot.Child("PickUpAddress").Value.ToString();
							string destinationAddress = childSnapshot.Child("DestinationAddress").Value.ToString();
							string total = childSnapshot.Child("Total").Value.ToString();
							string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();

							TransferRequest model = TransferRequestModelsFactory.FromFirebaseObject(id, installationId, pickUpLat, pickUpLng, destinatinLat, destinatinLng, requestTime, scheduleTime, reservationCode, status, pickupAddress, destinationAddress, total, driverInstallationId, userIdentifier);
							transferRequestModels.Add(model);
						}
						inprogressTransferRequest = transferRequestModels.FirstOrDefault();
					}

					transferRequestFragment.HandleCheckForInProgressTransferRequests(inprogressTransferRequest);
				}
			}
		}

		private class FirebaseTransferRequestUpdateStatusTask : AsyncTask
		{
			private Enums.TransferRequestStatus status;
			private string key;
			private string installationId;

			public FirebaseTransferRequestUpdateStatusTask(string key, string installId, Enums.TransferRequestStatus newstatus)
			{
				this.status = newstatus;
				this.installationId = installId;
				this.key = key;
			}
			protected override Object DoInBackground(params Object[] @params)
			{
				try
				{
					DatabaseReference itemRef = ServicesProvider.FirebaseClient.Instance.GetReference(Utils.GetCollectionName(Enums.HotelServices.Transfer)).Child(this.key);
					Dictionary<string, Object> updateData = new Dictionary<string, Object>
					{
						{"Status", (int) this.status},
						{"InstallationId_Status", $"{this.installationId}_{(int) this.status}"}
					};
					itemRef.UpdateChildren(updateData);
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}

				return null;
			}
		}

		private class TransferAlertDialogListener : Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<TransferRequestActivity> weakTransferRequestFragment;
			private Enums.TransferRequestStatus action;

			public TransferAlertDialogListener(TransferRequestActivity transferRequestActivity, Enums.TransferRequestStatus action)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestActivity>(transferRequestActivity);
				this.action = action;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestActivity transferRequestFragment);
				transferRequestFragment?.HandleTransferRequestDialogSelection(this.action);
			}
		}

		private class PostTransferRequestNotificationTask : AsyncTask
		{
			private string key;

			public PostTransferRequestNotificationTask(string key)
			{
				this.key = key;
			}

			protected override Object DoInBackground(params Object[] @params)
			{
				try
				{
					HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> addTokensToHeader = async () =>
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);
					};

					addTokensToHeader().Wait();

					Task<HttpResponseMessage> sendTransferRequestNotificationToPartner = httpClient.GetAsync(Urls.GetSendTransferRequestToPartnerUrl(this.key));

					Func<Task> SendNotification = async () =>
					{
						await sendTransferRequestNotificationToPartner;
					};

					SendNotification();
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
				return null;
			}
		}
	}
}