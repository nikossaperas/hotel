using Android.Runtime;
using System;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Framework.Common;
using Hotel.Integrated.Droid.Interfaces;
using System.Linq;
using Hotel.Integrated.Droid.ViewHolders;
using Framework.Helpers;
using System.Threading.Tasks;
using Xamarin.Essentials;
using AndroidX.Core.Content;
using Android.Graphics;
using Hotel.Integrated.Droid.Helpers;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class HotelShopProductAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private HotelShopProducts HotelShopProducts { get; set; }
		private HotelShopProduct[] CategoryProducts { get; set; }
		private int SelectedCategoryIndex { get; set; }
		private bool HotelShopEnabled { get; set; }

		public HotelShopProductAdapter(HotelShopProducts hotelShopProducts, bool hotelShopEnabled)
		{
			this.HotelShopProducts = hotelShopProducts;
			this.SelectedCategoryIndex = default;
			this.HotelShopEnabled = hotelShopEnabled;
			SetCategoryProducts();
		}

		public HotelShopProductAdapter()
		{

		}

		public HotelShopProductAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetModel(HotelShopProducts hotelShopProducts)
		{
			this.HotelShopProducts = hotelShopProducts;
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
					itemHolder.TitleTextViewOne.Text = modelOneItem.Title;
					itemHolder.PriceTextViewOne.Text = $"{modelOneItem.Price} €";
					itemHolder.AddToBasketImageViewOne.Visibility = this.HotelShopEnabled ? ViewStates.Visible : ViewStates.Gone;

					if (modelOneItem.IsAvailable)
					{
						itemHolder.TitleTextViewOne.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextViewOne.Context, Resource.Color.colorPrimaryDark)));
					}
					else
					{
						itemHolder.TitleTextViewOne.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextViewOne.Context, Resource.Color.colorPrimaryLight)));
					}

					itemHolder.ImageViewOne.SetImageDrawable(null);
					SetImageOne(itemHolder, modelOneItem.Image, modelOneItem.Id, modelOneItem.IsAvailable);
				}
				else
				{
					itemHolder.ImageViewOne.Tag = null;
					itemHolder.TitleTextViewOne.Text = string.Empty;
					itemHolder.ImageViewOne.SetImageDrawable(null);
					itemHolder.PriceTextViewOne.Text = string.Empty;
					itemHolder.AddToBasketImageViewOne.Visibility = ViewStates.Gone;
				}

				if (modelTwoItem != null)
				{
					itemHolder.ImageViewTwo.Tag = modelTwoItem.Id.ToString();
					itemHolder.TitleTextViewTwo.Text = modelTwoItem.Title;
					itemHolder.PriceTextViewTwo.Text = $"{modelTwoItem.Price} €";
					itemHolder.AddToBasketImageViewTwo.Visibility = this.HotelShopEnabled ? ViewStates.Visible : ViewStates.Gone;

					if (modelTwoItem.IsAvailable)
					{
						itemHolder.TitleTextViewTwo.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextViewTwo.Context, Resource.Color.colorPrimaryDark)));
					}
					else
					{
						itemHolder.TitleTextViewTwo.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TitleTextViewTwo.Context, Resource.Color.colorPrimaryLight)));
					}

					itemHolder.ImageViewTwo.SetImageDrawable(null);
					SetImageTwo(itemHolder, modelTwoItem.Image, modelTwoItem.Id, modelTwoItem.IsAvailable);
				}
				else
				{
					itemHolder.ImageViewTwo.Tag = null;
					itemHolder.TitleTextViewTwo.Text = string.Empty;
					itemHolder.ImageViewTwo.SetImageDrawable(null);
					itemHolder.PriceTextViewTwo.Text = string.Empty;
					itemHolder.AddToBasketImageViewTwo.Visibility = ViewStates.Gone;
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
				{
					var result = productsCount <= 1 ? (int)productsCount : (int)Math.Ceiling((decimal)(productsCount / 2));
					return result;
				}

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