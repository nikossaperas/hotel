using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using Android.App;
using Android.Content;
using Android.Support.V4.App;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Activities;
using Hotel.Droid.Adapters;
using Framework.Common;
using Framework.Models;

namespace Hotel.Droid.Listeners
{
	public class EventsItemClickListener : Java.Lang.Object, View.IOnClickListener
	{
		private WeakReference<RecyclerView> notificationsRecycler;
		private WeakReference<FragmentActivity> weakFragmentActivity;

		private Subject<string> clickSubject = new Subject<string>();

		public EventsItemClickListener(RecyclerView recycler, FragmentActivity activity)
		{
			this.notificationsRecycler = new WeakReference<RecyclerView>(recycler);
			this.weakFragmentActivity = new WeakReference<FragmentActivity>(activity);

			this.clickSubject
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					weakFragmentActivity.TryGetTarget(out FragmentActivity mainActivity);
					if (mainActivity != null)
					{
						string notificationId = obj as string;
						Intent notificationActivityIntent = new Intent(Application.Context, typeof(EventActivity));
						notificationActivityIntent.PutExtra("NotificationId", notificationId);
						notificationActivityIntent.PutExtra("Event", true);
						mainActivity.StartActivity(notificationActivityIntent);
					}
				});
		}

		public void OnClick(View v)
		{
			notificationsRecycler.TryGetTarget(out RecyclerView recycler);
			weakFragmentActivity.TryGetTarget(out FragmentActivity activity);

			if (recycler != null && activity != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(v);

				EventsAdapter eventsAdapter = recycler.GetAdapter() as EventsAdapter;

				EventItem eventItem = eventsAdapter?.GetModel()?.ElementAtOrDefault(itemPosition);
				if (eventItem != null)
				{
					this.clickSubject.OnNext(eventItem.Id.ToString());
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			this.clickSubject?.Dispose();
			base.Dispose(disposing);
		}
	}
}