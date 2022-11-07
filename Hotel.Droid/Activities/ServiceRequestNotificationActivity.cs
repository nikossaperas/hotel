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

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ServiceRequestNotificationActivity : AbstractActivity
	{
		private TextView messageTextView;
		private LottieAnimationView animationView;
		private string notificationData;
		private string requestedServiceKey;
		private string requestedServiceType;
		private string requestedServiceStatusString;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_service_request_notification);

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

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, "Requested Service");
			this.SupportActionBar.CustomView = titleBarView;
		}

		private void Init()
		{
			this.notificationData = this.Intent?.GetStringExtra("NotificationData");
			if (!string.IsNullOrEmpty(this.notificationData))
			{
				string[] dataItems = this.notificationData.Split("$", StringSplitOptions.RemoveEmptyEntries);

				if (dataItems.Length < 3)
					Finish();

				this.requestedServiceKey = dataItems[0];
				this.requestedServiceType = dataItems[1];
				this.requestedServiceStatusString = dataItems[2];
			}
			else
			{
				Finish();
			}

			this.messageTextView = this.FindViewById<TextView>(Resource.Id.activity_service_request_message_textview);
			this.animationView = this.FindViewById<LottieAnimationView>(Resource.Id.activity_service_request_animation);

			if (this.messageTextView == null || this.animationView == null)
				Finish();

			this.messageTextView.Text = $"Your {GetServiceRequestText()} has been {this.requestedServiceStatusString.ToLower()}." + GetServiceRequestAdditionalText();

			this.animationView.RepeatCount = 1;
			this.animationView.Progress = 0f;
			this.animationView.Speed = 1;
			if (this.requestedServiceStatusString == Enums.BasicServiceRequestsStatus.Accepted.ToString())
				this.animationView.SetAnimation("requested_service_accepted.json");
			else if (this.requestedServiceStatusString == Enums.BasicServiceRequestsStatus.Declined.ToString())
				this.animationView.SetAnimation("requested_service_declined.json");
			this.animationView.PlayAnimation();
		}

		public string GetServiceRequestText()
		{

			switch (this.requestedServiceType)
			{
				case nameof(AmenitiesRequest):
					{
						return "amenities request";
					}
				case nameof(DoNotDisturbRequest):
					{
						return "do not disturb request";
					}
				case nameof(EarlyCheckInRequest):
					{

						return "early check in request";
					}
				case nameof(LateCheckOutRequest):
					{
						return "late check out request";

					}
				case nameof(BaggageRequest):
					{
						return "baggage request";
					}
				case nameof(BreakfastRequest):
					{
						return "breakfast request";
					}
				default:
					{
						return "request";
					}
			}
		}

        public string GetServiceRequestAdditionalText()
        {
            switch (this.requestedServiceType)
            {
                case nameof(AmenitiesRequest):
                    {
                        return string.Empty;
                    }
                case nameof(DoNotDisturbRequest):
                    {
                        return string.Empty;
                    }
                case nameof(EarlyCheckInRequest):
                    {

                        return "However,please contact the hotel reception since we might be able to fulfill your request.";
                    }
                case nameof(LateCheckOutRequest):
                    {
                        return "However,please contact the hotel reception since we might be able to fulfill your request.";

                    }
                case nameof(BaggageRequest):
                    {
                        return string.Empty;
                    }
                case nameof(BreakfastRequest):
                    {
                        return string.Empty;
                    }
                default:
                    {
                        return "request";
                    }
            }
        }

        protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("NotificationData", this.notificationData);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void DisposeSubscriptions()
		{
			this.animationView?.CancelAnimation();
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