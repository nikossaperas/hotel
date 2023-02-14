using System;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Com.Airbnb.Lottie;
using Hotel.Droid.Helpers;
using Framework.Common;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using System.Threading.Tasks;

namespace Hotel.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class BasicNotificationActivity : AbstractActivity
    {
        private TextView messageTextView;
        private LottieAnimationView animationView;

        private Enums.NotificationType NotificationType { get; set; }
        private string NotificationMessage { get; set; }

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

            titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, GetTitle());
            this.SupportActionBar.CustomView = titleBarView;

            this.messageTextView = this.FindViewById<TextView>(Resource.Id.activity_basic_notification_message_textview);
            this.animationView = this.FindViewById<LottieAnimationView>(Resource.Id.activity_basic_notification_animation);


            if (this.messageTextView == null || this.animationView == null)
                Finish();

            this.messageTextView.Text = GetLabelText();

            SetAnimationRepeatCount();

            this.animationView.Alpha = 1;
            this.animationView.Progress = 0f;
            this.animationView.Speed = 1;
            this.animationView.SetAnimation(GetAnimation());
            this.animationView.PlayAnimation();

            AfterNotificationOperation();
        }

        private string GetTitle()
        {
            switch (this.NotificationType)
            {
                case Enums.NotificationType.Welcome:
                    {
                        return $"{Enums.NotificationType.Welcome}";
                    }
                case Enums.NotificationType.Goodbye:
                    {
                        return $"{Enums.NotificationType.Goodbye}";
                    }
                case Enums.NotificationType.DidYouKnow:
                    {
                        return "Did You Know?";
                    }
                case Enums.NotificationType.ECheckIn:
                    {
                        return "E-CheckIn Documents";
                    }
                case Enums.NotificationType.ComplaintReply:
                    {
                        return "About your Complaint";
                    }
                   case Enums.NotificationType.SwimmingPoolInfo:
                    {
                        return "Swimming Pool Information";
                    }

            }
            return String.Empty;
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
                case Enums.NotificationType.ECheckIn:
                    {
                        this.animationView.RepeatCount = 1;
                        break;
                    }
                case Enums.NotificationType.ComplaintReply:
                    {
                        this.animationView.RepeatCount = 0;
                        break;
                    }
                case Enums.NotificationType.SwimmingPoolInfo:
                    {
                        this.animationView.RepeatCount = 1;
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
                case Enums.NotificationType.ECheckIn:
                    {
                        return this.GetString(Resource.String.ECheckInDocuments);
                    }
                case Enums.NotificationType.ComplaintReply:
                    {
                        this.NotificationMessage = this.Intent?.GetStringExtra("NotificationMessage");
                        if (string.IsNullOrEmpty(this.NotificationMessage))
                            Finish();

                        return this.NotificationMessage;
                    }
                case Enums.NotificationType.SwimmingPoolInfo:
                    {
                        return this.GetString(Resource.String.SwimmingPoolInfo);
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
                case Enums.NotificationType.ECheckIn:
                    {
                        return "requested_service_accepted.json";
                    }
                case Enums.NotificationType.ComplaintReply:
                    {
                        return "requested_service_accepted.json";
                    }
                case Enums.NotificationType.SwimmingPoolInfo:
                    {
                        return "swimming_pool_info_notification.json";
                    }
            }

            return string.Empty;
        }

        private void AfterNotificationOperation()
        {
            try
            {
                switch (this.NotificationType)
                {
                    case Enums.NotificationType.ECheckIn:
                        {
                            Task.Run(async () => { await ServicesProvider.ECheckInService.CompleteECheckIn(); });
                            return;
                        }
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutString("NotificationId", this.NotificationType.ToString());
            existingExtras.PutString("NotificationMessage", this.NotificationMessage?.ToString() ?? string.Empty);
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }
    }
}