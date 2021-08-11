using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Interfaces;
using Hotel.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Framework.Common;
using AndroidX.Core.Content;
using Android.Graphics;

namespace Hotel.Droid.Adapters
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
					string imageName = modelItem.Title.Replace(" ", "");
					SetImage(itemHolder, imageName, modelItem.Id);
				}
				else
				{
					itemHolder.RemoveItemButton.Visibility = ViewStates.Visible;					 
					SetImage(itemHolder, modelItem.Image, modelItem.Id);
					itemHolder.BindSubscriptions();
				}
			}
		}

		private void SetImage(WineRequestBasketOrderItemViewHolder itemHolder, string imageName, string id)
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

					if (itemHolder?.ItemImageView?.Tag?.ToString() == id)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							itemHolder.ItemImageView.SetImageDrawable(drawable);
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