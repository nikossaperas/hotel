using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.App;
using Android.Content;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.OS;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Google.Android.Material.FloatingActionButton;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Common;
using Hotel.Droid.Activities;


namespace Hotel.Droid.Fragments
{
	public class IlianthosHousesFragment : Android.Support.V4.App.Fragment, IOnMapReadyCallback
	{
		private ParallaxScrollView scrollView;
		private GoogleMap googleMap;
		private AppCompatImageView image;
		private TextView welcomeTextView;
		private TextView directionsTextView;
		private AppCompatImageView fullMapImageView;
		private AppCompatImageView gotoMapImageView;
		private FloatingActionButton gotoContactFab;
		private IDisposable fullMapImageViewClickObservable;
		private IDisposable goToMapsImageViewClickObservable;
		private IDisposable goToContactClickObservable;

		public IlianthosHousesFragment()
		{
			// Required empty public constructor
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_ilianthoshouses, container, false);
		}

		public void Init()
		{
			if (googleMap == null)
			{
				GoogleMapOptions options = new GoogleMapOptions()
					.InvokeMapType(GoogleMap.MapTypeSatellite)
					.InvokeZoomControlsEnabled(true);

				SupportMapFragment mapFrag = SupportMapFragment.NewInstance(options);
				this.Activity.SupportFragmentManager.BeginTransaction().Add(Resource.Id.main_single_item_map_container, mapFrag, "map_fragment").Commit();
				mapFrag.GetMapAsync(this);
			}

			this.image = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_mainimageView);
			this.scrollView = this.View.FindViewById<ParallaxScrollView>(Resource.Id.main_single_item_scrollView);
			this.welcomeTextView = this.View.FindViewById<TextView>(Resource.Id.main_single_item_welcome_textview);
			this.directionsTextView = this.View.FindViewById<TextView>(Resource.Id.main_single_item_directions);
			this.fullMapImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_full_map_imageView);
			this.gotoMapImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_goto_map_imageView);
			this.gotoContactFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.fragment_ilianthos_houses_go_to_contact_fab);

			if (this.image == null || this.scrollView == null ||
				this.welcomeTextView == null || this.directionsTextView == null ||
				this.fullMapImageView == null || this.gotoMapImageView == null ||
				this.gotoContactFab == null)
				return;

			this.image.SetImageResource(Resource.Drawable.Welcome);
			this.scrollView.SetScrollViewListener(new MainParallaxParallaxScrollViewListener());
			welcomeTextView.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.WelcomeText));
			directionsTextView.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.Directions));

			this.fullMapImageViewClickObservable?.Dispose();
			this.fullMapImageViewClickObservable = Observable.FromEventPattern(
					handler => fullMapImageView.Click += handler,
					handler => fullMapImageView.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent fullMapActivityIntent = new Intent(Application.Context, typeof(FullMapActivity));
					this.Activity.StartActivity(fullMapActivityIntent);
				});

			this.goToMapsImageViewClickObservable?.Dispose();
			this.goToMapsImageViewClickObservable = Observable.FromEventPattern(
					handler => gotoMapImageView.Click += handler,
					handler => gotoMapImageView.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () =>
				{
					await Map.OpenAsync(latitude: Constants.HotelLatitude, longitude: Constants.HotelLongitude, options: new MapLaunchOptions { Name = Constants.HotelName, NavigationMode = NavigationMode.Driving });
				}))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();

			this.goToContactClickObservable?.Dispose();
			this.goToContactClickObservable = Observable.FromEventPattern(
					handler => gotoContactFab.Click += handler,
					handler => gotoContactFab.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					Intent contactActivityIntent = new Intent(Application.Context, typeof(ContactActivity));
					this.Activity.StartActivity(contactActivityIntent);
				});

			gotoContactFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
				new int[]
				{
						   UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor(),
						   UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor()
				});
		}

		public void OnMapReady(GoogleMap map)
		{
			this.googleMap = map;

			LatLng location = new LatLng(Constants.HotelLatitude, Constants.HotelLongitude);

			MarkerOptions markerOpt1 = new MarkerOptions();
			markerOpt1.SetPosition(location);
			markerOpt1.SetTitle(Constants.HotelName);
			this.googleMap.AddMarker(markerOpt1);

			CameraPosition.Builder builder = CameraPosition.InvokeBuilder();
			builder.Target(location);
			builder.Zoom(11);
			builder.Tilt(65);

			CameraPosition cameraPosition = builder.Build();
			CameraUpdate cameraUpdate = CameraUpdateFactory.NewCameraPosition(cameraPosition);
			this.googleMap.MoveCamera(cameraUpdate);
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		private void DisposeSubscriptions()
		{
			this.fullMapImageViewClickObservable?.Dispose();
			this.goToMapsImageViewClickObservable?.Dispose();
			this.goToContactClickObservable?.Dispose();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private class MainParallaxParallaxScrollViewListener : IParallaxScrollViewListener
		{
			public void OnScrollChanged(ParallaxScrollView scrollView, int x, int y, int oldx, int oldy)
			{
				View view = scrollView.FindViewById<ConstraintLayout>(Resource.Id.main_single_item_image_constraint);

				if (view != null)
				{
					view.TranslationY = (scrollView.ScrollY / 2);
				}
			}
		}
	}
}