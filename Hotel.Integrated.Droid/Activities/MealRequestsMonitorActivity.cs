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

	public class MealRequestsMonitorActivity : AbstractActivity
	{
		private TabLayout tabLayout;
		private ViewFlipper viewFlipper;
		private MealRequestMonitorRequestsFragment mealRequestMonitorRequestsFragment;
		private MealRequestMonitorMenuFragment mealRequestMonitorMenuFragment;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_meal_requests_monitor);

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

			titleBarTextView.Text = GetString(Resource.String.MealRequestsMonitor);
			this.SupportActionBar.CustomView = titleBarView;
		}

		private void Init()
		{
			this.ParentView = this.FindViewById<View>(Resource.Id.activity_meal_requests_monitor_constraint_layout);
			this.tabLayout = this.FindViewById<TabLayout>(Resource.Id.meal_requests_monitor_tabLayout);
			this.viewFlipper = this.FindViewById<ViewFlipper>(Resource.Id.meal_requests_monitor_flipper);

			if (this.ParentView == null || this.tabLayout == null || this.viewFlipper == null)
				return;

			this.tabLayout.TabSelected -= TabSelectedListener;
			this.tabLayout.TabSelected += TabSelectedListener;

			int displayedChild = this.Intent?.GetIntExtra("MealRequestMonitorDisplayedPage", (int)MealRequestsMonitorPages.MealRequestsPage) ?? (int)MealRequestsMonitorPages.MealRequestsPage;
			this.viewFlipper.DisplayedChild = displayedChild;
		}

		private void TabSelectedListener(object sender, TabLayout.TabSelectedEventArgs args)
		{
			HandleMenuTabSelected(args.Tab.Position);
		}

		private void DisposeSubscriptions()
		{
			this.mealRequestMonitorRequestsFragment?.DisposeSubscriptions();
			this.mealRequestMonitorMenuFragment?.DisposeSubscriptions();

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
			existingExtras.PutInt("MealRequestMonitorDisplayedPage", this.viewFlipper.DisplayedChild);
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
			if (this.viewFlipper.DisplayedChild == (int)MealRequestsMonitorPages.MealRequestsMenuPage)
			{
				this.mealRequestMonitorRequestsFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_meal_requests_monitor_requests) as MealRequestMonitorRequestsFragment;
				this.mealRequestMonitorRequestsFragment?.DisposeSubscriptions();

				this.mealRequestMonitorMenuFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_meal_requests_monitor_menu) as MealRequestMonitorMenuFragment;
				this.mealRequestMonitorMenuFragment?.Init();
			}
			else if (this.viewFlipper.DisplayedChild == (int)MealRequestsMonitorPages.MealRequestsPage)
			{
				this.mealRequestMonitorMenuFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_meal_requests_monitor_menu) as MealRequestMonitorMenuFragment;
				this.mealRequestMonitorMenuFragment?.DisposeSubscriptions();

				this.mealRequestMonitorRequestsFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_meal_requests_monitor_requests) as MealRequestMonitorRequestsFragment;
				this.mealRequestMonitorRequestsFragment?.Init();
			}
		}

		protected override void OnDestroy()
		{
			ServicesProvider.Cache.Clear("MealRequestMonitor_MealMenu");
			base.OnDestroy();
		}
	}
}