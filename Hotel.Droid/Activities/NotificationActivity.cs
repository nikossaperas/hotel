using System;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using FFImageLoading;
using Framework.Common;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Notification = Framework.Models.Notification;

namespace Hotel.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class NotificationActivity : AbstractActivity
    {
        private GetNotificationTask getNotificationTask;
        private TextView TxtNotification;
        private ImageView Image;
        private TextView TxtMessage;
        private ProgressBar ProgressBar;
        private string NotificationId;
        private bool ComingFromEvent;

        private string NotificationMessage;
      
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_notification);


            if (this.SupportActionBar != null)
            {
                this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
                this.SupportActionBar.SetDisplayShowHomeEnabled(true);

                this.SupportActionBar.SetDisplayShowCustomEnabled(true);
                this.SupportActionBar.SetDisplayShowTitleEnabled(false);

                var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);               
                this.SupportActionBar.CustomView = titleBarView;
            }
        }

        private void Init()
        {
            if (this.Intent.GetStringExtra("NotificationId") != null)
            {
                this.NotificationId = this.Intent.GetStringExtra("NotificationId");
            }
            else
            {
                Finish();
            }

            this.ComingFromEvent = this.Intent.GetBooleanExtra("Event", default(bool));

            var titleString = "Notification";
            if (this.ComingFromEvent)
            {
                titleString = "Event";
            }

            if (this.SupportActionBar != null)
                this.SupportActionBar.CustomView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).TextFormatted = UIHelper.GetSpannableWithFontForString(this, titleString);

            this.TxtNotification = FindViewById<TextView>(Resource.Id.notification_textview);
            this.ProgressBar = FindViewById<ProgressBar>(Resource.Id.notification_progressbar_loading);
            this.TxtMessage = FindViewById<TextView>(Resource.Id.notification_txt_message);
            this.Image = FindViewById<ImageView>(Resource.Id.notification_imageView);

            if (int.TryParse(this.NotificationId, out int eventNotificationId) && eventNotificationId>0)
            {
	            this.ProgressBar.Visibility = ViewStates.Visible;
	            this.TxtNotification.Visibility = ViewStates.Gone;
	            this.TxtMessage.Visibility = ViewStates.Gone;

                this.getNotificationTask = new GetNotificationTask(this, int.Parse(this.NotificationId));
	            this.getNotificationTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
            }
            else
            {
				if (!string.IsNullOrEmpty(this.Intent.GetStringExtra("NotificationMessage")))
				{
                    this.NotificationMessage = this.Intent.GetStringExtra("NotificationMessage");
                }
				
                this.TxtNotification.Text = this.NotificationMessage;
                this.TxtMessage.Text = string.Empty;

                //Weather notification message
                if (int.TryParse(this.NotificationId,out int intNotificationId) && intNotificationId == -99)
				{
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await ImageService.Instance
                                .LoadUrl(UIHelper.GetWeatherNotificationImageUrl())
                                .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Norifiacation.ToString(), "WeatherNotificationMessage"); })
                                .Retry(3)
                                .CacheKey("WeatherNotificationMessage")
                                .FadeAnimation(true)
                                .IntoAsync(this.Image);
                        }
                        catch (Exception)
                        {

                        }
                    });
                }
                

                this.ProgressBar.Visibility = ViewStates.Gone;
                this.TxtNotification.Visibility = ViewStates.Visible;
                this.TxtMessage.Visibility = ViewStates.Gone;
            }
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            var existingExtras = this.Intent.Extras ?? new Bundle();
            existingExtras.PutString("NotificationId", this.NotificationId);
            existingExtras.PutString("NotificationMessage", this.NotificationMessage);
            existingExtras.PutBoolean("Event",this.ComingFromEvent);
            this.Intent.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private void DisposeSubscriptions()
        {
            this.Image?.SetImageDrawable(null);
            try
            {
                ImageService.Instance.CancelWorkForView(this.Image);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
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

        public void HandleModel(Notification notification, string message)
        {
            if (notification != null)
            {
                this.TxtNotification.Visibility = ViewStates.Visible;
                this.TxtNotification.Text = notification.Text;

                _ = Task.Run(async () =>
                {
	                try
	                {
		                await ImageService.Instance
			                .LoadUrl(UIHelper.GetNotificationImageUrl(notification.ImageName))
			                .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Norifiacation.ToString(), notification.ImageName); })
			                .Retry(3)
			                .CacheKey(notification.ImageName)
			                .FadeAnimation(true)
			                .IntoAsync(this.Image);
                    }
	                catch (Exception)
	                {

	                }
                });

                this.ProgressBar.Visibility = ViewStates.Gone;
                this.TxtMessage.Visibility = ViewStates.Gone;
            }
            else
            {
                this.ProgressBar.Visibility = ViewStates.Gone;
                this.TxtMessage.Visibility = ViewStates.Visible;
                this.TxtMessage.Text = message;
                this.TxtNotification.Visibility = ViewStates.Gone;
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

        private class GetNotificationTask : AsyncTask
        {
            private WeakReference<NotificationActivity> NotificationActivity;
            private Notification Notification;
            private string Message;
            private int NotificationId;

            public GetNotificationTask(NotificationActivity activity, int notificationId)
            {
                this.NotificationActivity = new WeakReference<NotificationActivity>(activity);
                this.NotificationId = notificationId;
            }

            protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
            {
                var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync(UIHelper.GetNotificationUrl(this.NotificationId.ToString()));

                Func<Task> getModels = async () =>
                {
                    var resultsresponse = await getModelsTask;
                    var notification = Newtonsoft.Json.JsonConvert.DeserializeObject<Notification>(resultsresponse.Content.ReadAsStringAsync().Result);
                    this.Notification = notification;
                };

                try
                {
                    getModels().Wait();
                }
                catch (Exception ex)
                {
                    this.NotificationActivity.TryGetTarget(out var notificationActivity);
                    if (notificationActivity != null)
                    {
                        //No internet connection
                        if (ex.InnerException is Java.Net.UnknownHostException)
                        {
                            this.Message = notificationActivity.GetString(Resource.String.no_internet_error);
                        }
                        //Any other error
                        else
                        {
                            this.Message = notificationActivity.GetString(Resource.String.general_error);
                        }
                    }
                }
                return null;
            }

            protected override void OnPostExecute(Java.Lang.Object result)
            {
                this.NotificationActivity.TryGetTarget(out var activity);
                activity?.HandleModel(this.Notification, this.Message);
            }
        }
    }
}