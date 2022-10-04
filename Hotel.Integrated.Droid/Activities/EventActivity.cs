using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class EventActivity : AbstractActivity
    {
        private TextView notificationTextView;
        private ImageView notificationImageView;
        private TextView notificationMessageTextView;
        private ProgressBar progressBar;
        private string notificationId;
        private string notificationMessage;
        private bool comingFromEvents;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_event);

            if (this.SupportActionBar == null)
                return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            this.SupportActionBar.SetDisplayShowCustomEnabled(true);
            this.SupportActionBar.SetDisplayShowTitleEnabled(false);

            View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            if (titleBarView != null)
                this.SupportActionBar.CustomView = titleBarView;
        }

        private void Init()
        {
            this.notificationId = this.Intent?.GetStringExtra("NotificationId");
            if (string.IsNullOrEmpty(this.notificationId))
                Finish();

            this.comingFromEvents = this.Intent?.GetBooleanExtra("ComingFromEvents", default(bool)) ?? default(bool);

            this.notificationTextView = FindViewById<TextView>(Resource.Id.notification_textview);
            this.progressBar = FindViewById<ProgressBar>(Resource.Id.notification_progressbar_loading);
            this.notificationMessageTextView = FindViewById<TextView>(Resource.Id.notification_txt_message);
            this.notificationImageView = FindViewById<ImageView>(Resource.Id.notification_imageView);

            if (int.TryParse(this.notificationId, out int eventNotificationId) && eventNotificationId > 0)
            {
                this.notificationTextView.Visibility = ViewStates.Gone;
                this.notificationMessageTextView.Visibility = ViewStates.Gone;

                if (this.comingFromEvents)
                {
                    this.progressBar.Visibility = ViewStates.Gone;
                    EventItem eventItem = GetEventFromCache();
                    if (eventItem == null)
                    {
                        this.progressBar.Visibility = ViewStates.Visible;

                        Task.Run(async () =>
                        {
                            Tuple<EventItem, string> eventResult = await GetEvent();
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                HandleModel(eventResult.Item1, eventResult.Item2);
                            });
                        });
                    }
                    else
                        HandleModel(eventItem, null);
                }
                else
                {
                    this.progressBar.Visibility = ViewStates.Visible;
                    Task.Run(async () =>
                    {

                        Tuple<EventItem, string> eventResult = await GetEvent();
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            HandleModel(eventResult.Item1, eventResult.Item2);
                        });
                    });
                }
            }
            else
            {
                this.notificationMessage = this.Intent?.GetStringExtra("NotificationMessage");
                this.notificationTextView.Text = this.notificationMessage;
                this.notificationMessageTextView.Text = string.Empty;

                //Weather notification message
                if (int.TryParse(this.notificationId, out int intNotificationId) && intNotificationId == -99)
                {
                    Task.Run(async () =>
                    {
                        try
                        {
                            await ImageService.Instance
                                .LoadUrl(Urls.GetWeatherNotificationImageUrl())
                                .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Norifiacation.ToString(), "WeatherNotificationMessage"); })
                                .Retry(3)
                                .CacheKey("WeatherNotificationMessage")
                                .FadeAnimation(true)
                                .IntoAsync(this.notificationImageView);
                        }
                        catch (Exception ex)
                        {
                            Crashes.TrackError(ex);
                        }
                    });
                }

                this.progressBar.Visibility = ViewStates.Gone;
                this.notificationTextView.Visibility = ViewStates.Visible;
                this.notificationMessageTextView.Visibility = ViewStates.Gone;
            }

            TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
            if (titleBarTextView != null)
            {
                string titleString = this.comingFromEvents ? GetString(Resource.String.Event) : GetString(Resource.String.Notification);
                titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, titleString);
            }
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutString("NotificationId", this.notificationId);
            existingExtras.PutString("NotificationMessage", this.notificationMessage);
            existingExtras.PutBoolean("ComingFromEvents", this.comingFromEvents);
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private void DisposeSubscriptions()
        {
            this.notificationImageView?.SetImageDrawable(null);
            try
            {
                ImageService.Instance.CancelWorkForView(this.notificationImageView);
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

        public void HandleModel(EventItem eventItem, string message)
        {
            if (eventItem != null)
            {
                this.notificationTextView.Visibility = ViewStates.Visible;
                this.notificationTextView.Text = eventItem.Text;

                Task.Run(async () =>
                {
                    try
                    {
                        await ImageService.Instance
                            .LoadUrl(Urls.GetEventsImageUrl(eventItem.ImageName))
                            .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Norifiacation.ToString(), eventItem.ImageName); })
                            .Retry(3)
                            .CacheKey(eventItem.ImageName)
                            .FadeAnimation(true)
                            .IntoAsync(this.notificationImageView);
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }
                });

                this.progressBar.Visibility = ViewStates.Gone;
                this.notificationMessageTextView.Visibility = ViewStates.Gone;
            }
            else
            {
                this.progressBar.Visibility = ViewStates.Gone;
                this.notificationMessageTextView.Visibility = ViewStates.Visible;
                this.notificationMessageTextView.Text = message;
                this.notificationTextView.Visibility = ViewStates.Gone;
            }
        }

        private EventItem GetEventFromCache()
        {
            string eventsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.Events.ToString());

            if (string.IsNullOrEmpty(eventsJsonString))
                return null;

            List<EventItem> eventItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<EventItem>>(eventsJsonString);

            return eventItems.FirstOrDefault(x => x.Id.ToString() == this.notificationId);
        }

        private async Task<Tuple<EventItem, string>> GetEvent()
        {
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetEventUrl(this.notificationId.ToString()));
                return new Tuple<EventItem, string>(item1: Newtonsoft.Json.JsonConvert.DeserializeObject<EventItem>(resultsResponse.Content.ReadAsStringAsync().Result), item2: null);
            }
            catch (Exception ex)
            {

                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    return new Tuple<EventItem, string>(item1: null, item2: this.GetString(Resource.String.no_internet_error));
                }
                //Any other error
                else
                {
                    return new Tuple<EventItem, string>(item1: null, item2: this.GetString(Resource.String.general_error));
                }
            }
            finally
            {
                httpClient?.Dispose();
            }
        }
    }
}