using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Hotel.Integrated.Droid.Listeners;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class NotificationViewHolder: RecyclerView.ViewHolder
	{
		public AppCompatImageView Image { get; private set; }
		public TextView Title { get; set; }
		
		private EventsItemClickListener EventsItemClickListener;
	

		public NotificationViewHolder(View itemView) : base(itemView)
		{
			Image = itemView.FindViewById<AppCompatImageView>(Resource.Id.notification_imageView_thumb);
			Title = itemView.FindViewById<TextView>(Resource.Id.textview_notification_title);			
		}

		public NotificationViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetNotificationItemClickListener(EventsItemClickListener eventsItemClickListener)
		{
			this.EventsItemClickListener = eventsItemClickListener;
		}

		public void BindSubscriptions()
		{
			base.ItemView.Click -= ItemView_Click;
			base.ItemView.Click += ItemView_Click;
		}

		private void ItemView_Click(object sender, EventArgs e)
		{
			this.EventsItemClickListener?.OnClick(sender as View);
		}

		public void DisposeSubscriptions()
		{
			base.ItemView.Click -= ItemView_Click;
			this.EventsItemClickListener = null;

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