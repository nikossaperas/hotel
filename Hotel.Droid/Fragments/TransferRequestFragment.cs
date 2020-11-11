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
using Hotel.Droid.Activities;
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

namespace Hotel.Droid.Fragments
{
	public class TransferRequestFragment : Android.Support.V4.App.Fragment, ICurrentLocationListener, IOnMapReadyCallback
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
		private RadioButton ilianthosHousesCheckbox;
		private AppCompatImageView backToPickUpLocation;
		private LottieAnimationView mpaCenterAnimationView;


		private ViewPager viewPager;

		private Subject<Location> currentLocationSubject;
		private IObservable<Location> currentLocationObservable;
		private IDisposable currentLocationSubscription;

		private LatLng PickUpLatLong;
		private LatLng DestinationLatLong;
		private string PickUpAddress;
		private string DestinationAddress;
		private Marker PickUpMarker;
		private Marker DestinationMarker;
		private Android.Gms.Maps.Model.Polyline RoutePolyline;

		private bool PickUpLocationIsFromMap;

		private float defaultZoomLevel = 15f;
		private LatLng ilianthosHousesLatLong = new LatLng(37.459209, 25.400639);

		private Enums.TransferRequestMode currentMode = Enums.TransferRequestMode.PickUp;

		private Subject<TransferRequest> TransferRequestSubject;
		private IObservable<TransferRequest> TransferRequestObservable;
		private IDisposable TransferRequestSubscription;
		private string TransferRequestCost;
		private TransferRequest TransferRequest;

		private CustomAlertDialog TransferRequestDialog;
		private int TransferRequestNoDriverResponseEllapsedTime = default(int);

		private DatabaseReference FirebaseStatusDatabaseReference;
		private IValueEventListener FirebaseStatusChangeEventListener;

		private Query FirebaseCheckForInProgressTransferRequestsQuery;
		private IValueEventListener FirebaseInProgressTransferRequestsEventListener;

