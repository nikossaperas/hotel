using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Google.Android.Material.Tabs;
using Hotel.Integrated.Droid.Fragments;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Services;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
	[Activity(ParentActivity = typeof(AdministrationActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BreakfastRequestsMonitorActivity: AbstractActivity
	{
		private TabLayout tabLayout;
		private ViewFlipper viewFlipper;
		private BreakfastRequestMonitorRequestsFragment breakfastRequestMonitorRequestsFragment;
		private BreakfastRequestMonitorMenuFragment breakfastRequestMonitorMenuFragment;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_breakfast_requests_monitor);

			//Keep Screen on
			Window?.AddFlags(WindowManagerFlags.KeepScreenOn);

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

			titleBarTextView.Text = GetString(Resource.String.BreakfastRequestsMonitor);
			this.SupportActionBar.CustomView = titleBarView;
		}

		private void Init()
		{
			this.ParentView = this.FindViewById<View>(Resource.Id.activity_breakfast_requests_monitor_constraint_layout);
			this.tabLayout = this.FindViewById<TabLayout>(Resource.Id.breakfast_requests_monitor_tabLayout);
			this.viewFlipper = this.FindViewById<ViewFlipper>(Resource.Id.breakfast_requests_monitor_flipper);

			if (this.ParentView == null || this.tabLayout == null || this.viewFlipper == null)
				return;

			int displayedChild = this.Intent?.GetIntExtra("BreakfastRequestMonitorDisplayedPage", (int)BreakfastRequestsMonitorPages.BreakfastRequestsPage) ?? (int)BreakfastRequestsMonitorPages.BreakfastRequestsPage;
			this.viewFlipper.DisplayedChild = displayedChild;

			BindSubscriptions();
		}

		private void TabSelectedListener(object sender, TabLayout.TabSelectedEventArgs args)
		{
			HandleMenuTabSelected(args.Tab.Position);
		}

		private void BindSubscriptions()
		{
			this.tabLayout.TabSelected -= TabSelectedListener;
			this.tabLayout.TabSelected += TabSelectedListener;
		}

		private void DisposeSubscriptions()
		{
			this.breakfastRequestMonitorRequestsFragment?.DisposeSubscriptions();
			this.breakfastRequestMonitorMenuFragment?.DisposeSubscriptions();
			this.tabLayout.TabSelected -= TabSelectedListener;
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			SaveCurrentSelectedPage();
			base.OnSaveInstanceState(outState);
		}

		private void SaveCurrentSelectedPage()
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutInt("BreakfastRequestMonitorDisplayedPage", this.viewFlipper.DisplayedChild);
			this.Intent?.PutExtras(existingExtras);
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

		public void HandleMenuTabSelected(int position)
		{
			this.viewFlipper.DisplayedChild = position;
			if (this.viewFlipper.DisplayedChild == (int)BreakfastRequestsMonitorPages.BreakfastRequestsMenuPage)
			{
				this.breakfastRequestMonitorRequestsFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_breakfast_requests_monitor_requests) as BreakfastRequestMonitorRequestsFragment;
				this.breakfastRequestMonitorRequestsFragment?.DisposeSubscriptions();

				this.breakfastRequestMonitorMenuFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_breakfast_requests_monitor_menu) as BreakfastRequestMonitorMenuFragment;
				this.breakfastRequestMonitorMenuFragment?.Init();
			}
			else if (this.viewFlipper.DisplayedChild == (int)BreakfastRequestsMonitorPages.BreakfastRequestsPage)
			{
				this.breakfastRequestMonitorMenuFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_breakfast_requests_monitor_menu) as BreakfastRequestMonitorMenuFragment;
				this.breakfastRequestMonitorMenuFragment?.DisposeSubscriptions();

				this.breakfastRequestMonitorRequestsFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_breakfast_requests_monitor_requests) as BreakfastRequestMonitorRequestsFragment;
				this.breakfastRequestMonitorRequestsFragment?.Init();
			}
		}
		
		protected override void OnDestroy()
		{
			ServicesProvider.Cache.Clear("BreakfastRequestMonitor_BreakfastMenu");
			base.OnDestroy();
		}
	}
}