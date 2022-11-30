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
using Android.Graphics;
using Hotel.Droid.Helpers;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using AndroidX.Core.Content;
using Hotel.Droid.Services;

namespace Hotel.Droid.Adapters
{
    public class BarProductsAdapter : RecyclerView.Adapter, IHotelAdapter
    {
        private BarProducts BarProducts { get; set; }
        private BarProduct[] CategoryProducts { get; set; }
        private int SelectedCategoryIndex { get; set; }

        public BarProductsAdapter(BarProducts barProducts)
        {
            this.BarProducts = barProducts;
            this.SelectedCategoryIndex = default;
            SetCategoryProducts();
        }

        public BarProductsAdapter()
        {

        }

        public BarProductsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {

        }

        public void SetModel(BarProducts barProducts)
        {
            this.BarProducts = barProducts;
        }

        public void SetSelectedCategoryIndex(int selectedCategoryIndex)
        {
            this.SelectedCategoryIndex = selectedCategoryIndex;
            SetCategoryProducts();
        }

        private void SetCategoryProducts()
        {
            this.CategoryProducts = this.BarProducts.ProductCategories.FirstOrDefault(c => c.Index == this.SelectedCategoryIndex)?.Products?.ToArray() ?? Array.Empty<BarProduct>();
        }

        public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
        {
            if (holder is BarProductViewHolder itemHolder)
            {
                int itemOneIndex = position * 2;
                int itemTwoIndex = itemOneIndex + 1;

                var modelOneItem = itemOneIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemOneIndex] : null;
                var modelTwoItem = itemTwoIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemTwoIndex] : null;

                if (modelOneItem != null)
                {
                    itemHolder.ImageViewOne.Tag = modelOneItem.Id.ToString();

                    var imagePixelsWidth = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 72);
                    var imagePixelsHeight = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 144);

                    if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{modelOneItem.Image}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                        itemHolder.ImageViewOne.SetImageDrawable(ContextCompat.GetDrawable(itemHolder.ImageViewOne.Context, Resource.Drawable.wine_image_loading));
                    else
                        itemHolder.ImageViewOne.SetImageDrawable(null);

                    SetImageOne(itemHolder, modelOneItem.Image, modelOneItem.Id, modelOneItem.IsAvailable);
                    SetTitleOne(itemHolder, modelOneItem.Title);
                }
                else
                {
                    itemHolder.ImageViewOne.Tag = null;
                    itemHolder.ImageViewOne.SetImageDrawable(null);
                    itemHolder.TextViewOne.Text = string.Empty;
                }

                if (modelTwoItem != null)
                {
                    itemHolder.ImageViewTwo.Tag = modelTwoItem.Id.ToString();

                    var imagePixelsWidth = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 72);
                    var imagePixelsHeight = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 144);

                    if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{modelTwoItem.Image}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                        itemHolder.ImageViewTwo.SetImageDrawable(ContextCompat.GetDrawable(itemHolder.ImageViewTwo.Context, Resource.Drawable.wine_image_loading));
                    else
                        itemHolder.ImageViewTwo.SetImageDrawable(null);

                    SetImageTwo(itemHolder, modelTwoItem.Image, modelTwoItem.Id, modelTwoItem.IsAvailable);
                    SetTitleTwo(itemHolder, modelTwoItem.Title);
                }
                else
                {
                    itemHolder.ImageViewTwo.Tag = null;
                    itemHolder.ImageViewTwo.SetImageDrawable(null);
                    itemHolder.TextViewTwo.Text = string.Empty;
                }

                itemHolder.BindSubscriptions();
            }
        }

        private void SetImageOne(BarProductViewHolder itemHolder, string imageName, string id, bool isAvailable)
        {
            Task.Run(async () =>
            {
                try
                {
                    //Use the width used in the WineRequestItemDetailsActivity
                    var imagePixelsWidth = (int)(itemHolder.ImageViewOne.Context.Resources.DisplayMetrics.WidthPixels * 0.4);
                    var imagePixelsHeight = 0;

                    var drawableOne = await ImageService.Instance
                         .LoadUrl(Urls.GetBarProductImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
                         .DownSample(imagePixelsWidth, imagePixelsHeight)
                         .Retry(Constants.ImageRetryAttempts)
                         .AsBitmapDrawableAsync();

                    if (drawableOne != null)
                        ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{imageName}_{imagePixelsWidth}_{imagePixelsHeight}");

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

        private void SetTitleOne(BarProductViewHolder itemHolder, string title)
        {
            string displayTitle = title?.Trim() ?? string.Empty;
            if (displayTitle.Contains(" "))
                displayTitle = displayTitle.Remove(displayTitle.IndexOf(' ')) + "\n" + displayTitle.Substring(displayTitle.IndexOf(' ') + 1);

            itemHolder.TextViewOne.Text = displayTitle;
        }

        private void SetImageTwo(BarProductViewHolder itemHolder, string imageName, string id, bool isAvailable)
        {
            Task.Run(async () =>
            {
                try
                {
                    //Use the width used in the WineRequestItemDetailsActivity
                    var imagePixelsWidth = (int)(itemHolder.ImageViewOne.Context.Resources.DisplayMetrics.WidthPixels * 0.4);
                    var imagePixelsHeight = 0;

                    var drawableTwo = await ImageService.Instance
                         .LoadUrl(Urls.GetBarProductImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
                         .DownSample(imagePixelsWidth, imagePixelsHeight)
                         .Retry(Constants.ImageRetryAttempts)
                         .AsBitmapDrawableAsync();

                    if (drawableTwo != null)
                        ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{imageName}_{imagePixelsWidth}_{imagePixelsHeight}");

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

        private void SetTitleTwo(BarProductViewHolder itemHolder, string title)
        {
            string displayTitle = title?.Trim() ?? string.Empty;
            if (displayTitle.Contains(" "))
                displayTitle = displayTitle.Remove(displayTitle.IndexOf(' ')) + "\n" + displayTitle.Substring(displayTitle.IndexOf(' ') + 1);

            itemHolder.TextViewTwo.Text = displayTitle;
        }

        public override int ItemCount
        {
            get
            {
                int? productsCount = this.BarProducts.ProductCategories.FirstOrDefault(c => c.Index == this.SelectedCategoryIndex)?.Products?.Count();
                if (productsCount != null)
                {
                    var result = productsCount <= 1 ? (int)productsCount : (int)Math.Ceiling((decimal)(productsCount / 2.0));
                    return result;
                }
                else
                    return 0;
            }
        }

        public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
        {
            View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
            return new BarProductViewHolder(itemView);
        }

        public override void OnViewRecycled(Java.Lang.Object holder)
        {
            (holder as BarProductViewHolder)?.DisposeSubscriptions();
            base.OnViewRecycled(holder);
        }

        public override int GetItemViewType(int position)
        {
            return Resource.Layout.holder_wine_request_products;
        }

        public void Destroy()
        {

        }
    }
}