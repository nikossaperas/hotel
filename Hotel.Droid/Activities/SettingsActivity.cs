using System;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Xamarin.Essentials; 
using AndroidX.ConstraintLayout.Widget; 

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class SettingsActivity : AbstractActivity
	{
		 
		private ConstraintLayout moreSettingsConstraintLayout;
		private TextView versionTextView;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_settings);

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

			titleBarTextView.Text = GetString(Resource.String.settings);
			this.SupportActionBar.CustomView = titleBarView;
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

		private void Init()
		{
			this.versionTextView = FindViewById<TextView>(Resource.Id.versionnumber_textview);
			this.moreSettingsConstraintLayout = FindViewById<ConstraintLayout>(Resource.Id.settings_more_constraint);

			if (this.versionTextView == null || this.moreSettingsConstraintLayout == null)
				return;

			this.versionTextView.Text = $"Version {AppInfo.VersionString}";

			this.moreSettingsConstraintLayout.Click -= MoreSettingsConstraintLayout_Click;
			this.moreSettingsConstraintLayout.Click += MoreSettingsConstraintLayout_Click;
		}

		private void MoreSettingsConstraintLayout_Click(object sender, EventArgs e)
		{
			AppInfo.ShowSettingsUI();
		}

		private void DisposeSubscriptions()
		{
			this.moreSettingsConstraintLayout.Click -= MoreSettingsConstraintLayout_Click;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}
	}
}