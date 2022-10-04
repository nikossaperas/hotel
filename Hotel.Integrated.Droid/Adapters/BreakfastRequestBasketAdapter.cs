using Android.Graphics;
using Android.Runtime;
using Android.Views;
using AndroidX.Core.Content;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Helpers;
using Framework.Models;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Framework.Common;
using Hotel.Integrated.Droid.Services;
using Newtonsoft.Json;
using System.Linq;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class BreakfastRequestBasketAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<BreakfastMenuItemFlatModel> orderItemModels;
		private bool viewMode;

		public BreakfastRequestBasketAdapter(List<BreakfastMenuItemFlatModel> orderItemModels, bool viewMode = false)
		{
			this.orderItemModels = orderItemModels;
			this.viewMode = viewMode;
		}

		public BreakfastRequestBasketAdapter()
		{
		}

		public BreakfastRequestBasketAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetModel(List<BreakfastMenuItemFlatModel> orderItemModels)
		{
			this.orderItemModels = orderItemModels;
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			BreakfastMenuItemFlatModel modelItem = this.orderItemModels[position];

			if (holder is BreakfastRequestBasketOrderItemViewHolder itemHolder)
			{
				itemHolder.TextViewOrderItemQuantity.Text = $"{modelItem.Quantity} x  ";
				itemHolder.TextViewOrderItemTitle.Text = modelItem.Title;
				itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;
				itemHolder.TextViewRemoveItem.Tag = modelItem.Id.ToString();
				itemHolder.ImageViewItem.Tag = modelItem.Id.ToString();

				if (this.viewMode)
				{
					itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryDark)));
					itemHolder.TextViewRemoveItem.Text = string.Empty;

					string imageName = null;

					string breakfastMenuJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.BreakfastMenu.ToString());
					if (!string.IsNullOrEmpty(breakfastMenuJsonString))
					{
						BreakfastMenu breakfastMenu = JsonConvert.DeserializeObject<BreakfastMenu>(breakfastMenuJsonString);
						BreakfastMenuItemFlatModel cachedModelItem = breakfastMenu.ToBreakfastMenuItemFlatModels().FirstOrDefault(i=>i.Id == modelItem.Id);
						imageName = cachedModelItem?.Image;
					}
					else
					{
						imageName = Utils.GetImageFileNameFromTitle(modelItem.Title);
					}

					SetImage(itemHolder, imageName, modelItem.Id);
				}
				else
				{
					if (modelItem.IsAvailable)
					{
						itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryDark)));
						itemHolder.TextViewRemoveItem.Text = "Remove";
					}
					else
					{
						itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryLight)));
						itemHolder.TextViewRemoveItem.Text = "Remove (Unavailable)";
					}

					SetImage(itemHolder, modelItem.Image, modelItem.Id);
					itemHolder.BindSubscriptions();
				}
			}
		}

		private void SetImage(BreakfastRequestBasketOrderItemViewHolder itemHolder, string imageName, string id)
		{
			Task.Run(async () =>
			{
				try
				{
					//Use the same dimensions as in the category items - on the imageView the ScaleType is centerInside.
					var imagePixelsWidth = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewItem.Context, 132);
					var imagePixelsHeight = imagePixelsWidth;

					FFImageLoading.Drawables.SelfDisposingBitmapDrawable drawable = await ImageService.Instance
						 .LoadUrl(Urls.GetBreakfastImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
						 .DownSample(imagePixelsWidth, imagePixelsHeight)
						 .Retry(Constants.ImageRetryAttempts)
						 .AsBitmapDrawableAsync();

					if (itemHolder?.ImageViewItem?.Tag?.ToString() == id)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							itemHolder.ImageViewItem.SetImageDrawable(drawable);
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
			(holder as BreakfastRequestBasketOrderItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View orderItemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new BreakfastRequestBasketOrderItemViewHolder(orderItemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_breakfast_request_order_item;
		}

		public override int ItemCount => this.orderItemModels == null ? 0 : this.orderItemModels.Count;

		public void Destroy()
		{
			this.orderItemModels = null;
		}
	}
}