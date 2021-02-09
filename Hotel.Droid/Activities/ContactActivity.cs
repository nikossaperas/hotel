using System;
using Android.Content;
using Android.OS;
using Android.Views;
using System.Reactive.Linq;
using System.Threading;
using System.Reactive.Concurrency;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Hotel.Droid.Helpers;
using Framework.Common;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ContactActivity : AbstractActivity
	{
		private IDisposable phoneClickObservable;
		private IDisposable mailClickObservable;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_contact);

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

		public void Init()
		{
			ConstraintLayout phoneConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.contact_phone_constraint);
			
			if (phoneConstraint != null)
			{
				this.phoneClickObservable?.Dispose();

				this.phoneClickObservable = Observable.FromEventPattern(
						handler => phoneConstraint.Click += handler,
						handler => phoneConstraint.Click -= handler)
					.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.SubscribeOn(TaskPoolScheduler.Default)
					.ObserveOn(SynchronizationContext.Current)
					.Subscribe(onNext: (obj) =>
					{
						Intent i = new Intent(Intent.ActionDial, Android.Net.Uri.Parse("tel:" + Constants.ContactPhone));
						StartActivity(i);
					});

			}

			ConstraintLayout mailConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.contact_mail_constraint);

			if (mailConstraint != null)
			{
				this.mailClickObservable?.Dispose();

				this.mailClickObservable = Observable.FromEventPattern(
						handler => mailConstraint.Click += handler,
						handler => mailConstraint.Click -= handler)
					.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
					.SelectMany(x => x.Take(1))
					.SubscribeOn(TaskPoolScheduler.Default)
					.ObserveOn(SynchronizationContext.Current)
					.Subscribe(onNext: (obj) =>
					{
						Intent emailIntent = new Intent(Intent.ActionSendto, Android.Net.Uri.FromParts("mailto", Constants.MailTo, null));
						emailIntent.PutExtra(Intent.ExtraSubject, "Subject");
						emailIntent.PutExtra(Intent.ExtraText, "Body");
						StartActivity(Intent.CreateChooser(emailIntent, "Send email..."));
					});
			}
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.phoneClickObservable?.Dispose();
			this.mailClickObservable?.Dispose();
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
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