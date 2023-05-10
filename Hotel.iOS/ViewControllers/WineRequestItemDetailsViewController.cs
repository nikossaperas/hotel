using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AVFoundation;
//using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using Microsoft.Maui.ApplicationModel;
using TTGSnackBar;
using UIKit;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class WineRequestItemDetailsViewController : AbstractViewController, IFirebaseRequestEventListener
    {
        public string ProductId { get; set; }
        private BarProduct BarProduct { get; set; }
        private UILabel BasketItemsCountBadgeUILabel { get; set; }
        private ClickRegulator AddToBasketButtonClickRequlator { get; set; }
        private ServiceRequestLimitsChecker ServiceRequestLimitsChecker { get; set; }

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

            var imagePixelsWidth = (int)(UIHelpers.GetPixelsFromPoints((int)UIHelpers.GetScreenWidth()) * 0.4);
            var imagePixelsHeight = 0;

            if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{this.BarProduct.Image}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                this.ProductImageView.Image = UIImage.FromBundle("WineImageLoading");
            else
                this.ProductImageView.Image = null;

            this.OKButtonActivityIndicator.Hidden = true;
            this.OKButtonActivityIndicator.StopAnimating();

            // await ImageService.Instance
            //.LoadUrl(Urls.GetBarProductImageUrl(this.BarProduct.Image, imagePixelsWidth, imagePixelsHeight))
            //.DownSample(imagePixelsWidth, imagePixelsHeight)
            //.Retry(Constants.ImageRetryAttempts)
            //.AsUIImageAsync();

            ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetBarProductImageUrl(this.BarProduct.Image, imagePixelsWidth, imagePixelsHeight)), (image, somestring) =>
            {
                if (image != null)
                    Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{this.BarProduct.Image}_{imagePixelsWidth}_{imagePixelsHeight}"); });

                if (this.ProductImageView.IsDisposedOrNull())
                    return;

                this.ProductImageView.Image = image;
            });
        }

        public override void BindSubscriptions()
        {
            this.AddQuantityButton.TouchUpInside += AddQuantityButton_TouchUpInside;
            this.RemoveQuantityButton.TouchUpInside += RemoveQuantityButton_TouchUpInside;
            this.OKButton.TouchUpInside += OKButton_TouchUpInside;
            this.BasketButton.TouchUpInside += BasketButton_TouchUpInside;

            this.AddToBasketButtonClickRequlator = new ClickRegulator();
            this.ServiceRequestLimitsChecker = new ServiceRequestLimitsChecker();

            base.BindSubscriptions();
        }

        private async void OKButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.AddToBasketButtonClickRequlator.GetAndSet(nameof(OKButton_TouchUpInside)))
                return;

            if (!await ServicesProvider.Account.ValidCheckedInReservation())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.PleaseVerifyYourReservationFirst);
                this.AddToBasketButtonClickRequlator.Reset(nameof(OKButton_TouchUpInside));
                return;
            }
            else if (!await ServicesProvider.Account.IsServiceEnabledForCustomer(Enums.RoomServices.Wine.ToString()))
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.WineServiceNotEnabledText);
                this.AddToBasketButtonClickRequlator.Reset(nameof(OKButton_TouchUpInside));
                return;
            }
            else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.ExpiredReservation);
                this.AddToBasketButtonClickRequlator.Reset(nameof(OKButton_TouchUpInside));
                return;
            }
            else
            {
                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await Task.Run(async () => { await ServicesProvider.FirebaseClient.Authorize(); });

                    if (!UIHelpers.IsViewControllerVisible(this))
                        return;

                    if (ServicesProvider.FirebaseClient.User == null)
                    {
                        ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                        this.AddToBasketButtonClickRequlator.Reset(nameof(OKButton_TouchUpInside));
                        return;
                    }
                }

                bool shouldLimitServiceRequests = await ServiceRequestLimitsChecker?.ShouldLimitServiceRequests(Enums.RoomServices.Wine.ToString());
                if (!shouldLimitServiceRequests)
                {
                    AddToBasket();
                    (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                }
                else
                {
                    this.OKButtonActivityIndicator.Hidden = false;
                    this.OKButtonActivityIndicator.StartAnimating();

                    this.ServiceRequestLimitsChecker.CountRequestedServices(this);
                }
            }
        }

        private void AddToBasket()
        {
            var barBasketProduct = new BarBasketProduct(this.BarProduct);
            barBasketProduct.Quantity = int.Parse(this.QuantityLabel.Text);
            ServicesProvider.WineRequestBasket.AddItemToBasket(barBasketProduct);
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

            this.AddToBasketButtonClickRequlator?.Dispose();
            this.AddToBasketButtonClickRequlator = null;

            this.ServiceRequestLimitsChecker?.Dispose();
            this.ServiceRequestLimitsChecker = null;

            base.DisposeSubscriptions();
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(WineRequestViewController));
            base.Dispose(disposing);
        }

        public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
        {
            if (!UIHelpers.IsViewControllerVisible(this))
                return;

            this.OKButtonActivityIndicator.Hidden = true;
            this.OKButtonActivityIndicator.StopAnimating();

            if (!this.ServiceRequestLimitsChecker.IsServiceRequestLimitReached(serviceModels))
            {
                AddToBasket();
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
            }
            else
            {
                TTGSnackbar messageSnackbar = new TTGSnackbar(iOSConstants.ServiceRequestLimitReached)
                {
                    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                };
                messageSnackbar.Show();

                this.AddToBasketButtonClickRequlator.Reset(nameof(OKButton_TouchUpInside));
            }
        }
    }
}
