using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Listeners;
using Hotel.Droid.Services;
using Hotel.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Adapters
{
    public class EventsAdapter : RecyclerView.Adapter
    {
        private List<EventItem> Notifications;
        private EventsItemClickListener EventsItemClickListener;

        public EventsAdapter(List<EventItem> notifications)
        {
            this.Notifications = notifications;

        }

        public EventsAdapter()
        {

        }

        public EventsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }

        public void SetModel(List<EventItem> notifications)
        {
            this.Notifications = notifications;
        }

        public List<EventItem> GetModel()
        {
            return this.Notifications;
        }

        public void SetNotificationItemClickListener(EventsItemClickListener eventsItemClickListener)
        {
            this.EventsItemClickListener = eventsItemClickListener;
        }

        public override int ItemCount => this.Notifications?.Count??0;

        public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
        {
            EventItem eventItem = this.Notifications[position];


            if (holder is NotificationViewHolder notificationHolder)
            {
                notificationHolder.SetNotificationItemClickListener(this.EventsItemClickListener);
                notificationHolder.BindSubscriptions();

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
                            .IntoAsync(notificationHolder.Image);
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }
                });
                notificationHolder.Title.Text = eventItem.Title;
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
            this.EventsItemClickListener = null;
            base.Dispose(disposing);
        }
    }
}