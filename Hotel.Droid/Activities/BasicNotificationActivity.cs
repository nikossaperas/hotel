using System;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Com.Airbnb.Lottie;
using Hotel.Droid.Helpers;
using Framework.Models;
using Framework.Common;
using static Framework.Common.Enums;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BasicNotificationActivity : AbstractActivity
	{
		private TextView messageTextView;
		private LottieAnimationView animationView;
		private NotificationType NotificationType { get; set; }


		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_basic_notification);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);
		}


		private void Init()
		{
			BindSubscriptions();
			InitFlow();
		}

		private void DisposeSubscriptions()
		{
			this.animationView?.CancelAnimation();
		}

		private void BindSubscriptions()
		{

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

		private void InitFlow()
		{
			string notificationType = this.Intent?.GetStringExtra("NotificationType");
			if (string.IsNullOrEmpty(notificationType))
				Finish();

			Enum.TryParse(notificationType, out NotificationType notType);
			this.NotificationType = notType;

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

			if (titleBarView == null || titleBarTextView == null)
				return;

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, this.NotificationType.ToString());
			this.SupportActionBar.CustomView = titleBarView;

			this.messageTextView = this.FindViewById<TextView>(Resource.Id.activity_basic_notification_message_textview);
			this.animationView = this.FindViewById<LottieAnimationView>(Resource.Id.activity_basic_notification_animation);

			if (this.messageTextView == null || this.animationView == null)
				Finish();

			this.messageTextView.Text = GetLabelText();

			this.animationView.RepeatCount = 1;
			this.animationView.Progress = 0f;
			this.animationView.Speed = 1;
			this.animationView.SetAnimation(GetAnimation());
			this.animationView.PlayAnimation();
		}

		private string GetLabelText()
		{
			switch (this.NotificationType)
			{
				case NotificationType.Welcome:
					{
						return string.Format(this.GetString(Resource.String.WelcomeNotificationText), Constants.HotelName);
					}
				case NotificationType.Goodbye:
					{
						return string.Format(this.GetString(Resource.String.GoodbyeNotificationText), Constants.HotelName);
					}
			}

			return string.Empty;
		}

		private string GetAnimation()
		{
			switch (this.NotificationType)
			{
				case NotificationType.Welcome:
					{
						return "welcome_notification.json";
					}
				case NotificationType.Goodbye:
					{
						return "goodbye_notification.json";
					}
			}

			return string.Empty;
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("NotificationType", this.NotificationType.ToString());
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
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