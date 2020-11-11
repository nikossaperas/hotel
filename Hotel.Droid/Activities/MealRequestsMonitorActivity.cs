using System;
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
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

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

			this.tabLayout.ClearOnTabSelectedListeners();
			this.tabLayout.AddOnTabSelectedListener(new OnMealRequestMonitorTabSelectedListener(this));

			int displayedChild = this.Intent?.GetIntExtra("MealRequestMonitorDisplayedPage", (int)MealRequestsMonitorPages.MealRequestsPage) ?? (int)MealRequestsMonitorPages.MealRequestsPage;
			this.viewFlipper.DisplayedChild = displayedChild;
		}

		private void DisposeSubscriptions()
		{
			this.mealRequestMonitorRequestsFragment?.DisposeSubscriptions();
			this.mealRequestMonitorMenuFragment?.DisposeSubscriptions();
			this.tabLayout.ClearOnTabSelectedListeners();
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

		private class OnMealRequestMonitorTabSelectedListener : Java.Lang.Object, TabLayout.IOnTabSelectedListener
		{
			private WeakReference<MealRequestsMonitorActivity> weakActivity;

			public OnMealRequestMonitorTabSelectedListener(MealRequestsMonitorActivity activity)
			{
				this.weakActivity = new WeakReference<MealRequestsMonitorActivity>(activity);
			}

			public void OnTabReselected(TabLayout.Tab tab)
			{

			}

			public void OnTabSelected(TabLayout.Tab tab)
			{
				this.weakActivity.TryGetTarget(out MealRequestsMonitorActivity activity);
				activity?.HandleMenuTabSelected(tab.Position);
			}

			public void OnTabUnselected(TabLayout.Tab tab)
			{

			}
		}
	}
}