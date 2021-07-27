using Android.Views;
using AndroidX.RecyclerView.Widget;
using AndroidX.AppCompat.Widget;
using FFImageLoading;
using System;
using Microsoft.AppCenter.Crashes;
using Android.Content;
using Hotel.Droid.Helpers;
using Hotel.Droid.Activities;

namespace Hotel.Droid.ViewHolders
{
	public class BarProductViewHolder: RecyclerView.ViewHolder
	{
		public AppCompatImageView ImageViewOne { get; set; }
		public AppCompatImageView ImageViewTwo { get; set; }

		public BarProductViewHolder(View itemView) : base(itemView)
		{
			this.ImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_wine_request_one_imageview);
			this.ImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_wine_request_two_imageview);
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
			GoToWineProductDetailsActivity(imageViewOne?.Tag?.ToString());
		}

		private void ImageViewTwo_Click(object sender, EventArgs e)
		{
			AppCompatImageView imageViewTwo = sender as AppCompatImageView;
    		GoToWineProductDetailsActivity(imageViewTwo?.Tag?.ToString());
		}

		private void GoToWineProductDetailsActivity(string productId)
		{
			var currentActivity = HotelApplication.Instance?.GetCurrentActivity();
			if(currentActivity!=null && !string.IsNullOrEmpty(productId))
			{
				Intent wineRequestItemDetailsActivity = new Intent(currentActivity, typeof(WineRequestItemDetailsActivity));
				wineRequestItemDetailsActivity.PutExtra("BarProductId", productId);
			    currentActivity.StartActivity(wineRequestItemDetailsActivity);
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
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}
	}
}