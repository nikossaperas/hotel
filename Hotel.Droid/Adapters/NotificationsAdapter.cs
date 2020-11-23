using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Helpers;
using Hotel.Droid.Listeners;
using Hotel.Droid.Services;
using Hotel.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;
using Notification = Framework.Models.Notification;

namespace Hotel.Droid.Adapters
{
    public class NotificationsAdapter : RecyclerView.Adapter
    {
        private List<Notification> Notifications;
        private NotificationItemClickListener NotificationItemClickListener;

        public NotificationsAdapter(List<Notification> notifications)
        {
            this.Notifications = notifications;

        }

        public NotificationsAdapter()
        {

        }

        public NotificationsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }

        public void SetModel(List<Notification> notifications)
        {
            this.Notifications = notifications;
        }

        public List<Notification> GetModel()
        {
            return this.Notifications;
        }

        public void SetNotificationItemClickListener(NotificationItemClickListener notificationItemClickListener)
        {
            this.NotificationItemClickListener = notificationItemClickListener;
        }

        public override int ItemCount => this.Notifications.Count;

        public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
        {
            Notification notification = this.Notifications[position];


            if (holder is NotificationViewHolder notificationHolder)
            {
                notificationHolder.SetNotificationItemClickListener(this.NotificationItemClickListener);
                notificationHolder.BindSubscriptions();

                Task.Run(async () =>
                {
                    try
                    {
                        await ImageService.Instance
                            .LoadUrl(Urls.GetNotificationImageUrl(notification.ImageName))
                            .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Norifiacation.ToString(), notification.ImageName); })
                            .Retry(3)
                            .CacheKey(notification.ImageName)
                            .FadeAnimation(true)
                            .IntoAsync(notificationHolder.Image);
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }
                });
                notificationHolder.Title.Text = notification.Title;
            }
        }

        public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
        {
            View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
            return new NotificationViewHolder(itemView);
        }

        public override int GetItemViewType(int position)
        {
            return Resource.Layout.holder_notification;
        }

        public override void OnViewRecycled(Java.Lang.Object holder)
        {
            if (holder is NotificationViewHolder notificationHolder)
            {
                notificationHolder.Image.SetImageDrawable(null);
                notificationHolder.DisposeSubscriptions();
            }

            base.OnViewRecycled(holder);
        }

        protected override void Dispose(bool disposing)
        {
            this.Notifications = null;
            this.NotificationItemClickListener = null;
            base.Dispose(disposing);
        }
    }
}