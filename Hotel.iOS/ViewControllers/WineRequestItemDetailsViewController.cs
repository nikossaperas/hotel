using System;
using System.Linq;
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
    public partial class WineRequestItemDetailsViewController : AbstractViewController
    {
        public string ProductId { get; set; }
        private BarProduct BarProduct { get; set; }
        private UILabel BasketItemsCountBadgeUILabel { get; set; }

        public WineRequestItemDetailsViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            //Set the Basket Button
            this.BasketButton.ImageEdgeInsets = new UIEdgeInsets(11, 11, 11, 11);
            this.BasketButton.Layer.CornerRadius = this.BasketButton.Frame.Size.Height / 2;
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = string.Empty;
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();

            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        private void InitFlow()
        {
            if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            this.BarProduct = ServicesProvider.WineRequestBasket.GetMenuModel()?.ProductCategories?.SelectMany(c => c.Products)?.FirstOrDefault(p => p.Id == this.ProductId);

            if (this.BarProduct == null)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            //Set the Basket Count Label            
            this.BasketItemsCountBadgeUILabel = new UILabel() { Frame = new CoreGraphics.CGRect(44, 0, 22, 22) };
            this.BasketItemsCountBadgeUILabel.BackgroundColor = UIColor.Red;
            this.BasketItemsCountBadgeUILabel.Layer.MasksToBounds = true;
            this.BasketItemsCountBadgeUILabel.Layer.CornerRadius = 11;
            this.BasketItemsCountBadgeUILabel.TextAlignment = UITextAlignment.Center;
            this.BasketItemsCountBadgeUILabel.TextColor = UIColor.White;

            this.BasketButton.AddSubview(this.BasketItemsCountBadgeUILabel);
            this.BasketButton.BringSubviewToFront(this.BasketItemsCountBadgeUILabel);


            var basketItems = ServicesProvider.WineRequestBasket.GetBasketCount();
            if (basketItems == default)
                this.BasketButton.Hidden = true;
            else
            {
                this.BasketButton.Hidden = false;
                this.BasketItemsCountBadgeUILabel.Text = basketItems.ToString();
            }

            this.ProductTitleLabel.Text = this.BarProduct.Title;
            this.ProductDescriptionLabel.Text = string.Empty;
            this.ProductPriceLabel.Text = $"{this.BarProduct.Price} €";

            int itemQuantity = ServicesProvider.WineRequestBasket.GetBasketItemQuantity(this.ProductId);
            this.QuantityLabel.Text = itemQuantity == default ? "1" : itemQuantity.ToString();

            var imagePixelsWidth = UIHelpers.GetPixelsFromPoints((int)this.ProductImageView.Frame.Size.Width);
            var imagePixelsHeight = UIHelpers.GetPixelsFromPoints((int)this.ProductImageView.Frame.Size.Height);

            if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{this.BarProduct.Image}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                this.ProductImageView.Image = UIImage.FromBundle("WineImageLoading");
            else
                this.ProductImageView.Image = null;

            Task.Run(async () =>
            {

                UIImage uiImage = await ImageService.Instance
                         .LoadUrl(Urls.GetBarProductImageUrl(this.BarProduct.Image, imagePixelsWidth, imagePixelsHeight))
                         .DownSample(imagePixelsWidth, imagePixelsHeight)
                         .Retry(Constants.ImageRetryAttempts)
                         .AsUIImageAsync();

                if (uiImage.CGImage != null)
                    ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{this.BarProduct.Image}_{imagePixelsWidth}_{imagePixelsHeight}");

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (this.ProductImageView.IsDisposedOrNull())
                        return;

                    this.ProductImageView.Image = uiImage;
                });
            });
        }

        public override void BindSubscriptions()
        {
            this.AddQuantityButton.TouchUpInside += AddQuantityButton_TouchUpInside;
            this.RemoveQuantityButton.TouchUpInside += RemoveQuantityButton_TouchUpInside;
            this.OKButton.TouchUpInside += OKButton_TouchUpInside;
            this.BasketButton.TouchUpInside += BasketButton_TouchUpInside;

            base.BindSubscriptions();
        }

        private async void OKButton_TouchUpInside(object sender, EventArgs e)
        {
            if (!await ServicesProvider.Account.ValidReservation())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.PleaseVerifyYourReservationFirst);
            }
            else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.ExpiredReservation);
            }
            else
            {
                var barBasketProduct = new BarBasketProduct(this.BarProduct);
                barBasketProduct.Quantity = int.Parse(this.QuantityLabel.Text);
                ServicesProvider.WineRequestBasket.AddItemToBasket(barBasketProduct);
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
            }
        }

        private void BasketButton_TouchUpInside(object sender, EventArgs e)
        {
            //Goto WineRequestBasketViewController
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.WineRequestBasketViewController.ToString());
            (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
        }

        private void RemoveQuantityButton_TouchUpInside(object sender, EventArgs e)
        {
            var newQuantity = int.Parse(this.QuantityLabel.Text) - 1;
            if (newQuantity <= 0)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
            else
                this.QuantityLabel.Text = newQuantity.ToString();
        }

        private void AddQuantityButton_TouchUpInside(object sender, EventArgs e)
        {
            var newQuantity = int.Parse(this.QuantityLabel.Text) + 1;
            this.QuantityLabel.Text = newQuantity.ToString();
        }

        public override void DisposeSubscriptions()
        {
            this.AddQuantityButton.TouchUpInside -= AddQuantityButton_TouchUpInside;
            this.RemoveQuantityButton.TouchUpInside -= RemoveQuantityButton_TouchUpInside;
            this.OKButton.TouchUpInside -= OKButton_TouchUpInside;
            this.BasketButton.TouchUpInside -= BasketButton_TouchUpInside;

            this.BasketItemsCountBadgeUILabel?.RemoveFromSuperview();
            this.BasketItemsCountBadgeUILabel?.Dispose();
            this.BasketItemsCountBadgeUILabel = null;

            base.DisposeSubscriptions();
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(WineRequestViewController));
            base.Dispose(disposing);
        }
    }
}
