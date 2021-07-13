using Android.Runtime;
using System;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Framework.Common;
using Hotel.Droid.Interfaces;
using System.Linq;
using Hotel.Droid.ViewHolders;
using Framework.Helpers;
using System.Threading.Tasks;
using Xamarin.Essentials;
using AndroidX.Core.Content;
using Android.Graphics;
using Hotel.Droid.Helpers;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Adapters
{
	public class HotelShopProductAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private HotelShopProducts HotelShopProducts { get; set; }
		private HotelShopProduct[] CategoryProducts { get; set; }
		private int SelectedCategoryIndex { get; set; }

		public HotelShopProductAdapter(HotelShopProducts hotelShopProducts)
		{
			this.HotelShopProducts = hotelShopProducts;
			this.SelectedCategoryIndex = default;
			SetCategoryProducts();

		}

		public HotelShopProductAdapter()
		{

		}

		public HotelShopProductAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetSelectedCategoryIndex(int selectedCategoryIndex)
		{
			this.SelectedCategoryIndex = selectedCategoryIndex;
			SetCategoryProducts();
		}

		private void SetCategoryProducts()
		{
			this.CategoryProducts = this.HotelShopProducts.ProductCategories.FirstOrDefault(c => c.Index == this.SelectedCategoryIndex)?.Products?.ToArray() ?? Array.Empty<HotelShopProduct>();
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (holder is HotelShopProductViewHolder itemHolder)
			{
				int itemOneIndex = position * 2;
				int itemTwoIndex = itemOneIndex + 1;

				var modelOneItem = itemOneIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemOneIndex] : null;
				var modelTwoItem = itemTwoIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemTwoIndex] : null;

				if (modelOneItem != null)
				{
					itemHolder.ImageViewOne.Tag = modelOneItem.Id.ToString();
					itemHolder.TextViewOne.Text = $"{modelOneItem.Title}\n{modelOneItem.Price} €";

					if (modelOneItem.IsAvailable)
					{
						itemHolder.TextViewOne.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOne.Context, Resource.Color.colorPrimaryDark)));
					}
					else
					{
						itemHolder.TextViewOne.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOne.Context, Resource.Color.colorPrimaryLight)));
					}

					SetImageOne(itemHolder, modelOneItem.Image, modelOneItem.Id, modelOneItem.IsAvailable);
				}

				if (modelTwoItem != null)
				{
					itemHolder.ImageViewTwo.Tag = modelTwoItem.Id.ToString();
					itemHolder.TextViewTwo.Text = $"{modelTwoItem.Title}\n{modelTwoItem.Price} €";

					if (modelTwoItem.IsAvailable)
					{
						itemHolder.TextViewTwo.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewTwo.Context, Resource.Color.colorPrimaryDark)));
					}
					else
					{
						itemHolder.TextViewTwo.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewTwo.Context, Resource.Color.colorPrimaryLight)));
					}

					SetImageTwo(itemHolder, modelTwoItem.Image, modelTwoItem.Id, modelTwoItem.IsAvailable);
				}

			}
		}

		private void SetImageOne(HotelShopProductViewHolder itemHolder, string imageName, string id, bool isAvailable)
		{
			Task.Run(async () =>
			{
				try
				{
					var imagePixelsWidth = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 144);
					var imagePixelsHeight = imagePixelsWidth;

					var drawableOne = await ImageService.Instance
						 .LoadUrl(Urls.GetHotelShopProductImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
						 .DownSample(imagePixelsWidth, imagePixelsHeight)
						 .Retry(Constants.ImageRetryAttempts)
						 .AsBitmapDrawableAsync();

					Bitmap blackAndWhiteBitmap = null;
					if (!isAvailable)
						blackAndWhiteBitmap = UIHelper.CovertBitmapToGrayscale(drawableOne.Bitmap);

					if (itemHolder?.ImageViewOne?.Tag?.ToString() == id)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (isAvailable)
							{
								itemHolder.ImageViewOne.SetImageDrawable(drawableOne);
							}
							else
							{
								itemHolder.ImageViewOne.SetImageBitmap(blackAndWhiteBitmap);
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

		private void SetImageTwo(HotelShopProductViewHolder itemHolder, string imageName, string id, bool isAvailable)
		{
			Task.Run(async () =>
			{
				try
				{
					var imagePixelsWidth = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 144);
					var imagePixelsHeight = imagePixelsWidth;

					var drawableTwo = await ImageService.Instance
						 .LoadUrl(Urls.GetHotelShopProductImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
						 .DownSample(imagePixelsWidth, imagePixelsHeight)
						 .Retry(Constants.ImageRetryAttempts)
						 .AsBitmapDrawableAsync();

					Bitmap blackAndWhiteBitmap = null;
					if (!isAvailable)
						blackAndWhiteBitmap = UIHelper.CovertBitmapToGrayscale(drawableTwo.Bitmap);

					if (itemHolder?.ImageViewTwo?.Tag?.ToString() == id)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (isAvailable)
							{
								itemHolder.ImageViewTwo.SetImageDrawable(drawableTwo);
							}
							else
							{
								itemHolder.ImageViewTwo.SetImageBitmap(blackAndWhiteBitmap);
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

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new HotelShopProductViewHolder(itemView);
		}

		public override int ItemCount
		{
			get
			{
				int? productsCount = this.HotelShopProducts.ProductCategories.FirstOrDefault(c => c.Index == this.SelectedCategoryIndex)?.Products?.Count();
				if (productsCount != null)
					return (int)Math.Ceiling((decimal)(productsCount / 2));
				else
					return 0;
			}
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_hotel_shop_products;
		}

		public void Destroy()
		{

		}
	}
}