using System;
using System.Threading.Tasks;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using UIKit;
using Xamarin.Essentials;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
	public partial class WineRequestDetailsItemTableViewCell : AbstractTableViewCell, ISpecialDisposable
	{
		private string ItemId { get; set; }
		public WineRequestDetailsItemTableViewCell (IntPtr handle) : base (handle)
		{
		}

		public void UpdateContent(BarBasketProduct barBasketProduct)
		{
			this.ItemId = barBasketProduct.Id;
			this.ItemQuantityLabel.Text = $"{barBasketProduct.Quantity} x";
			this.ItemPriceLabel.Text = $"{barBasketProduct.Price} €";
			this.ItemTitleLabel.Text = barBasketProduct.Title;

			SetImage(barBasketProduct.Image, barBasketProduct.Id);
		}

		private void SetImage(string image, string id)
        {
            //Use the same dimensions as in the item details activity - on the imageView the ScaleType is Aspectfit.
            var imagePixelsWidth = (int)(UIHelpers.GetPixelsFromPoints((int)UIHelpers.GetScreenWidth()) * 0.4);
            var imagePixelsHeight = 0;

            if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{image}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                this.ItemImageView.Image = UIImage.FromBundle("WineImageLoading");
            else
                this.ItemImageView.Image = null;

            Task.Run(async () =>
            {
                UIImage uiImage = null; //await ImageService.Instance
                         //.LoadUrl(Urls.GetBarProductImageUrl(image, imagePixelsWidth, imagePixelsHeight))
                         //.DownSample(imagePixelsWidth, imagePixelsHeight)
                         //.Retry(Constants.ImageRetryAttempts)
                         //.AsUIImageAsync();

                if (uiImage.CGImage != null)
                    ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{image}_{imagePixelsWidth}_{imagePixelsHeight}");

                if (this.ItemId != id)
                    return;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (this.ItemImageView.IsDisposedOrNull())
                        return;

                    this.ItemImageView.Image = uiImage;
                });
            });
        }

        public void SpecialDispose()
        {
			ItemImageView?.Dispose();
			ItemImageView = null;

			ItemQuantityLabel?.Dispose();
			ItemQuantityLabel = null;

			ItemTitleLabel?.Dispose();
			ItemTitleLabel = null;

			ItemPriceLabel?.Dispose();
			ItemPriceLabel = null;
		}
    }
}
