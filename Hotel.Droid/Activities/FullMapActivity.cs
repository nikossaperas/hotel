using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.OS;
using Android.App;
using Android.Content.PM;
using Android.Views;
using Android.Widget;
using Hotel.Droid.Helpers;
using Framework.Common;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class FullMapActivity : AbstractActivity, IOnMapReadyCallback
	{
		private GoogleMap mMap;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			//Set the locale
			//base.SetLocale();

			SetContentView(Resource.Layout.activity_full_map);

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

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, Constants.HotelName);
			this.SupportActionBar.CustomView = titleBarView;

		}

		private void Init()
		{
			if (mMap == null)
			{
				GoogleMapOptions options = new GoogleMapOptions()
					.InvokeMapType(GoogleMap.MapTypeSatellite)
					.InvokeZoomControlsEnabled(true);

				//TODO:Verify this is displayed!!
				SupportMapFragment mapFrag = SupportMapFragment.NewInstance(options);
				this.SupportFragmentManager.BeginTransaction().Add(Resource.Id.full_map_activity_map_container, mapFrag, "full_map_activity_map_fragment").Commit();
				mapFrag.GetMapAsync(this);
			}
		}

		public void OnMapReady(GoogleMap googleMap)
		{
			mMap = googleMap;

			LatLng location = new LatLng(Constants.HotelLatitude, Constants.HotelLongitude);

			MarkerOptions markerOpt1 = new MarkerOptions();
			markerOpt1.SetPosition(location);
			markerOpt1.SetTitle(Constants.HotelName);
			mMap.AddMarker(markerOpt1);

			CameraPosition.Builder builder = CameraPosition.InvokeBuilder();
			builder.Target(location);
			builder.Zoom(11);
			builder.Tilt(65);

			CameraPosition cameraPosition = builder.Build();
			CameraUpdate cameraUpdate = CameraUpdateFactory.NewCameraPosition(cameraPosition);
			mMap.MoveCamera(cameraUpdate);
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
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
	}
}