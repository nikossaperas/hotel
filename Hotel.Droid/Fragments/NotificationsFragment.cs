using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Support.V4.App;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using FFImageLoading;
using IlianthosHouses.Activities;
using IlianthosHouses.Adapter;
using IlianthosHouses.Helpers;
using Notification = IlianthosHouses.Models.Notification;

namespace IlianthosHouses
{
    public class NotificationsFragment : Android.Support.V4.App.Fragment
    {
        private GetNotificationsTask getNotificationsTask;
        private RecyclerView NotificationsRecycler;
        private TextView txtMessage;
        private ProgressBar progressBar;
        private MarginItemDecoration itemDecoration;

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_notifications, container, false);
        }

        public void Init()
        {
            if (this.Activity is MainActivity mainActivity)
            {
                if (mainActivity.GetCurrentPage() == Pages.Notifications)
                {
                    this.NotificationsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.notifications_recyclerView);
                    this.NotificationsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
                    this.NotificationsRecycler.ClearOnScrollListeners();
                    this.NotificationsRecycler.AddOnScrollListener(new NotificationsRecyclerScrollListener());
                    
                    if(this.itemDecoration!=null)
                        this.NotificationsRecycler.RemoveItemDecoration(this.itemDecoration);

                    this.itemDecoration = new MarginItemDecoration((int) Resources.GetDimension(Resource.Dimension.recycler_items_space));
                    this.NotificationsRecycler.AddItemDecoration(itemDecoration);

                    this.progressBar = this.View.FindViewById<ProgressBar>(Resource.Id.notifications_progressbar_loading);
                    this.txtMessage = this.View.FindViewById<TextView>(Resource.Id.notifications_txt_message);


                    this.progressBar.Visibility = ViewStates.Visible;
                    this.NotificationsRecycler.Visibility = ViewStates.Gone;
                    this.txtMessage.Visibility = ViewStates.Gone;

                    this.getNotificationsTask = new GetNotificationsTask(this);
                    this.getNotificationsTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
                }
            }
        }

        public void HandleModel(List<Notification> notifications, string message)
        {
            this.progressBar.Visibility = ViewStates.Gone;

            if (!string.IsNullOrEmpty(message))
            {
                this.txtMessage.Visibility = ViewStates.Visible;
                this.txtMessage.Text = message;
                this.NotificationsRecycler.Visibility = ViewStates.Gone;
            }
            else
            {
                if (this.NotificationsRecycler.GetAdapter() is NotificationsAdapter notificationsAdapter)
                {
                    notificationsAdapter.SetModel(notifications);
                    notificationsAdapter.SetNotificationItemClickListener(new NotificationItemClickListener(this.NotificationsRecycler, this.Activity));
                    notificationsAdapter.NotifyDataSetChanged();
                }
                else
                {
                    var newAdapter = new NotificationsAdapter(notifications);
                    newAdapter.SetNotificationItemClickListener(new NotificationItemClickListener(this.NotificationsRecycler, this.Activity));
                    this.NotificationsRecycler.SetAdapter(newAdapter);
                    this.NotificationsRecycler.GetAdapter().NotifyDataSetChanged();
                }


                this.NotificationsRecycler.Visibility = ViewStates.Visible;
                this.txtMessage.Visibility = ViewStates.Gone;
            }
        }
        
        public void DisposeSubscriptions()
        {
          this.NotificationsRecycler?.ClearOnScrollListeners();
          this.NotificationsRecycler?.SetLayoutManager(null);
          this.NotificationsRecycler?.SetAdapter(null);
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

        public class NotificationsRecyclerScrollListener : RecyclerView.OnScrollListener
        {
            public NotificationsRecyclerScrollListener()
            {

            }

            public override void OnScrollStateChanged(RecyclerView recyclerView, int newState)
            {
                base.OnScrollStateChanged(recyclerView, newState);
                switch (newState)
                {
                    case RecyclerView.ScrollStateDragging:
                        //ImageService.Instance.SetPauseWork(true);
                        break;
                    case RecyclerView.ScrollStateIdle:
                        {
                            //ImageService.Instance.SetPauseWork(false);
                            break;
                        }
                }
            }
        }
        private class GetNotificationsTask : AsyncTask
        {
            private WeakReference<NotificationsFragment> notificationsFragment;
            private List<Models.Notification> Notifications;
            private string Message;

            public GetNotificationsTask(NotificationsFragment fragment)
            {
                this.notificationsFragment = new WeakReference<NotificationsFragment>(fragment);
            }

            protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
            {
                var httpClient = new IlianthosHousesHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync("http://ilianthoshouses.com/Notifications/en/all?type=json");

                Func<Task> GetModels = async () =>
                {
                    var resultsResponse = await getModelsTask;
                    this.Notifications = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Models.Notification>>(resultsResponse.Content.ReadAsStringAsync().Result);
                };

                try
                {
                    GetModels().Wait();
                }
                catch (Exception ex)
                {
                    this.notificationsFragment.TryGetTarget(out var notificationsfragment);
                    if (notificationsfragment != null)
                    {
                        //No internet connection
                        if (ex.InnerException is Java.Net.UnknownHostException)
                        {
                            this.Message = notificationsfragment.GetString(Resource.String.no_internet_error);
                        }
                        //Any other error
                        else
                        {
                            this.Message = notificationsfragment.GetString(Resource.String.general_error);
                        }
                    }
                }
                return null;
            }

            protected override void OnPostExecute(Java.Lang.Object result)
            {
                this.notificationsFragment.TryGetTarget(out var fragment);
                fragment?.HandleModel(this.Notifications, this.Message);
            }
        }
    }

    public class NotificationItemClickListener : Java.Lang.Object, View.IOnClickListener
    {
        private WeakReference<RecyclerView> notificationsRecycler;
        private WeakReference<FragmentActivity> weakMainActivity;

        private Subject<string> ClickSubject = new Subject<string>();

        public NotificationItemClickListener(RecyclerView recycler, FragmentActivity activity)
        {
            this.notificationsRecycler = new WeakReference<RecyclerView>(recycler);
            this.weakMainActivity = new WeakReference<FragmentActivity>(activity);

            this.ClickSubject
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
					weakMainActivity.TryGetTarget(out var mainActivity);
					if (mainActivity != null)
					{
						var notificationId = obj as string;
						var notificationActivityIntent = new Intent(Application.Context, typeof(NotificationActivity));
						notificationActivityIntent.PutExtra("NotificationId", notificationId);
						notificationActivityIntent.PutExtra("Event", true);
						mainActivity.StartActivity(notificationActivityIntent);
					}
                });
        }

        public void OnClick(View v)
        {
            notificationsRecycler.TryGetTarget(out var recycler);
			weakMainActivity.TryGetTarget(out var activity);

            if (recycler != null && activity != null)
            {
                var itemPosition = recycler.GetChildAdapterPosition(v);

                var notificationsAdapter = recycler.GetAdapter() as NotificationsAdapter;

                Notification notification = notificationsAdapter?.GetModel()?.ElementAtOrDefault(itemPosition);
                if (notification != null)
                {
	                this.ClickSubject.OnNext(notification.Id.ToString());
				}
            }
        }

        protected override void Dispose(bool disposing)
        {
            this.ClickSubject?.Dispose();
            base.Dispose(disposing);
        }
    }
}