using Android.Widget;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using AndroidX.AppCompat.Widget;
using Framework.Common;
using System;
using Hotel.Integrated.Droid.Services;
using Framework.Models;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class SunbedRequestReservableItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView SunbedNumberTextView { get; private set; }
		public AppCompatImageView ImageViewZero { get; private set; }
		public AppCompatImageView ImageViewOne { get; private set; }
		public AppCompatImageView ImageViewTwo { get; private set; }
		public AppCompatImageView ImageViewThree { get; private set; }

		public SunbedRequestReservableItemViewHolder(View itemView) : base(itemView)
		{
			this.SunbedNumberTextView = itemView.FindViewById<TextView>(Resource.Id.sunbed_request_sunbedNumber_textview);
			this.ImageViewZero = itemView.FindViewById<AppCompatImageView>(Resource.Id.sunbed_request_item_imageview_Zero);
			this.ImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.sunbed_request_item_imageview_One);
			this.ImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.sunbed_request_item_imageview_Two);
			this.ImageViewThree = itemView.FindViewById<AppCompatImageView>(Resource.Id.sunbed_request_item_imageview_Three);
		}

		public void BindSubscriptions()
		{
			this.ImageViewZero.Click -= ImageViewZero_Click;
			this.ImageViewOne.Click -= ImageViewOne_Click;
			this.ImageViewTwo.Click -= ImageViewTwo_Click;
			this.ImageViewThree.Click -= ImageViewThree_Click;

			this.ImageViewZero.Click += ImageViewZero_Click;
			this.ImageViewOne.Click += ImageViewOne_Click;
			this.ImageViewTwo.Click += ImageViewTwo_Click;
			this.ImageViewThree.Click += ImageViewThree_Click;
		}

		private void ImageViewZero_Click(object sender, System.EventArgs e)
		{
			AppCompatImageView senderImageView = (AppCompatImageView)sender;

			if (string.IsNullOrEmpty(senderImageView.Tag?.ToString()))
				return;

			Enum.TryParse(senderImageView.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
			string sunbedNumber = this.SunbedNumberTextView.Text;
			ImageView_Click(senderImageView, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Zero);
		}

		private void ImageViewOne_Click(object sender, System.EventArgs e)
		{
			AppCompatImageView senderImageView = (AppCompatImageView)sender;

			if (string.IsNullOrEmpty(senderImageView.Tag?.ToString()))
				return;


			Enum.TryParse(senderImageView.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
			string sunbedNumber = this.SunbedNumberTextView.Text;
			ImageView_Click(senderImageView, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.One);
		}

		private void ImageViewTwo_Click(object sender, System.EventArgs e)
		{
			AppCompatImageView senderImageView = (AppCompatImageView)sender;

			if (string.IsNullOrEmpty(senderImageView.Tag?.ToString()))
				return;

			Enum.TryParse(senderImageView.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
			string sunbedNumber = this.SunbedNumberTextView.Text;
			ImageView_Click(senderImageView, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Two);
		}

		private void ImageViewThree_Click(object sender, System.EventArgs e)
		{
			AppCompatImageView senderImageView = (AppCompatImageView)sender;

			if (string.IsNullOrEmpty(senderImageView.Tag?.ToString()))
				return;

			Enum.TryParse(senderImageView.Tag.ToString(), out Enums.SunbedReservationStatus sunbedStatus);
			string sunbedNumber = this.SunbedNumberTextView.Text;
			ImageView_Click(senderImageView, sunbedStatus, sunbedNumber, Enums.SunbedRequestTimeInterval.Three);
		}

		private void ImageView_Click(AppCompatImageView senderImageView, Enums.SunbedReservationStatus sunbedStatus, string sunbedNumber, Enums.SunbedRequestTimeInterval timeInterval)
		{
			//If the current statu is Reserve make the reservation
			if (sunbedStatus == Enums.SunbedReservationStatus.Reservable)
			{
				if (!ServicesProvider.SunbedRequestBasket.SunbedsResrvationsLimitReached())
				{
					senderImageView.Tag = Enums.SunbedReservationStatus.Selected.ToString();
					senderImageView.SetImageResource(Resource.Drawable.selected);
				
					//Add it to the SundebRequests Basket
				    ServicesProvider.SunbedRequestBasket.AddSunbedRequest(new SunbedRequest { SunbedNumber = sunbedNumber, TimeInterval = timeInterval });
				}
				else
				{
					ServicesProvider.SunbedRequestBasket.AddSunbedRequest(null);
				}
			}
			else if (sunbedStatus == Enums.SunbedReservationStatus.Selected)
			{
				senderImageView.Tag = Enums.SunbedReservationStatus.Reservable.ToString();
				senderImageView.SetImageResource(Resource.Drawable.reserve);

				//Remove it from the Sunbed Requests Basket
				ServicesProvider.SunbedRequestBasket.RemoveSunbedRequest(new SunbedRequest { SunbedNumber = sunbedNumber, TimeInterval = timeInterval });
			}
		}

		public void DisposeSubscriptions()
		{
			this.ImageViewZero.Click -= ImageViewZero_Click;
			this.ImageViewOne.Click -= ImageViewOne_Click;
			this.ImageViewTwo.Click -= ImageViewTwo_Click;
			this.ImageViewThree.Click -= ImageViewThree_Click;
		}
	}
}