		public TransferRequestFragment()
		{
			// Required empty public constructor
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_transfer_request, container, false);
		}

		public override void OnViewCreated(View view, Bundle savedInstanceState)
		{
			base.OnViewCreated(view, savedInstanceState);
			
			mapCenterPointer = view.FindViewById<AppCompatImageView>(Resource.Id.transfer_request_map_center_pointer);
			mpaCenterAnimationView = view.FindViewById<LottieAnimationView>(Resource.Id.transfer_request_map_center_pointer_animation);

			currentLocationCheckbox = view.FindViewById<RadioButton>(Resource.Id.transfer_request_use_current_location_checkbox);
			locationFromMapCheckbox = view.FindViewById<RadioButton>(Resource.Id.transfer_request_location_from_map_checkbox);
			ilianthosHousesCheckbox = view.FindViewById<RadioButton>(Resource.Id.transfer_request_ilianthos_houses_checkbox);

			backToPickUpLocation = view.FindViewById<AppCompatImageView>(Resource.Id.transfer_request_back);
			backToPickUpLocation.SetOnClickListener(new BackClickListener(this));

			mapFragment = ChildFragmentManager.FindFragmentById(Resource.Id.transfer_request_map_container) as CustomMapFragment;
			mapFragment.mTouchView?.SetOnTouchListener(new MapTouchListener(this));

			HorizontalScrollView horizontalScrollview = view.FindViewById<HorizontalScrollView>(Resource.Id.transfer_request_horizontal_scrollView_pager_wrapper);
			horizontalScrollview.Enabled = false;

			viewPager = view.FindViewById<ViewPager>(Resource.Id.transfer_request_viewpager);
			viewPager.Adapter = new TransferRequestPagerAdapter(new ButtonClickListener(this));

			//Slowing down the pager scrolling
			try
			{
				Field mScroller = Java.Lang.Class.FromType(typeof(ViewPager)).GetDeclaredField("mScroller");
				mScroller.Accessible = true;
				FixedSpeedScroller scroller = new FixedSpeedScroller(this.Context, new DecelerateInterpolator());
				mScroller.Set(viewPager, scroller);
			}
			catch (Exception)
			{

			}
		}

		public void Init()
		{
			if (mMap == null)
			{
				mapFragment?.GetMapAsync(this);
			}

			if (networkLocationListener == null || gpsLocationListener == null || fusedLocationProviderListener == null)
			{
				this.TransferRequest = null;

				this.PickUpLatLong = null;
				this.PickUpAddress = string.Empty;
				this.PickUpMarker?.Remove();
				this.PickUpMarker = null;

				this.DestinationLatLong = null;
				this.DestinationAddress = string.Empty;
				this.DestinationMarker?.Remove();
				this.DestinationMarker = null;

				this.RoutePolyline?.Remove();
				this.RoutePolyline = null;

				currentLocationCheckbox.SetOnClickListener(null);
				currentLocationCheckbox.Checked = true;
				currentLocationCheckbox.SetOnClickListener(new CurrentLocationCheckBoxCheckChangesListener(this));

				locationFromMapCheckbox.SetOnClickListener(null);
				locationFromMapCheckbox.Checked = false;
				locationFromMapCheckbox.SetOnClickListener(new CurrentLocationCheckBoxCheckChangesListener(this));

				ilianthosHousesCheckbox.SetOnClickListener(null);
				ilianthosHousesCheckbox.Checked = false;
				ilianthosHousesCheckbox.SetOnClickListener(new CurrentLocationCheckBoxCheckChangesListener(this));

				SetPickUpLocationUI(true);

				if (ServicesProvider.FirebaseClient.Instance == null)
				{
					UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.general_error_message),Snackbar.LengthLong);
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
			adapter.EnableProrgessBar((int)this.currentMode);
		}

		private void DisableProgressBar()
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter.DisableProrgessBar((int)this.currentMode);
		}

		private void DisableButton()
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter.DisableButton((int)this.currentMode);
		}

		private void EnableButton()
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter.EnableButton((int)this.currentMode);
		}

		private void SetText(string text, string text2 = null, string text3 = null)
		{
			TransferRequestPagerAdapter adapter = viewPager.Adapter as TransferRequestPagerAdapter;
			adapter.SetText((int)this.currentMode, text, text2, text3);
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

			this.RoutePolyline?.Remove();
			this.RoutePolyline = null;
		}

		public void CustomPickUpLocationWhileSetting()
		{
			if (currentMode == Enums.TransferRequestMode.RequestTransfer)
			{
				return;
			}

			if (currentMode == Enums.TransferRequestMode.PickUp)
			{
				this.PickUpMarker?.Remove();
			}
			else if (currentMode == Enums.TransferRequestMode.Destination)
			{
				this.DestinationMarker?.Remove();
			}


			mapCenterPointer.SetImageResource(Resource.Drawable.ic_menu_small_circle_solid_red);
			//Start map center Animation 
			MapCenterAnimation(true);
		}

		private void MapCenterAnimation(bool show)
		{
			if (show)
			{
				if (mpaCenterAnimationView.Visibility == ViewStates.Gone)
				{
					mpaCenterAnimationView.Visibility = ViewStates.Visible;
					mpaCenterAnimationView.Progress = 0f;
					mpaCenterAnimationView.Speed = 2;
					mpaCenterAnimationView.RepeatCount = LottieDrawable.Infinite;
					mpaCenterAnimationView.PlayAnimation();
				}
			}
			else
			{
				mpaCenterAnimationView.Visibility = ViewStates.Gone;
				mpaCenterAnimationView.Progress = 0f;
				mpaCenterAnimationView.PauseAnimation();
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
			Location location = new Location("");
			location.Latitude = mMap.CameraPosition.Target.Latitude;
			location.Longitude = mMap.CameraPosition.Target.Longitude;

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

						//Set text to deafult
						this.PickUpAddress = string.Empty;
						SetText("Pick Up Location:\n Current Location");

						this.PickUpLocationIsFromMap = false;

						if (InitializeLocationManager() && CheckGPSPermission())
						{
							RequestLocationUpdates();
						}
						break;
					}

				case Resource.Id.transfer_request_ilianthos_houses_checkbox:
					{
						SetMapOnIlianthosHouses(false);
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

				this.PickUpLocationIsFromMap = true;

				//Set text to deafult
				SetText("Move Map");

				this.PickUpMarker?.Remove();
			}
			else if (currentMode == Enums.TransferRequestMode.Destination)
			{
				//Set text to deafult
				SetText("Move Map");

				this.DestinationMarker?.Remove();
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
			int resultCode = apiAvailability.IsGooglePlayServicesAvailable(this.Activity);
			if (resultCode == ConnectionResult.Success)
			{
				this.fusedLocationProviderClient = LocationServices.GetFusedLocationProviderClient(this.Activity);
				this.fusedLocationProviderListener = new FusedLocationListener(this);
				this.fusedLocationProviderClient.RequestLocationUpdates(new LocationRequest(), this.fusedLocationProviderListener, null);
			}
		}

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			mMap = googleMap;

			SetMapOnIlianthosHouses(true);
		}

		public void SetMapOnIlianthosHouses(bool initialization)
		{
			CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngZoom(ilianthosHousesLatLong, defaultZoomLevel);
			mMap.MoveCamera(cameraUpdate);

			if (!initialization)
			{
				this.getAddressTask?.Cancel(true);

				Location ilianthosHousesLocation = new Location("");
				ilianthosHousesLocation.Latitude = ilianthosHousesLatLong.Latitude;
				ilianthosHousesLocation.Longitude = ilianthosHousesLatLong.Longitude;
				this.getAddressTask = new GetAddressTask(this, ilianthosHousesLocation);
				this.getAddressTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		public bool InitializeLocationManager()
		{
			if (locationManager == null)
			{
				locationManager = this.Activity.GetSystemService(Context.LocationService) as LocationManager;
			}

			if (locationManager != null)
			{
				if (!locationManager.IsProviderEnabled(LocationManager.GpsProvider))
				{
					UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.no_gps_message),Snackbar.LengthLong);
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
			if (this.Activity.CheckSelfPermission(Manifest.Permission.AccessFineLocation) != Permission.Granted)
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
					UIHelper.ShowSnackBar(this.Activity, GetString(Resource.String.no_gps_permission_message),Snackbar.LengthLong);
				}
			}
		}

		public override void OnResume()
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
			if (FirebaseInProgressTransferRequestsEventListener != null)
			{
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);
			}
			FirebaseInProgressTransferRequestsEventListener = null;

			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}
			FirebaseStatusChangeEventListener = null;
		}

		public void DisposeTransferRequestSubscriptions()
		{
			this.firebaseTransferRequestTask?.Cancel(true);
			this.firebaseTransferRequestTask = null;

			this.TransferRequestSubject?.Dispose();
			this.TransferRequestSubject = null;

			this.TransferRequestObservable = null;

			this.TransferRequestSubscription?.Dispose();
			this.TransferRequestSubscription = null;
		}

		public void DisposeSubscriptions()
		{
			DisposeLocationSubscriptions();

			DisposeTransferRequestSubscriptions();

			DisposeFirebaseSubscriptions();

			this.TransferRequest = null;
			this.PickUpLocationIsFromMap = false;

			this.TransferRequestDialog?.Dismiss();
			this.TransferRequestDialog = null;

			this.TransferRequestNoDriverResponseEllapsedTime = default(int);

			this.mpaCenterAnimationView?.CancelAnimation();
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
					finalAddress = "Point A on Map";
				}
				if (currentMode == Enums.TransferRequestMode.Destination)
				{
					finalAddress = "Point B on Map";
				}
			}

			if (location.Latitude == ilianthosHousesLatLong.Latitude && location.Longitude == ilianthosHousesLatLong.Longitude)
			{
				finalAddress = "Ilianthos Houses";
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
			Marker currentlocationMarker = AddMarkerOnMap(currentMode, setLatLng);
			currentlocationMarker.ShowInfoWindow();

			//Change the middle icon color and hide it
			mapCenterPointer.SetImageResource(Resource.Drawable.ic_menu_small_circle_solid);
			mapCenterPointer.Visibility = ViewStates.Gone;

			if (currentMode == Enums.TransferRequestMode.PickUp)
			{
				this.PickUpLatLong = setLatLng;
				this.PickUpAddress = finalAddress;
				this.PickUpMarker?.Remove();
				this.PickUpMarker = currentlocationMarker;
			}
			else if (currentMode == Enums.TransferRequestMode.Destination)
			{
				this.DestinationLatLong = setLatLng;
				this.DestinationAddress = finalAddress;
				this.DestinationMarker?.Remove();
				this.DestinationMarker = currentlocationMarker;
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
			currentLocationCheckbox.Checked = !this.PickUpLocationIsFromMap;

			locationFromMapCheckbox.Visibility = ViewStates.Visible;
			locationFromMapCheckbox.Checked = this.PickUpLocationIsFromMap;

			ilianthosHousesCheckbox.Visibility = ViewStates.Gone;
			backToPickUpLocation.Visibility = ViewStates.Gone;

			SetText(string.IsNullOrEmpty(this.PickUpAddress) ? "Current Location" : this.PickUpAddress);

			if (initialization)
			{
				DisableButton();
			}
			else
			{
				//Move the map to the set pickup position
				mMap.MoveCamera(CameraUpdateFactory.NewLatLngZoom(new LatLng(this.PickUpLatLong.Latitude, this.PickUpLatLong.Longitude), mMap.CameraPosition.Zoom));
				this.PickUpMarker?.Remove();

				//Re add the marker	
				this.PickUpMarker = AddMarkerOnMap(Enums.TransferRequestMode.PickUp, this.PickUpLatLong);
				this.PickUpMarker.ShowInfoWindow();

				mapCenterPointer.SetImageResource(Resource.Drawable.ic_menu_small_circle_solid);

				this.RoutePolyline?.Remove();
				this.RoutePolyline = null;

				EnableButton();
			}
		}

		private void SetDestinationLocationUI()
		{
			DisableProgressBar();

			locationFromMapCheckbox.Visibility = ViewStates.Visible;
			currentLocationCheckbox.Visibility = ViewStates.Gone;
			ilianthosHousesCheckbox.Visibility = ViewStates.Visible;
			backToPickUpLocation.Visibility = ViewStates.Visible;

			Enums.TransferRequestMode previousMode = currentMode;

			currentMode = Enums.TransferRequestMode.Destination;
			viewPager.CurrentItem = (int)currentMode;

			if (previousMode == Enums.TransferRequestMode.PickUp)
			{
				locationFromMapCheckbox.Checked = true;
				GetLocationFromMap();
				this.PickUpMarker?.Remove();
			}
			else if (previousMode == Enums.TransferRequestMode.RequestTransfer)
			{
				EnableButton();
			}

			SetText(string.IsNullOrEmpty(this.DestinationAddress) ? "Move Map" : this.DestinationAddress);
		}

		private void SetRequestTransferUI()
		{
			DisableProgressBar();

			locationFromMapCheckbox.Visibility = ViewStates.Gone;
			currentLocationCheckbox.Visibility = ViewStates.Gone;
			ilianthosHousesCheckbox.Visibility = ViewStates.Gone;
			backToPickUpLocation.Visibility = ViewStates.Visible;

			currentMode = Enums.TransferRequestMode.RequestTransfer;
			viewPager.CurrentItem = (int)currentMode;

			//Evaluate the Cost!
			Location DestinationLocation = new Location("");
			DestinationLocation.Latitude = this.DestinationLatLong.Latitude;
			DestinationLocation.Longitude = this.DestinationLatLong.Longitude;

			Location PickUpLocation = new Location("");
			PickUpLocation.Latitude = this.PickUpLatLong.Latitude;
			PickUpLocation.Longitude = this.PickUpLatLong.Longitude;

			int distanceInMetres = (int)DestinationLocation.DistanceTo(PickUpLocation);
			double distanceInKm = (distanceInMetres * 0.001);
			this.TransferRequestCost = ((int)(distanceInKm * 3)).ToString();//Charge: 3 Euro per km

			EnableButton();
			SetText(this.PickUpAddress, this.DestinationAddress, String.Format("Cost \n {0} €", this.TransferRequestCost));
		}

		public override void OnStop()
		{
			CancelCurrentTransferRequest();
			DisposeSubscriptions();
			base.OnStop();
		}

		public void OnBackClicked()
		{
			//Close any open dialogs
			TransferRequestDialog?.Dismiss();
			TransferRequestDialog = null;

			//Dispose any Transfer Request Subscriptions
			DisposeTransferRequestSubscriptions();

			if (currentMode == Enums.TransferRequestMode.Destination)
			{
				//Clean any Destination info
				this.DestinationAddress = string.Empty;
				this.DestinationMarker?.Remove();
				this.DestinationLatLong = null;
				this.RoutePolyline?.Remove();
				this.RoutePolyline = null;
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
				if (!(await Account.ValidReservation()))
				{
					this.TransferRequestDialog?.Dismiss();
					this.TransferRequestDialog = new CustomAlertDialog(this.Context, "Please verify your reservation first!", cancelAnimation: true);
					this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", (IDialogInterfaceOnClickListener)null);
					this.TransferRequestDialog.SetCancelable(true);
					this.TransferRequestDialog.Show();
				}
				else if (await Account.HasReservationExpired())
				{
					this.TransferRequestDialog?.Dismiss();
					this.TransferRequestDialog = new CustomAlertDialog(this.Context, "Services are provided between check in and check out dates.", cancelAnimation: true);
					this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", (IDialogInterfaceOnClickListener)null);
					this.TransferRequestDialog.SetCancelable(true);
					this.TransferRequestDialog.Show();
				}
				else
				{
					if (ServicesProvider.FirebaseClient.User == null)
					{
						await Task.Factory.StartNew(async () =>
						{
							await ServicesProvider.FirebaseClient.Authorize();

							if ((!((this.Activity.Application as HotelApplication)?.GetCurrentActivity() is TransferRequestActivity))||
								(this.Activity.Application as HotelApplication).IsAppInBackground)
							{
								return;
							}

							Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
								{
									if (ServicesProvider.FirebaseClient.User == null)
									{

										this.TransferRequestDialog?.Dismiss();
										this.TransferRequestDialog = new CustomAlertDialog(this.Context, GetString(Resource.String.general_error), cancelAnimation: true);
										this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", (IDialogInterfaceOnClickListener)null);
										this.TransferRequestDialog.SetCancelable(true);
										this.TransferRequestDialog.Show();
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
			string appCenterInstallId = (this.Activity.Application as HotelApplication).InstallationId;

			string total = $"{decimal.Parse(this.TransferRequestCost):0.00}";

			this.TransferRequest = TransferRequestModelsFactory.NewTransferRequest(appCenterInstallId, this.PickUpLatLong, this.DestinationLatLong,total, this.PickUpAddress, this.DestinationAddress, null);

			this.firebaseTransferRequestTask = new FirebaseTransferRequestsPostTask(this, this.TransferRequest);
			this.firebaseTransferRequestTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void RequestRoute()
		{
			Location pickUpLocation = new Location("");
			pickUpLocation.Latitude = this.PickUpLatLong.Latitude;
			pickUpLocation.Longitude = this.PickUpLatLong.Longitude;

			Location destinationLocation = new Location("");
			destinationLocation.Latitude = this.DestinationLatLong.Latitude;
			destinationLocation.Longitude = this.DestinationLatLong.Longitude;

			this.getRouteTask = new GetRouteTask(this, pickUpLocation, destinationLocation);
			this.getRouteTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void CheckForInProgressTransferRequests()
		{
			if (FirebaseInProgressTransferRequestsEventListener != null)
			{
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);
			}

			if (FirebaseCheckForInProgressTransferRequestsQuery == null)
			{
				string installationId = (this.Activity.Application as HotelApplication).InstallationId;

				FirebaseCheckForInProgressTransferRequestsQuery = ServicesProvider.FirebaseClient.Instance
										.GetReference("TransferRequests")
										.OrderByChild("InstallationId_Status").EqualTo($"{installationId}_{((int)Enums.TransferRequestStatus.InProgress).ToString()}").LimitToFirst(1);
			}

			FirebaseInProgressTransferRequestsEventListener = new FirebaseTransferRequestInProgressEventListener(this);

			FirebaseCheckForInProgressTransferRequestsQuery.AddListenerForSingleValueEvent(FirebaseInProgressTransferRequestsEventListener);
		}

		private void HandleCheckForInProgressTransferRequests(TransferRequest inprogressTransferRequest)
		{
			//Remove the InProgressListener
			if (FirebaseInProgressTransferRequestsEventListener != null)
				FirebaseCheckForInProgressTransferRequestsQuery?.RemoveEventListener(FirebaseInProgressTransferRequestsEventListener);

			if (inprogressTransferRequest != null)
			{
				this.TransferRequestDialog?.Dismiss();
				this.TransferRequestDialog = new CustomAlertDialog(this.Context, "You have a pending transfer request", cancelAnimation: true);
				this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferAlertDialogListener(this, Enums.TransferRequestStatus.InProgress));
				this.TransferRequestDialog.SetCancelable(false);
				this.TransferRequestDialog.Show();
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

		private void HandleRoute(List<LatLng> routepoints)
		{
			if (routepoints.Any())
			{
				PolylineOptions options = new PolylineOptions();
				options.Visible(true);

				routepoints.ForEach(routepoint => { options.Add(routepoint); });

				this.RoutePolyline?.Remove();
				this.RoutePolyline = mMap?.AddPolyline(options);

				LatLngBounds.Builder builder = new LatLngBounds.Builder();
				routepoints.ForEach(routepoint => { builder.Include(routepoint); });
				LatLngBounds bounds = builder.Build();

				//Zoom out so that the route is visible
				int padding = 150; // offset from edges of the map in pixels
				CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngBounds(bounds, padding);
				mMap?.AnimateCamera(cameraUpdate);
			}

			//Remove and Readd the markers
			this.PickUpMarker?.Remove();
			this.DestinationMarker?.Remove();
			this.PickUpMarker = AddMarkerOnMap(Enums.TransferRequestMode.PickUp, this.PickUpLatLong);
			this.DestinationMarker = AddMarkerOnMap(Enums.TransferRequestMode.Destination, this.DestinationLatLong);
		}

		private Marker AddMarkerOnMap(Enums.TransferRequestMode mode, LatLng setLatLng)
		{
			MarkerOptions currentlocationMarkerOptions = new MarkerOptions();
			currentlocationMarkerOptions.SetPosition(setLatLng);
			currentlocationMarkerOptions.SetTitle(mode == Enums.TransferRequestMode.PickUp ? "Pick up Location!" : "Destination Location!");

			Bitmap smallMarker = Bitmap.CreateScaledBitmap(BitmapFactory.DecodeResource(this.Resources, mode == Enums.TransferRequestMode.PickUp ? Resource.Drawable.pick_up : Resource.Drawable.destination), 125, 125, false);
			BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);

			currentlocationMarkerOptions.SetIcon(smallMarkerIcon);
			currentlocationMarkerOptions.Draggable(false);

			Marker currentlocationMarker = mMap.AddMarker(currentlocationMarkerOptions);
			return currentlocationMarker;
		}

		private void HandleFirebaseTransferResponse(string key)
		{
			//Send Notification to Transfer Request Partner
			PostTransferRequestNotificationTask notificationTask = new PostTransferRequestNotificationTask(key);
			notificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);

			CreateTransferRequestSubscription(key);

			//Subscribe to Firebase to listen for updates on the Transfer Request
			//Any update comes push it to the local subject!
			if (FirebaseStatusChangeEventListener != null)
			{
				FirebaseStatusDatabaseReference?.RemoveEventListener(FirebaseStatusChangeEventListener);
			}

			FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.
					GetReference("TransferRequests")
					.Child(key).Child("Status");

			FirebaseStatusChangeEventListener = new FirebaseTransferRequestStatusChangeListener(this, key);

			FirebaseStatusDatabaseReference.AddValueEventListener(FirebaseStatusChangeEventListener);
		}

		private void HandleTransferRequestStatusChange(string status, string key)
		{
			TransferRequest transferRequestModel = TransferRequestModelsFactory.FromFirebaseObject(status, key);

			this.TransferRequest.Status = transferRequestModel.Status;

			if (transferRequestModel.Status == Enums.TransferRequestStatus.Received)
			{

			}
			else
			{
				DisableProgressBar();
				this.TransferRequestSubject.OnNext(transferRequestModel);
			}
		}

		private async void HandleTransferRequestDialogSelection(Enums.TransferRequestStatus action)
		{
			//Pressed Ok! when the driver accepted the request
			if (action == Enums.TransferRequestStatus.Accepted)
			{
				string currentFirebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

				Intent paymentActivityIntent = new Intent(Application.Context, typeof(StripePaymentActivity));

				paymentActivityIntent.PutExtra("RequestKey", this.TransferRequest.Key);
				paymentActivityIntent.PutExtra("RequestType", Enums.PaymentType.TransferRequests.ToString());
				paymentActivityIntent.PutExtra("FirebaseUserToken", currentFirebaseUserToken);
				paymentActivityIntent.PutExtra("ClosePaymentAfterResponse", (!string.IsNullOrEmpty(this.TransferRequest.ScheduleTime)).ToString());

				this.Activity.StartActivity(paymentActivityIntent);
			}
			else if (action == Enums.TransferRequestStatus.UserCanceled)
			{
				//Pressed Cancel - do not wait any more and cancel the request
				DisposeFirebaseSubscriptions();

				//Update the status of the transfer request to canceled
				if (!string.IsNullOrEmpty(this.TransferRequest.Key))
				{
					FirebaseTransferRequestUpdateStatusTask cancelRequestTransferTask = new FirebaseTransferRequestUpdateStatusTask(this.TransferRequest.Key, (this.Activity.Application as HotelApplication).InstallationId, Enums.TransferRequestStatus.UserCanceled);
					cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
				}

				this.TransferRequestNoDriverResponseEllapsedTime = default(int);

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
				Intent transferInProgressClientActivity = new Intent(this.Context, typeof(TransferInProgressClientActivity));
				StartActivity(transferInProgressClientActivity);
			}

			this.TransferRequestDialog?.Dismiss();
			this.TransferRequestDialog = null;
		}

		private void CreateTransferRequestSubscription(string key)
		{
			DisposeTransferRequestSubscriptions();

			this.TransferRequestSubject = new Subject<TransferRequest>();
			this.TransferRequest.Key = key;

			Func<Exception, IObservable<TransferRequest>> myExceptionHandler = (ex) =>
			{
				if (ex is TimeoutException)
				{
					this.TransferRequestNoDriverResponseEllapsedTime += 15;
					int minutes = (TimeSpan.FromSeconds(this.TransferRequestNoDriverResponseEllapsedTime)).Minutes;

					bool keepwaiting = minutes < 3;

					Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
					{
						string minutesString = string.Empty;

						if (minutes >= 1)
						{
							minutesString = minutes.ToString();
							if (this.TransferRequestNoDriverResponseEllapsedTime % 60 == 30)
							{
								minutesString += ".5";
							}
							else if ((this.TransferRequestNoDriverResponseEllapsedTime - 15) > 0 && (this.TransferRequestNoDriverResponseEllapsedTime - 15) % 60 == 30)
							{
								minutesString += ".5";
							}
						}

						if (keepwaiting)
						{
							string replacementmessage = !string.IsNullOrEmpty(minutesString) ? $"{minutesString} minute(s)" : $"{this.TransferRequestNoDriverResponseEllapsedTime} seconds";

							string message = "{0} passed and no driver responding. You can wait a little longer or cancel you request.";

							if (this.TransferRequestDialog == null)
							{
								this.TransferRequestDialog = new CustomAlertDialog(this.Context, String.Format(message, "15 seconds"), cancelAnimation: false);
								this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "Cancel", new TransferAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
								this.TransferRequestDialog.SetCancelable(false);
								this.TransferRequestDialog.Show();
							}
							else
							{
								if (this.TransferRequestDialog.IsShowing)
								{
									this.TransferRequestDialog.SetMessageAndAnimation(String.Format(message, replacementmessage), cancelAnimation: false);
								}
								else
								{
									this.TransferRequestDialog.SetMessageAndAnimation(String.Format(message, "15 seconds"), cancelAnimation: false);
									this.TransferRequestDialog.Show();
								}
							}
						}
						//After 3 minutes do not let the user wait any more - promt cancel dialog
						else
						{
							if (this.TransferRequestDialog == null)
							{
								this.TransferRequestDialog = new CustomAlertDialog(this.Context, string.Empty, cancelAnimation: true);
							}

							this.TransferRequestDialog.SetMessageAndResetAnimation("Seems that no driver is available at this time.Please try again later.");

							Button positiveButton = this.TransferRequestDialog.GetButton((int)DialogButtonType.Positive);
							this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferAlertDialogListener(this, Enums.TransferRequestStatus.UserCanceled));
							if (positiveButton != null)
							{
								positiveButton.Text = "OK";
							}

							this.TransferRequestDialog.SetCancelable(false);
							this.TransferRequestDialog.Show();
						}
					});

					if (keepwaiting)
					{
						return this.TransferRequestObservable;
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

			this.TransferRequestObservable = this.TransferRequestSubject.AsObservable()
				.Timeout(TimeSpan.FromSeconds(15))
				.Catch(myExceptionHandler);

			this.TransferRequestSubscription = this.TransferRequestObservable.
				ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (response) =>
			{
				//Hide any timeout pop ups 
				if (this.TransferRequestDialog == null)
				{
					this.TransferRequestDialog = new CustomAlertDialog(this.Context, string.Empty, cancelAnimation: true);
				}

				if (response.Status == Enums.TransferRequestStatus.Accepted)
				{
					DisposeFirebaseSubscriptions();
					DisposeTransferRequestSubscriptions();

					this.TransferRequestDialog.SetMessageAndAnimation("Driver Accepted your request! \n Press OK!", cancelAnimation: true);
					Button positiveButton = this.TransferRequestDialog.GetButton((int)DialogButtonType.Positive);
					this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "OK!", new TransferAlertDialogListener(this, Enums.TransferRequestStatus.Accepted));
					if (positiveButton != null)
					{
						positiveButton.Text = "OK!";
					}
					this.TransferRequestDialog.Show();
				}
				else if (response.Status == Enums.TransferRequestStatus.Received)
				{

				}
				else if (response.Status == Enums.TransferRequestStatus.Declined)
				{
					DisposeFirebaseSubscriptions();
					DisposeTransferRequestSubscriptions();

					this.TransferRequestDialog.SetMessageAndAnimation("Driver Declined your request", cancelAnimation: true);
					this.TransferRequestDialog.SetButton((int)DialogButtonType.Positive, "OK", new TransferAlertDialogListener(this, Enums.TransferRequestStatus.Declined));
					Button positiveButton = this.TransferRequestDialog.GetButton((int)DialogButtonType.Positive);
					if (positiveButton != null)
					{
						positiveButton.Text = "OK";
					}
					this.TransferRequestDialog.Show();
					EnableButton();
				}
			});
		}

		private void CancelCurrentTransferRequest()
		{
			if (this.TransferRequest?.Status != Enums.TransferRequestStatus.Received)
				return;

			//Update the status of the service request to canceled
			if (!string.IsNullOrEmpty(this.TransferRequest?.Key))
			{
				FirebaseTransferRequestUpdateStatusTask cancelRequestTransferTask = new FirebaseTransferRequestUpdateStatusTask(this.TransferRequest.Key, (this.Activity.Application as HotelApplication)?.InstallationId, Enums.TransferRequestStatus.UserCanceled);
				cancelRequestTransferTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private class MapTouchListener : Java.Lang.Object, View.IOnTouchListener
		{
			private WeakReference<TransferRequestFragment> weekTransferRequestFragment;

			public MapTouchListener(TransferRequestFragment transferRequestFragment)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
			}

			public bool OnTouch(View v, MotionEvent e)
			{
				TransferRequestFragment transferRequestFragment;
				this.weekTransferRequestFragment.TryGetTarget(out transferRequestFragment);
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

		private class CurrentLocationCheckBoxCheckChangesListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<TransferRequestFragment> weekTransferRequestFragment;

			public CurrentLocationCheckBoxCheckChangesListener(TransferRequestFragment transferRequestFragment)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
			}

			public void OnClick(View v)
			{
				TransferRequestFragment transferRequestFragment;
				this.weekTransferRequestFragment.TryGetTarget(out transferRequestFragment);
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

		private class BackClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<TransferRequestFragment> weekTransferRequestFragment;

			public BackClickListener(TransferRequestFragment transferRequestFragment)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
			}

			public void OnClick(View v)
			{
				this.weekTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
				transferRequestFragment?.OnBackClicked();

			}
		}

		private class ButtonClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<TransferRequestFragment> weekTransferRequestFragment;

			public ButtonClickListener(TransferRequestFragment transferRequestFragment)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
			}

			public void OnClick(View v)
			{
				this.weekTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
				transferRequestFragment?.OnButtonClicked();
			}
		}

		private class GetAddressTask : AsyncTask
		{
			private WeakReference<TransferRequestFragment> weekTransferRequestFragment;
			private Location location;
			private string evaluatedAddress = null;

			public GetAddressTask(TransferRequestFragment transferRequestFragment, Location location)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
				this.location = location;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				this.weekTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
				if (transferRequestFragment != null && location != null)
				{
					Func<Task> getAddress = async () =>
					{
						try
						{
							IEnumerable<Placemark> addresses = await Xamarin.Essentials.Geocoding.GetPlacemarksAsync(this.location.Latitude, this.location.Longitude);
							Placemark mostProbableAddress = addresses?.FirstOrDefault();
							if (mostProbableAddress != null)
							{
								string firstPart = mostProbableAddress.Thoroughfare == mostProbableAddress.FeatureName ?
									mostProbableAddress.Thoroughfare
									: $"{mostProbableAddress.Thoroughfare} {mostProbableAddress.FeatureName}";

								this.evaluatedAddress = $"{firstPart} - {mostProbableAddress.Locality}";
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

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weekTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
				transferRequestFragment?.HandleLocationAndAddress(this.evaluatedAddress, this.location);
			}
		}

		private class GetRouteTask : AsyncTask
		{
			private WeakReference<TransferRequestFragment> weekTransferRequestFragment;
			private Location pickupLocation;
			private Location destinationLocation;
			private List<LatLng> routepoints;

			public GetRouteTask(TransferRequestFragment transferRequestFragment, Location pickupLocation, Location destinationLocation)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
				this.pickupLocation = pickupLocation;
				this.destinationLocation = destinationLocation;
				this.routepoints = new List<LatLng>();
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				TransferRequestFragment transferRequestFragment;
				this.weekTransferRequestFragment.TryGetTarget(out transferRequestFragment);
				if (transferRequestFragment != null)
				{
					try
					{

						Func<Task> getRoutePoints = async () =>
						{
							string lat1 = this.pickupLocation.Latitude.ToString();
							string lon1 = this.pickupLocation.Longitude.ToString();
							string lat2 = this.destinationLocation.Latitude.ToString();
							string lon2 = this.destinationLocation.Longitude.ToString();

							String url = "https://maps.googleapis.com/maps/api/directions/json?origin=" + lat1 + "," + lon1 + "&destination=" + lat2 + "," + lon2 + "&sensor=false&units=metric" + "&key=AIzaSyDkzGg1PQ62RoYv6WAMvGi1PmNdXqO-99Q";

							HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
							Task<HttpResponseMessage> getRoutesTask = httpClient.GetAsync(url);

							HttpResponseMessage resultsresponse = await getRoutesTask;

							string responseString = await resultsresponse.Content.ReadAsStringAsync();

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

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				TransferRequestFragment transferRequestFragment;
				this.weekTransferRequestFragment.TryGetTarget(out transferRequestFragment);
				if (transferRequestFragment != null)
				{
					transferRequestFragment.HandleRoute(this.routepoints);
				}
			}
		}

		private class FirebaseTransferRequestsPostTask : AsyncTask
		{
			private WeakReference<TransferRequestFragment> weekTransferRequestFragment;
			private TransferRequest transferRequestModel;
			private string newTransferRequestKey;

			public FirebaseTransferRequestsPostTask(TransferRequestFragment transferRequestFragment, TransferRequest model)
			{
				this.weekTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
				this.transferRequestModel = model;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					DatabaseReference databaseReference = ServicesProvider.FirebaseClient.Instance.GetReference("TransferRequests").Push();

					HashMap haspmapModel = TransferRequestModelsFactory.ToHashMap(this.transferRequestModel);

					string reservationCode = null;
					string email = string.Empty;
					string roomNumber = string.Empty;
					Func<Task> GetReservationCode = async () =>
					{
						reservationCode = await Xamarin.Essentials.SecureStorage.GetAsync("ReservationCode");
						email = await Xamarin.Essentials.SecureStorage.GetAsync("Email");
						roomNumber = await Xamarin.Essentials.SecureStorage.GetAsync("RoomNumber");
					};

					GetReservationCode().Wait();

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

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weekTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
				transferRequestFragment?.HandleFirebaseTransferResponse(this.newTransferRequestKey);
			}
		}

		private class FirebaseTransferRequestStatusChangeListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<TransferRequestFragment> weakTransferRequestFragment;
			private string key;

			public FirebaseTransferRequestStatusChangeListener(TransferRequestFragment transferRequestFragment, string key)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
				this.key = key;
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
				transferRequestFragment?.HandleTransferRequestStatusChange(snapshot.Value.ToString(), this.key);
			}
		}

		private class FirebaseTransferRequestInProgressEventListener : Java.Lang.Object, IValueEventListener
		{
			private WeakReference<TransferRequestFragment> weakTransferRequestFragment;

			public FirebaseTransferRequestInProgressEventListener(TransferRequestFragment transferRequestFragment)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
			}

			public void OnCancelled(DatabaseError error)
			{

			}

			public void OnDataChange(DataSnapshot snapshot)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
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
			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					DatabaseReference itemRef = ServicesProvider.FirebaseClient.Instance.GetReference("TransferRequests").Child(this.key);
					Dictionary<string, Object> updateData = new Dictionary<string, Java.Lang.Object>();
					updateData.Add("Status", (int)this.status);
					updateData.Add("InstallationId_Status", string.Format("{0}_{1}", this.installationId, (int)this.status));
					itemRef.UpdateChildren(updateData);
				}
				catch (Exception)
				{

				}

				return null;
			}
		}

		private class TransferAlertDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<TransferRequestFragment> weakTransferRequestFragment;
			private Enums.TransferRequestStatus action;

			public TransferAlertDialogListener(TransferRequestFragment transferRequestFragment, Enums.TransferRequestStatus action)
			{
				this.weakTransferRequestFragment = new WeakReference<TransferRequestFragment>(transferRequestFragment);
				this.action = action;
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakTransferRequestFragment.TryGetTarget(out TransferRequestFragment transferRequestFragment);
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

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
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

					Task<HttpResponseMessage> sendTransferRequestNotificationToPartner = httpClient.GetAsync($"https://www.ilianthoshouses.com/SendTransferRequestNotificationToPartner/{this.key}");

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