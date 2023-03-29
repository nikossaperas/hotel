using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Hotel.Droid.Activities;
using Framework.Models;

namespace Hotel.Droid.ViewHolders
{
    public class InfoItemViewHolder : RecyclerView.ViewHolder
    {
        public AppCompatImageView Image { get; private set; }
        public AppCompatImageView ImageLoading { get; private set; }
        public TextView Title { get; set; }
        public TextView DescriptionText { get; set; }
        public TextView More { get; set; }
        public AppCompatImageView Share { get; set; }

        private InfoTypeActivity.InfoItemClickListener InfoItemClickListener;
        private InfoTypeActivity.InfoItemShareClickListener InfoItemShareClickListener;

        public InfoItemViewHolder(View itemView) : base(itemView)
        {
            Image = itemView.FindViewById<AppCompatImageView>(Resource.Id.info_item_imageView);
            ImageLoading = itemView.FindViewById<AppCompatImageView>(Resource.Id.info_item_imageView_loading);
            Title = itemView.FindViewById<TextView>(Resource.Id.info_item_title_textView);
            DescriptionText = itemView.FindViewById<TextView>(Resource.Id.info_item_text_textView);
            More = itemView.FindViewById<TextView>(Resource.Id.textview_info_item_more);
            Share = itemView.FindViewById<AppCompatImageView>(Resource.Id.info_item_imageView_share);
        }

        public InfoItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {

        }

        public void SetListeners(InfoTypeActivity.InfoItemClickListener infoItemClickListener, InfoTypeActivity.InfoItemShareClickListener infoItemShareClickListener)
        {
            this.InfoItemClickListener = infoItemClickListener;
            this.InfoItemShareClickListener = infoItemShareClickListener;
        }

        public void SetView(InformationItem infoItem)
        {
            if (string.IsNullOrEmpty(infoItem.MoreUrl))
                this.More.Visibility = ViewStates.Gone;
            else
                this.More.Visibility = ViewStates.Visible;
        }

        public void BindSubscriptions()
        {
            this.More.Click -= More_Click;
            this.More.Click += More_Click;

            this.Share.Click -= Share_Click;
            this.Share.Click += Share_Click;
        }

        private void Share_Click(object sender, EventArgs e)
        {
            this.InfoItemShareClickListener?.OnClick(sender as View);
        }

        private void More_Click(object sender, EventArgs e)
        {
            this.InfoItemClickListener?.OnClick(sender as View);
        }

        public void DisposeSubscriptions()
        {
            this.More.Click -= More_Click;
            this.Share.Click -= Share_Click;

            this.InfoItemClickListener = null;
            this.InfoItemShareClickListener = null;

            try
            {
                ImageService.Instance.CancelWorkForView(this.Image);
                this.Image.SetImageDrawable(null);
                this.ImageLoading.SetImageDrawable(null);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}

