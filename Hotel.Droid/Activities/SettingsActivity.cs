using System;
using System.Reactive.Linq;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Xamarin.Essentials;
using System.Threading;
using System.Reactive.Concurrency;
using AndroidX.ConstraintLayout.Widget;
using Framework.Common;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public  class SettingsActivity : AbstractActivity
	{
		private IDisposable settingsMoreClickObservable;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			
			SetContentView(Resource.Layout.activity_settings);

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Settings";
				this.SupportActionBar.CustomView = titleBarView;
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
       
        private void Init()
        {
            var versionNumberTextView = FindViewById<TextView>(Resource.Id.versionnumber_textview);
            versionNumberTextView.Text = $"Version {AppInfo.VersionString}";

            var settingsMoreConstraint = FindViewById<ConstraintLayout>(Resource.Id.settings_more_constraint);

            this.settingsMoreClickObservable?.Dispose();
            this.settingsMoreClickObservable = Observable.FromEventPattern(
                    handler => settingsMoreConstraint.Click += handler,
                    handler => settingsMoreConstraint.Click -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
                    AppInfo.ShowSettingsUI();
                });
        }

        private void DisposeSubscriptions()
        {
            this.settingsMoreClickObservable?.Dispose();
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