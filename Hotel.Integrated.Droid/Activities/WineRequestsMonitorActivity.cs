using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Google.Android.Material.Tabs;
using Hotel.Droid.Fragments;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(AdministrationActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class WineRequestsMonitorActivity: AbstractActivity
	{
		private TabLayout tabLayout;
		private ViewFlipper viewFlipper;
		private WineRequestMonitorRequestsFragment WineRequestMonitorRequestsFragment;
		private WineRequestMonitorMenuFragment WineRequestMonitorMenuFragment;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_wine_requests_monitor);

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

			titleBarTextView.Text = GetString(Resource.String.WineRequestsMonitor);
			this.SupportActionBar.CustomView = titleBarView;
		}

		private void Init()
		{
			this.ParentView = this.FindViewById<View>(Resource.Id.activity_wine_requests_monitor_constraint_layout);
			this.tabLayout = this.FindViewById<TabLayout>(Resource.Id.wine_requests_monitor_tabLayout);
			this.viewFlipper = this.FindViewById<ViewFlipper>(Resource.Id.wine_requests_monitor_flipper);

			if (this.ParentView == null || this.tabLayout == null || this.viewFlipper == null)
				return;

			int displayedChild = this.Intent?.GetIntExtra("WineRequestMonitorDisplayedPage", (int)WineRequestsMonitorPages.WineRequestsPage) ?? (int)WineRequestsMonitorPages.WineRequestsPage;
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
			this.WineRequestMonitorRequestsFragment?.DisposeSubscriptions();
			this.WineRequestMonitorMenuFragment?.DisposeSubscriptions();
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
			existingExtras.PutInt("WineRequestMonitorDisplayedPage", this.viewFlipper.DisplayedChild);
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

		protected override void OnDestroy()
		{	 
			ServicesProvider.Cache.Clear("BarRequestMonitor_BarProductsMenu");
			base.OnDestroy();
		}

		public void HandleMenuTabSelected(int position)
		{
			this.viewFlipper.DisplayedChild = position;
			if (this.viewFlipper.DisplayedChild == (int)WineRequestsMonitorPages.WineRequestsMenuPage)
			{
				this.WineRequestMonitorRequestsFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_wine_requests_monitor_requests) as WineRequestMonitorRequestsFragment;
				this.WineRequestMonitorRequestsFragment?.DisposeSubscriptions();

				this.WineRequestMonitorMenuFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_wine_requests_monitor_menu) as WineRequestMonitorMenuFragment;
				this.WineRequestMonitorMenuFragment?.Init();
			}
			else if (this.viewFlipper.DisplayedChild == (int)WineRequestsMonitorPages.WineRequestsPage)
			{
				this.WineRequestMonitorMenuFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_wine_requests_monitor_menu) as WineRequestMonitorMenuFragment;
				this.WineRequestMonitorMenuFragment?.DisposeSubscriptions();

				this.WineRequestMonitorRequestsFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_wine_requests_monitor_requests) as WineRequestMonitorRequestsFragment;
				this.WineRequestMonitorRequestsFragment?.Init();
			}
		}		
	}
}