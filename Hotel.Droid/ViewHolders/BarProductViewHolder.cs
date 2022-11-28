using Android.Views;
using AndroidX.RecyclerView.Widget;
using AndroidX.AppCompat.Widget;
using FFImageLoading;
using System;
using Microsoft.AppCenter.Crashes;
using Android.Content;
using Framework.Models;
using Hotel.Droid.Activities;
using Hotel.Droid.Services;
using System.Linq;
using Android.Widget;

namespace Hotel.Droid.ViewHolders
{
    public class BarProductViewHolder : RecyclerView.ViewHolder
    {
        public AppCompatImageView ImageViewOne { get; set; }
        public AppCompatImageView ImageViewTwo { get; set; }
        public TextView TextViewOne { get; set; }
        public TextView TextViewTwo { get; set; }

        public BarProductViewHolder(View itemView) : base(itemView)
        {
            this.ImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_wine_request_one_imageview);
            this.TextViewOne = itemView.FindViewById<TextView>(Resource.Id.holder_wine_request_one_title_one_textview);
            this.ImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_wine_request_two_imageview);
            this.TextViewTwo = itemView.FindViewById<TextView>(Resource.Id.holder_wine_request_one_title_two_textview);
        }

        public void BindSubscriptions()
        {
            this.ImageViewOne.Click -= ImageViewOne_Click;
            this.ImageViewTwo.Click -= ImageViewTwo_Click;

            this.ImageViewOne.Click += ImageViewOne_Click;
            this.ImageViewTwo.Click += ImageViewTwo_Click;
        }

        private void ImageViewOne_Click(object sender, EventArgs e)
        {
            AppCompatImageView imageViewOne = sender as AppCompatImageView;

            if (!string.IsNullOrEmpty(imageViewOne?.Tag?.ToString()))
            {
                BarProduct barProduct = ServicesProvider.WineRequestBasket.GetMenuModel()?.ProductCategories?.SelectMany(c => c.Products)?.FirstOrDefault(p => p.Id == imageViewOne.Tag.ToString());
                if (barProduct.IsAvailable)
                    GoToWineProductDetailsActivity(imageViewOne.Tag.ToString());
                else
                    ShowItemNotAvailableSnackbar();
            }
        }

        private void ImageViewTwo_Click(object sender, EventArgs e)
        {
            AppCompatImageView imageViewTwo = sender as AppCompatImageView;
            if (!string.IsNullOrEmpty(imageViewTwo?.Tag?.ToString()))
            {
                BarProduct barProduct = ServicesProvider.WineRequestBasket.GetMenuModel()?.ProductCategories?.SelectMany(c => c.Products)?.FirstOrDefault(p => p.Id == imageViewTwo.Tag.ToString());
                if (barProduct.IsAvailable)
                    GoToWineProductDetailsActivity(imageViewTwo.Tag.ToString());
                else
                    ShowItemNotAvailableSnackbar();
            }
        }

        private void GoToWineProductDetailsActivity(string productId)
        {
            var currentActivity = HotelApplication.Instance?.GetCurrentActivity();
            if (currentActivity != null && currentActivity is WineRequestActivity)
            {
                Intent wineRequestItemDetailsActivity = new Intent(currentActivity, typeof(WineRequestItemDetailsActivity));
                wineRequestItemDetailsActivity.PutExtra("BarProductId", productId);
                currentActivity.StartActivity(wineRequestItemDetailsActivity);
            }
        }

        private void ShowItemNotAvailableSnackbar()
        {
            var currentActivity = HotelApplication.Instance?.GetCurrentActivity();
            if (currentActivity != null && currentActivity is WineRequestActivity wineRequestActivity)
            {
                wineRequestActivity.ShowItemNotAvailableSnackbar();
            }
        }

        public void DisposeSubscriptions()
        {
            this.ImageViewOne.Click -= ImageViewOne_Click;
            this.ImageViewTwo.Click -= ImageViewTwo_Click;

            try
            {
                ImageService.Instance.CancelWorkForView(this.ImageViewOne);
                ImageService.Instance.CancelWorkForView(this.ImageViewTwo);

                this.ImageViewOne.Tag = null;
                this.ImageViewTwo.Tag = null;

                this.ImageViewOne.SetImageDrawable(null);
                this.ImageViewTwo.SetImageDrawable(null);
                this.TextViewOne.Text = string.Empty;
                this.TextViewTwo.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}