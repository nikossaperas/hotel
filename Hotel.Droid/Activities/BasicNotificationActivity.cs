using System;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Com.Airbnb.Lottie;
using Hotel.Droid.Helpers;
using Framework.Common; 
using Android.Animation;
using AndroidX.AppCompat.Widget;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BasicNotificationActivity : AbstractActivity
	{
		private TextView messageTextView;
		private LottieAnimationView animationView;
		private AppCompatImageView imageView;
		private Enums.NotificationType NotificationType { get; set; }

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
			string notificationType = this.Intent?.GetStringExtra("NotificationId");
			if (string.IsNullOrEmpty(notificationType))
				Finish();

			Enum.TryParse(notificationType, out Enums.NotificationType notType);
			this.NotificationType = notType;

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

			if (titleBarView == null || titleBarTextView == null)
				return;

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, this.NotificationType.ToString());
			this.SupportActionBar.CustomView = titleBarView;

			this.messageTextView = this.FindViewById<TextView>(Resource.Id.activity_basic_notification_message_textview);
			this.animationView = this.FindViewById<LottieAnimationView>(Resource.Id.activity_basic_notification_animation);
			this.imageView = this.FindViewById<AppCompatImageView>(Resource.Id.activity_basic_notification_imageview);

			if (this.messageTextView == null || this.animationView == null || this.imageView == null)
				Finish();

			this.messageTextView.Text = GetLabelText();

			HideImageView();

			SetAnimationRepeatCount();

			this.imageView.Alpha = 0;

			this.animationView.Alpha = 1;
			this.animationView.Progress = 0f;
			this.animationView.Speed = 1;
			this.animationView.SetAnimation(GetAnimation());
			this.animationView.PlayAnimation();
			this.animationView.AddAnimatorListener(new LottieAnimationListener(this));
		}

		public void AnimationEnded()
		{
			switch (this.NotificationType)
			{
				case Enums.NotificationType.DidYouKnow:
					{
						//Fade In Image
						this.imageView.Alpha = 0;
						this.imageView.SetImageResource(Resource.Drawable.MykonosPiratesMap);
						this.imageView.Visibility = ViewStates.Visible;
						this.imageView.Animate().Alpha(1).SetDuration(UIHelper.GetFadeOutAnimationDuration()).Start();

						//Fade Out Animation
						this.animationView.Alpha = 1;
						this.animationView.Animate().Alpha(0).SetDuration(UIHelper.GetFadeOutAnimationDuration()).Start();

						break;
					}
			}
		}

		private void HideImageView()
		{
			switch (this.NotificationType)
			{
				case Enums.NotificationType.Welcome:
					{
						this.imageView.Visibility = ViewStates.Invisible;
						break;
					}
				case Enums.NotificationType.Goodbye:
					{
						this.imageView.Visibility = ViewStates.Invisible;
						break;
					}
				case Enums.NotificationType.DidYouKnow:
					{
						this.imageView.Visibility = ViewStates.Invisible;
						break;
					}
			}
		}

		private void SetAnimationRepeatCount()
		{
			switch (this.NotificationType)
			{
				case Enums.NotificationType.Welcome:
					{
						this.animationView.RepeatCount = 1;
						break;
					}
				case Enums.NotificationType.Goodbye:
					{
						this.animationView.RepeatCount = 1;
						break;
					}
				case Enums.NotificationType.DidYouKnow:
					{
						this.animationView.RepeatCount = 0;
						break;
					}
			}
		}

		private string GetLabelText()
		{
			switch (this.NotificationType)
			{
				case Enums.NotificationType.Welcome:
					{
						return string.Format(this.GetString(Resource.String.WelcomeNotificationText), Constants.HotelName);
					}
				case Enums.NotificationType.Goodbye:
					{
						return string.Format(this.GetString(Resource.String.GoodbyeNotificationText), Constants.HotelName);
					}
				case Enums.NotificationType.DidYouKnow:
					{
						return this.GetString(Resource.String.DidYouKnowNotification);
					}

			}

			return string.Empty;
		}

		private string GetAnimation()
		{
			switch (this.NotificationType)
			{
				case Enums.NotificationType.Welcome:
					{
						return "welcome_notification.json";
					}
				case Enums.NotificationType.Goodbye:
					{
						return "goodbye_notification.json";
					}
				case Enums.NotificationType.DidYouKnow:
					{
						return "did_you_know_notification.json";
					}
			}

			return string.Empty;
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("NotificationId", this.NotificationType.ToString());
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private class LottieAnimationListener : Java.Lang.Object, Animator.IAnimatorListener
		{
			private WeakReference<BasicNotificationActivity> WeakActivity;

			public LottieAnimationListener(BasicNotificationActivity activity)
			{
				this.WeakActivity = new WeakReference<BasicNotificationActivity>(activity);
			}

			public void OnAnimationCancel(Animator animation)
			{

			}

			public void OnAnimationEnd(Animator animation)
			{
				BasicNotificationActivity basicNotificationActivity = null;
				this.WeakActivity?.TryGetTarget(out basicNotificationActivity);
				basicNotificationActivity?.AnimationEnded();
			}

			public void OnAnimationRepeat(Animator animation)
			{

			}

			public void OnAnimationStart(Animator animation)
			{

			}
		}
	}
}