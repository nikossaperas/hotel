using System;
using System.Linq;
using System.Threading.Tasks;
//using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using Microsoft.Maui.ApplicationModel;
using UIKit;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class WineRequestBasketOrderItemTableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
        private string OrderItemId { get; set; }
        public WineRequestBasketOrderItemTableViewCell(IntPtr handle) : base(handle)
        {

        }

        public override void BindSubscriptions()
        {
            this.OrderItemRemoveButton.TouchUpInside += OrderItemRemoveButton_TouchUpInside;
            base.BindSubscriptions();
        }

        private void OrderItemRemoveButton_TouchUpInside(object sender, EventArgs e)
        {
            var basketItemIndex = (sender as UIButton)?.Tag;
            var basketItem = ServicesProvider.MealRequestBasket.GetBasketItems().ElementAtOrDefault((int)basketItemIndex);
            if (basketItem != null)
            {
                ServicesProvider.WineRequestBasket.RemoveItemFromBasket(basketItem.Id);
            }
        }

        public void UpdateContent(BarBasketProduct barBasketProduct, bool viewMode = false)
        {
            this.OrderItemId = barBasketProduct.Id;
            this.OrderItemQuantityLabel.Text = $"{barBasketProduct.Quantity} x";
            this.OrderItemPriceLabel.Text = $"{barBasketProduct.Price} €";
            this.OrderItemTitleLabel.Text = barBasketProduct.Title;

            this.OrderItemRemoveButton.Hidden = viewMode;

            this.OrderItemRemoveButton.Tag = ServicesProvider.WineRequestBasket.GetBasketItems().FindIndex(i => i.Id == barBasketProduct.Id);

            if (barBasketProduct.IsAvailable)
                this.OrderItemTitleLabel.TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
            else
                this.OrderItemTitleLabel.TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));

            SetImage(barBasketProduct.Image, barBasketProduct.Id, barBasketProduct.IsAvailable);
        }

        private void SetImage(string image, string id, bool isAvailable)
        {
            //Use the same dimensions as in the item details activity - on the imageView the ScaleType is Aspectfit.
            var imagePixelsWidth = (int)(UIHelpers.GetPixelsFromPoints((int)UIHelpers.GetScreenWidth()) * 0.4);
            var imagePixelsHeight = 0;

            if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{image}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                this.OrderItemImageView.Image = UIImage.FromBundle("WineImageLoading");
            else
                this.OrderItemImageView.Image = null;


            //await ImageService.Instance
            //.LoadUrl(Urls.GetBarProductImageUrl(image, imagePixelsWidth, imagePixelsHeight))
            //.DownSample(imagePixelsWidth, imagePixelsHeight)
            //.Retry(Constants.ImageRetryAttempts)
            //.AsUIImageAsync();

            ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetBarProductImageUrl(image, imagePixelsWidth, imagePixelsHeight)), (image, somestring) =>
            {
                if (image != null)
                    Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{image}_{imagePixelsWidth}_{imagePixelsHeight}"); });

                if (!isAvailable)
                {
                    Task.Run(() =>
                    {
                        image = image.Grayscale();

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (this.OrderItemId != id)
                                return;

                            if (this.OrderItemImageView.IsDisposedOrNull())
                                return;

                            this.OrderItemImageView.Image = image;
                        });
                    });
                }
                else
                {
                    if (this.OrderItemId != id)
                        return;

                    if (this.OrderItemImageView.IsDisposedOrNull())
                        return;

                    this.OrderItemImageView.Image = image;
                }
            });
        }

        public override void DisposeSubscriptions()
        {
            this.OrderItemRemoveButton.TouchUpInside -= OrderItemRemoveButton_TouchUpInside;
            base.DisposeSubscriptions();
        }

        public void SpecialDispose()
        {
            OrderItemImageView?.Dispose();
            OrderItemImageView = null;

            OrderItemPriceLabel?.Dispose();
            OrderItemPriceLabel = null;

            OrderItemRemoveButton?.Dispose();
            OrderItemRemoveButton = null;

            OrderItemQuantityLabel?.Dispose();
            OrderItemQuantityLabel = null;

            OrderItemTitleLabel?.Dispose();
            OrderItemTitleLabel = null;
        }
    }
}
