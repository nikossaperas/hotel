using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Runtime;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Framework.Common;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.ViewHolders
{
	public class NotificationViewHolder: RecyclerView.ViewHolder
	{
		public AppCompatImageView Image { get; private set; }
		public TextView Title { get; set; }
		
		private NotificationItemClickListener NotificationItemClickListener;
		private IDisposable clickObservable;

		public NotificationViewHolder(View itemView) : base(itemView)
		{
			Image = itemView.FindViewById<AppCompatImageView>(Resource.Id.notification_imageView_thumb);
			Title = itemView.FindViewById<TextView>(Resource.Id.textview_notification_title);			
		}

		public NotificationViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetNotificationItemClickListener(NotificationItemClickListener notificationItemClickListener)
		{
			this.NotificationItemClickListener = notificationItemClickListener;
		}

		public void BindSubscriptions()
		{
            this.clickObservable?.Dispose();
            this.clickObservable = Observable.FromEventPattern(
				handler => base.ItemView.Click += handler,
				handler => base.ItemView.Click -= handler)
                        .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                        .SelectMany(x => x.Take(1))
                        .SubscribeOn(TaskPoolScheduler.Default)
                        .ObserveOn(SynchronizationContext.Current)
				        .Subscribe(onNext: (obj) => {
					        this.NotificationItemClickListener?.OnClick(obj.Sender as View);
				        });
		}

		public void DisposeSubscriptions()
		{
			this.clickObservable?.Dispose();
			this.NotificationItemClickListener = null;
            try
            {
                ImageService.Instance.CancelWorkForView(this.Image);
                this.Image.SetImageDrawable(null);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
	}
}