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
        private ParallaxScrollView ScrollView;
        private GoogleMap mMap;
        private AppCompatImageView Image { get; set; }

        private IDisposable FullMapImageViewClickObservable;
        private IDisposable GoToMapsImageViewClickObservable;
        private IDisposable GoToContactClickObservable;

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
            if (mMap == null)
            {
                GoogleMapOptions options = new GoogleMapOptions()
                    .InvokeMapType(GoogleMap.MapTypeSatellite)
                    .InvokeZoomControlsEnabled(true);

                MapFragment mapFrag = MapFragment.NewInstance(options);
                this.Activity.FragmentManager.BeginTransaction().Add(Resource.Id.main_single_item_map_container, mapFrag, "map_fragment")
                    .Commit();
                mapFrag.GetMapAsync(this);
            }

            this.Image = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_mainimageView);
            this.Image.SetImageResource(Resource.Drawable.Welcome);

            this.ScrollView = this.View.FindViewById<ParallaxScrollView>(Resource.Id.main_single_item_scrollView);
            this.ScrollView.SetScrollViewListener(new MainParallaxParallaxScrollViewListener());
            
            TextView welcomeTextView = this.View.FindViewById<TextView>(Resource.Id.main_single_item_welcome_textview);
            welcomeTextView.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.WelcomeText));

            TextView directionsTextView = this.View.FindViewById<TextView>(Resource.Id.main_single_item_directions);
            directionsTextView.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.Directions));

            AppCompatImageView fullMapImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_full_map_imageView);

            this.FullMapImageViewClickObservable?.Dispose();
            this.FullMapImageViewClickObservable = System.Reactive.Linq.Observable.FromEventPattern(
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

            AppCompatImageView gotoMapImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_goto_map_imageView);

            this.GoToMapsImageViewClickObservable?.Dispose();
			this.GoToMapsImageViewClickObservable = Observable.FromEventPattern(
					handler => gotoMapImageView.Click += handler,
					handler => gotoMapImageView.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () =>
				{
					await Map.OpenAsync(latitude: 37.459209, longitude: 25.400639, options: new MapLaunchOptions { Name = "Ilianthos Houses", NavigationMode = NavigationMode.Driving });
				}))
				.Concat()
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe();
            
            FloatingActionButton gotoContactFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.fragment_ilianthos_houses_go_to_contact_fab);

            this.GoToContactClickObservable?.Dispose();
            this.GoToContactClickObservable = Observable.FromEventPattern(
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

        public void OnMapReady(GoogleMap googleMap)
        {
            mMap = googleMap;

            LatLng location = new LatLng(37.459209, 25.400639);

            MarkerOptions markerOpt1 = new MarkerOptions();
            markerOpt1.SetPosition(location);
            markerOpt1.SetTitle("Ilianthos Houses");
            mMap.AddMarker(markerOpt1);

            CameraPosition.Builder builder = CameraPosition.InvokeBuilder();
            builder.Target(location);
            builder.Zoom(11);
            builder.Tilt(65);

            CameraPosition cameraPosition = builder.Build();
            CameraUpdate cameraUpdate = CameraUpdateFactory.NewCameraPosition(cameraPosition);
            mMap.MoveCamera(cameraUpdate);
        }

        public override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private void DisposeSubscriptions()
        {
            this.FullMapImageViewClickObservable?.Dispose();
            this.GoToMapsImageViewClickObservable?.Dispose();
            this.GoToContactClickObservable?.Dispose();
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