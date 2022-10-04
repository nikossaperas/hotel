using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.Helpers;
using Framework.Helpers;
using Framework.Models;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Framework.Common;
using Xamarin.Essentials;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Fragments
{
    public class EventsFragment : AbstractFragment
    {
        private RecyclerView notificationsRecycler;
        private TextView txtMessage;
        private TextView titleTextView;
        private ProgressBar progressBar;
        private MarginItemDecoration itemDecoration;

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_events, container, false);
        }

        public void Init()
        {
            this.notificationsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.events_recyclerView);
            this.progressBar = this.View.FindViewById<ProgressBar>(Resource.Id.events_progressbar_loading);
            this.txtMessage = this.View.FindViewById<TextView>(Resource.Id.events_error_message_textView);
            this.titleTextView = this.View.FindViewById<TextView>(Resource.Id.events_title_textView);

            if (this.notificationsRecycler == null || this.progressBar == null ||
                this.txtMessage == null || this.titleTextView == null)
                return;

            if (this.notificationsRecycler.GetLayoutManager() == null)
                this.notificationsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));

            this.notificationsRecycler.SaveEnabled = true;

            if (this.itemDecoration != null)
                this.notificationsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.notificationsRecycler.AddItemDecoration(itemDecoration);

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            this.titleTextView.Text = $"{DroidUtils.GetCurrentLocalDateTime().Year} Events";

            string eventsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.Events.ToString());
            if (!string.IsNullOrEmpty(eventsJsonString))
            {
                this.progressBar.Visibility = ViewStates.Gone;
                this.txtMessage.Visibility = ViewStates.Gone;
                this.notificationsRecycler.Visibility = ViewStates.Gone;

                List<EventItem> eventItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<EventItem>>(eventsJsonString);
                HandleModel(eventItems, null);
            }
            else
            {
                this.progressBar.Visibility = ViewStates.Visible;
                this.txtMessage.Visibility = ViewStates.Gone;
                this.notificationsRecycler.Visibility = ViewStates.Gone;

                Task.Run(async () =>
                {

                    (string message, List<EventItem> evetnItems) result = await GetEvents();

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (UIHelper.IsActivityVisible(this.Activity) && UIHelper.GetCurrentPage(this.Activity) == DroidPages.Events)
                            HandleModel(result.evetnItems, result.message);
                    });
                });
            }
        }

        public void HandleModel(List<EventItem> notifications, string message)
        {
            this.progressBar.Visibility = ViewStates.Gone;

            if (!string.IsNullOrEmpty(message))
            {
                this.txtMessage.Visibility = ViewStates.Visible;
                this.txtMessage.Text = message;
                this.notificationsRecycler.Visibility = ViewStates.Gone;
            }
            else
            {
                if (this.notificationsRecycler.GetAdapter() is EventsAdapter notificationsAdapter)
                {
                    notificationsAdapter.SetModel(notifications);
                    notificationsAdapter.SetNotificationItemClickListener(new EventsItemClickListener(this.notificationsRecycler, this.Activity));
                    notificationsAdapter.NotifyDataSetChanged();
                }
                else
                {
                    EventsAdapter newAdapter = new EventsAdapter(notifications);
                    newAdapter.SetNotificationItemClickListener(new EventsItemClickListener(this.notificationsRecycler, this.Activity));
                    this.notificationsRecycler.SetAdapter(newAdapter);
                    this.notificationsRecycler.GetAdapter().NotifyDataSetChanged();
                }

                this.notificationsRecycler.Visibility = ViewStates.Visible;
                this.txtMessage.Visibility = ViewStates.Gone;
            }
        }

        private void BindSubscriptions()
        {

        }

        private void DisposeSubscriptions()
        {
            this.notificationsRecycler?.ClearOnScrollListeners();
            this.notificationsRecycler?.SetLayoutManager(null);

            this.notificationsRecycler?.GetAdapter()?.Dispose();
            this.notificationsRecycler?.SetAdapter(null);
        }

        public override void OnResume()
        {
            Init();
            base.OnResume();
        }

        public override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        private async Task<(string message, List<EventItem> evetnItems)> GetEvents()
        {
            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetEventsUrl());
                if (!resultsResponse.IsSuccessStatusCode)
                    throw new Exception();

                string eventsJsonString = resultsResponse.Content.ReadAsStringAsync().Result;

                if (string.IsNullOrEmpty(eventsJsonString))
                    throw new Exception();

                ServicesProvider.Cache.Set(Enums.CacheItem.Events.ToString(), eventsJsonString, DroidUtils.GetTimespanUntilStaticContentExpiration());

                List<EventItem> events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<EventItem>>(eventsJsonString);

                return (null, events);
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    return (message: this.GetString(Resource.String.no_internet_error), null);
                }
                //Any other error
                else
                {
                    return (this.GetString(Resource.String.general_error), null);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }
        }
    }
}