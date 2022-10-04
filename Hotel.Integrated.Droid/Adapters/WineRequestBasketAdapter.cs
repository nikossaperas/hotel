using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Helpers;
using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Framework.Common;
using Android.Graphics;
using Hotel.Integrated.Droid.Helpers;
using AndroidX.Core.Content;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class WineRequestBasketAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<BarBasketProduct> orderItemModels;
		private bool viewMode;

		public WineRequestBasketAdapter(List<BarBasketProduct> orderItemModels, bool viewMode = false)
		{
			this.orderItemModels = orderItemModels;
			this.viewMode = viewMode;
		}

		public WineRequestBasketAdapter()
		{
		}

		public WineRequestBasketAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetModel(List<BarBasketProduct> orderItemModels)
		{
			this.orderItemModels = orderItemModels;
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			BarBasketProduct modelItem = this.orderItemModels[position];

			if (holder is WineRequestBasketOrderItemViewHolder itemHolder)
			{
				itemHolder.QuantityTextView.Text = $"{modelItem.Quantity} x  ";
				itemHolder.TitleTextView.Text = modelItem.Title;
				itemHolder.PriceTextView.Text = $"{Utils.MoneyDecimalToString(modelItem.Quantity * Utils.MoneyStringToDecimal(modelItem.Price))} €";
				itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;
				itemHolder.RemoveItemButton.Tag = modelItem.Id.ToString();
				itemHolder.ItemImageView.Tag = modelItem.Id.ToString();

				if (this.viewMode)
				{					 
					itemHolder.RemoveItemButton.Visibility = ViewStates.Gone;
					string imageName = Utils.GetImageFileNameFromTitle(modelItem.Title);
					SetImage(itemHolder, imageName, modelItem.Id,true);
				}
				else
				{
					itemHolder.RemoveItemButton.Visibility = ViewStates.Visible;					 
					SetImage(itemHolder, modelItem.Image, modelItem.Id,modelItem.IsAvailable);
					itemHolder.BindSubscriptions();
				}

				if (modelItem.IsAvailable || this.viewMode)
				{
					itemHolder.TitleTextView.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextView.Context, Resource.Color.colorPrimaryDark)));
					itemHolder.TitleTextView.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextView.Context, Resource.Color.colorPrimaryDark)));
				}
				else
				{
					itemHolder.TitleTextView.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextView.Context, Resource.Color.colorPrimaryLight)));
					itemHolder.TitleTextView.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextView.Context, Resource.Color.colorPrimaryLight)));
				}
			}
		}

		private void SetImage(WineRequestBasketOrderItemViewHolder itemHolder, string imageName, string id,bool isAvailable)
		{
			var currentActivity = HotelApplication.Instance?.GetCurrentActivity();
			if (currentActivity == null)
				return;

			//Use the same dimensions as in the item details activity - on the imageView the ScaleType is centerInside.
			var imagePixelsWidth = (int)(currentActivity.Resources.DisplayMetrics.WidthPixels * 0.4);
			var imagePixelsHeight = 0;

			Task.Run(async () =>
			{
				try
				{
					FFImageLoading.Drawables.SelfDisposingBitmapDrawable drawable = await ImageService.Instance
						 .LoadUrl(Urls.GetBarProductImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
						 .DownSample(imagePixelsWidth, imagePixelsHeight)
						 .Retry(Constants.ImageRetryAttempts)
						 .AsBitmapDrawableAsync();

					Bitmap blackAndWhiteBitmap = null;
					if (!isAvailable)
						blackAndWhiteBitmap = UIHelper.CovertBitmapToGrayscale(drawable.Bitmap);

					if (itemHolder?.ItemImageView?.Tag?.ToString() == id)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (isAvailable)
							{
								itemHolder.ItemImageView.SetImageDrawable(drawable);
							}
							else
							{
								itemHolder.ItemImageView.SetImageBitmap(blackAndWhiteBitmap);
							}
						});
					}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as WineRequestBasketOrderItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View orderItemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new WineRequestBasketOrderItemViewHolder(orderItemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_wine_request_order_item;
		}

		public override int ItemCount => this.orderItemModels == null ? 0 : this.orderItemModels.Count;

		public void Destroy()
		{
			this.orderItemModels = null;
		}
	}
}