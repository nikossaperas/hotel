using System;
using Android.App;
using Android.Content;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.ConstraintLayout.Widget;
using Google.Android.Material.FloatingActionButton;
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Common;
using Hotel.Integrated.Droid.Activities;
using Framework.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Fragments
{
    public class HomeFragment : AbstractFragment, IOnMapReadyCallback
    {
        private ParallaxScrollView scrollView;
        private AppCompatImageView image;
        private TextView welcomeTextView;
        private TextView directionsTextView;
        private AppCompatImageView fullMapImageView;
        private AppCompatImageView gotoMapImageView;
        private FloatingActionButton gotoContactFab;
        private ClickRegulator HomeClickRegulator;
        private Button goToRoomTypeOneButton;
        private Button goToRoomTypeTwoButton;
        private Button goToRoomTypeThreeButton;
        private SupportMapFragment mapFrag;

        public HomeFragment()
        {
            // Required empty public constructor
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_home, container, false);
        }

        public void Init()
        {
            GoogleMapOptions options = new GoogleMapOptions()
                .InvokeMapType(GoogleMap.MapTypeNormal)
                .InvokeZoomControlsEnabled(true);

            this.mapFrag = SupportMapFragment.NewInstance(options);
            this.Activity.SupportFragmentManager.BeginTransaction().Add(Resource.Id.main_single_item_map_container, mapFrag, "map_fragment").Commit();
            this.mapFrag.GetMapAsync(this);

            this.image = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_mainimageView);
            this.scrollView = this.View.FindViewById<ParallaxScrollView>(Resource.Id.main_single_item_scrollView);
            this.welcomeTextView = this.View.FindViewById<TextView>(Resource.Id.main_single_item_welcome_textview);
            this.directionsTextView = this.View.FindViewById<TextView>(Resource.Id.main_single_item_directions);
            this.fullMapImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_full_map_imageView);
            this.gotoMapImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.main_single_item_goto_map_imageView);
            this.gotoContactFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.fragment_home_go_to_contact_fab);
            this.goToRoomTypeOneButton = this.View.FindViewById<Button>(Resource.Id.fragment_home_room_types_one_button);
            this.goToRoomTypeTwoButton = this.View.FindViewById<Button>(Resource.Id.fragment_home_room_types_two_button);
            this.goToRoomTypeThreeButton = this.View.FindViewById<Button>(Resource.Id.fragment_home_room_types_three_button);

            if (this.image == null || this.scrollView == null ||
                this.welcomeTextView == null || this.directionsTextView == null ||
                this.fullMapImageView == null || this.gotoMapImageView == null ||
                this.gotoContactFab == null || this.goToRoomTypeOneButton == null ||
                this.goToRoomTypeTwoButton == null || this.goToRoomTypeThreeButton == null)
                return;

            this.image.SetImageResource(Resource.Drawable.Welcome);
            this.scrollView.SetScrollViewListener(new MainParallaxParallaxScrollViewListener());
            welcomeTextView.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.WelcomeText));
            directionsTextView.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.Directions));

            gotoContactFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
                new int[]
                {
                           UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor(),
                           UIHelper.GetDarkTransparentColor(),  UIHelper.GetDarkTransparentColor()
                });

            this.goToRoomTypeOneButton.Selected = false;
            this.goToRoomTypeTwoButton.Selected = false;
            this.goToRoomTypeThreeButton.Selected = false;

            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.HomeClickRegulator = new ClickRegulator();

            this.gotoMapImageView.Click += GotoMapImageView_Click;
            this.fullMapImageView.Click += FullMapImageView_Click;
            this.gotoContactFab.Click += GotoContactFab_Click;
            this.goToRoomTypeOneButton.Click += GoToRoomTypeOneButton_Click;
            this.goToRoomTypeTwoButton.Click += GoToRoomTypeTwoButton_Click;
            this.goToRoomTypeThreeButton.Click += GoToRoomTypeThreeButton_Click;
        }

        private void GoToRoomTypeOneButton_Click(object sender, EventArgs e)
        {
            if (this.HomeClickRegulator.GetAndSet(nameof(HomeFragment), true))
                return;

            this.goToRoomTypeOneButton.Selected = true;
            this.goToRoomTypeTwoButton.Selected = false;
            this.goToRoomTypeThreeButton.Selected = false;

            Intent fullMapActivityIntent = new Intent(Application.Context, typeof(FaethonActivity));
            this.Activity.StartActivity(fullMapActivityIntent);
        }

        private void GoToRoomTypeTwoButton_Click(object sender, EventArgs e)
        {
            if (this.HomeClickRegulator.GetAndSet(nameof(HomeFragment), true))
                return;

            this.goToRoomTypeOneButton.Selected = false;
            this.goToRoomTypeTwoButton.Selected = true;
            this.goToRoomTypeThreeButton.Selected = false;

            Intent fullMapActivityIntent = new Intent(Application.Context, typeof(AnthosActivity));
            this.Activity.StartActivity(fullMapActivityIntent);
        }

        private void GoToRoomTypeThreeButton_Click(object sender, EventArgs e)
        {
            if (this.HomeClickRegulator.GetAndSet(nameof(HomeFragment), true))
                return;

            this.goToRoomTypeOneButton.Selected = false;
            this.goToRoomTypeTwoButton.Selected = false;
            this.goToRoomTypeThreeButton.Selected = true;

            Intent fullMapActivityIntent = new Intent(Application.Context, typeof(HeliosActivity));
            this.Activity.StartActivity(fullMapActivityIntent);
        }

        private void GotoContactFab_Click(object sender, EventArgs e)
        {
            if (this.HomeClickRegulator.GetAndSet(nameof(HomeFragment), true))
                return;

            Intent contactActivityIntent = new Intent(Application.Context, typeof(ContactActivity));
            this.Activity.StartActivity(contactActivityIntent);
        }

        private void FullMapImageView_Click(object sender, EventArgs e)
        {
            if (this.HomeClickRegulator.GetAndSet(nameof(HomeFragment), true))
                return;

            Intent fullMapActivityIntent = new Intent(Application.Context, typeof(FullMapActivity));
            this.Activity.StartActivity(fullMapActivityIntent);
        }

        private async void GotoMapImageView_Click(object sender, EventArgs e)
        {
            if (this.HomeClickRegulator.GetAndSet(nameof(HomeFragment), true))
                return;

            await Map.OpenAsync(latitude: Constants.HotelLatitude, longitude: Constants.HotelLongitude, options: new MapLaunchOptions { Name = Constants.HotelName, NavigationMode = NavigationMode.Driving });
        }

        public void OnMapReady(GoogleMap map)
        {
            LatLng location = new LatLng(Constants.HotelLatitude, Constants.HotelLongitude);

            MarkerOptions markerOpt1 = new MarkerOptions();
            markerOpt1.SetPosition(location);
            markerOpt1.SetTitle(Constants.HotelName);
            map.AddMarker(markerOpt1);

            CameraPosition.Builder builder = CameraPosition.InvokeBuilder();
            builder.Target(location);
            builder.Zoom(11);
            builder.Tilt(65);

            CameraPosition cameraPosition = builder.Build();
            CameraUpdate cameraUpdate = CameraUpdateFactory.NewCameraPosition(cameraPosition);
            map.MoveCamera(cameraUpdate);
        }

        public override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private void DisposeSubscriptions()
        {
            this.HomeClickRegulator?.Dispose();
            this.HomeClickRegulator = null;

            this.gotoMapImageView.Click -= GotoMapImageView_Click;
            this.fullMapImageView.Click -= FullMapImageView_Click;
            this.gotoContactFab.Click -= GotoContactFab_Click;
            this.goToRoomTypeOneButton.Click -= GoToRoomTypeOneButton_Click;
            this.goToRoomTypeTwoButton.Click -= GoToRoomTypeTwoButton_Click;
            this.goToRoomTypeThreeButton.Click -= GoToRoomTypeThreeButton_Click;
        }

        public override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        public override void OnDestroy()
        {
            this.mapFrag?.Dispose();
            this.mapFrag = null;
            GC.Collect(GC.MaxGeneration);
            base.OnDestroy();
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