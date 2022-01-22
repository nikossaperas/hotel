using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Google.Android.Material.Tabs;
using Hotel.Droid.Fragments;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(AdministrationActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class PaymentsMonitorActivity : AbstractActivity
	{
		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_payments_monitor);
			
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

			titleBarTextView.Text = "Payments Monitor";
			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			//edit_text_payments_monitor_room_number
			//btn_payments_monitor_check_reservations
			//payments_monitor_check_reservations_progress
		}

		private void BindSubscriptions()
		{

		}

		public void DisposeSubscriptions()
		{
	
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{
			//(this.breakfastRequestCategoriesRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			//this.breakfastRequestCategoriesRecycler?.GetAdapter()?.Dispose();
			//this.breakfastRequestCategoriesRecycler.SetAdapter(null);

			base.OnDestroy();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}
	}
}