using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Framework.Helpers;
using Hotel.Droid.Listeners;
using Notification = Framework.Models.Notification;

namespace Hotel.Droid.Fragments
{
	public class EventsFragment : Android.Support.V4.App.Fragment
	{
		private GetEventsTask getNotificationsTask;
		private RecyclerView notificationsRecycler;
		private TextView txtMessage;
		private ProgressBar progressBar;
		private MarginItemDecoration itemDecoration;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_notifications, container, false);
		}

		public void Init()
		{
			this.notificationsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.notifications_recyclerView);
			this.progressBar = this.View.FindViewById<ProgressBar>(Resource.Id.notifications_progressbar_loading);
			this.txtMessage = this.View.FindViewById<TextView>(Resource.Id.notifications_txt_message);

			if (this.notificationsRecycler == null || this.progressBar == null || this.txtMessage == null)
				return;

			this.notificationsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
			this.notificationsRecycler.ClearOnScrollListeners();
			this.notificationsRecycler.AddOnScrollListener(new NotificationsRecyclerScrollListener());

			if (this.itemDecoration != null)
				this.notificationsRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.notificationsRecycler.AddItemDecoration(itemDecoration);

			this.progressBar.Visibility = ViewStates.Visible;
			this.notificationsRecycler.Visibility = ViewStates.Gone;
			this.txtMessage.Visibility = ViewStates.Gone;

			this.getNotificationsTask = new GetEventsTask(this);
			this.getNotificationsTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleModel(List<Notification> notifications, string message)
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
				if (this.notificationsRecycler.GetAdapter() is NotificationsAdapter notificationsAdapter)
				{
					notificationsAdapter.SetModel(notifications);
					notificationsAdapter.SetNotificationItemClickListener(new NotificationItemClickListener(this.notificationsRecycler, this.Activity));
					notificationsAdapter.NotifyDataSetChanged();
				}
				else
				{
					NotificationsAdapter newAdapter = new NotificationsAdapter(notifications);
					newAdapter.SetNotificationItemClickListener(new NotificationItemClickListener(this.notificationsRecycler, this.Activity));
					this.notificationsRecycler.SetAdapter(newAdapter);
					this.notificationsRecycler.GetAdapter().NotifyDataSetChanged();
				}

				this.notificationsRecycler.Visibility = ViewStates.Visible;
				this.txtMessage.Visibility = ViewStates.Gone;
			}
		}

		public void DisposeSubscriptions()
		{
			this.notificationsRecycler?.ClearOnScrollListeners();
			this.notificationsRecycler?.SetLayoutManager(null);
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
						{
							//ImageService.Instance.SetPauseWork(true);
							break;
						}
					case RecyclerView.ScrollStateIdle:
						{
							//ImageService.Instance.SetPauseWork(false);
							break;
						}
				}
			}
		}

		private class GetEventsTask : AsyncTask
		{
			private WeakReference<EventsFragment> notificationsFragment;
			private List<Notification> Notifications;
			private string Message;

			public GetEventsTask(EventsFragment fragment)
			{
				this.notificationsFragment = new WeakReference<EventsFragment>(fragment);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
				Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync(Urls.GetEventsUrl());

				Func<Task> GetModels = async () =>
				{
					HttpResponseMessage resultsResponse = await getModelsTask;
					this.Notifications = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(resultsResponse.Content.ReadAsStringAsync().Result);
				};

				try
				{
					GetModels().Wait();
				}
				catch (Exception ex)
				{
					this.notificationsFragment.TryGetTarget(out EventsFragment notificationsfragment);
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
				this.notificationsFragment.TryGetTarget(out EventsFragment fragment);
				fragment?.HandleModel(this.Notifications, this.Message);
			}
		}
	}
}