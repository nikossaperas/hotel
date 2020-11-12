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
using Notification = Framework.Models.Notification;

namespace Hotel.Droid.Listeners
{
	public class NotificationItemClickListener : Java.Lang.Object, View.IOnClickListener
	{
		private WeakReference<RecyclerView> notificationsRecycler;
		private WeakReference<FragmentActivity> weakMainActivity;

		private Subject<string> clickSubject = new Subject<string>();

		public NotificationItemClickListener(RecyclerView recycler, FragmentActivity activity)
		{
			this.notificationsRecycler = new WeakReference<RecyclerView>(recycler);
			this.weakMainActivity = new WeakReference<FragmentActivity>(activity);

			this.clickSubject
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					weakMainActivity.TryGetTarget(out FragmentActivity mainActivity);
					if (mainActivity != null)
					{
						string notificationId = obj as string;
						Intent notificationActivityIntent = new Intent(Application.Context, typeof(NotificationActivity));
						notificationActivityIntent.PutExtra("NotificationId", notificationId);
						notificationActivityIntent.PutExtra("Event", true);
						mainActivity.StartActivity(notificationActivityIntent);
					}
				});
		}

		public void OnClick(View v)
		{
			notificationsRecycler.TryGetTarget(out RecyclerView recycler);
			weakMainActivity.TryGetTarget(out FragmentActivity activity);

			if (recycler != null && activity != null)
			{
				int itemPosition = recycler.GetChildAdapterPosition(v);

				NotificationsAdapter notificationsAdapter = recycler.GetAdapter() as NotificationsAdapter;

				Notification notification = notificationsAdapter?.GetModel()?.ElementAtOrDefault(itemPosition);
				if (notification != null)
				{
					this.clickSubject.OnNext(notification.Id.ToString());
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