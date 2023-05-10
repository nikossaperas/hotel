using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CoreGraphics;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.CustomViews;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;
using ObjCRuntime;
//using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using static Hotel.iOS.Helpers.NativeDisposer;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS
{
    public partial class WineRequestViewController : AbstractViewController
    {
        private CancellationTokenSource GetBarProductsCTS { get; set; }
        private int? SelectedCategoryIndex { get; set; }
        private HotelBarConfiguration HotelBarConfiguration { get; set; }
        private UILabel BasketItemsCountBadgeUILabel { get; set; }
        public NSIndexPath WineRequestCollectionViewSelectedIndex { get; set; }

        public WineRequestViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            var navigationBarHeight = this.NavigationController.NavigationBar.Frame.Size.Height;
            float statusBarHeight = (float)UIApplication.SharedApplication.StatusBarFrame.Height;

            this.BarmanTopLayoutConstraint.Constant = navigationBarHeight + statusBarHeight;

            var barLineBottomAdditionalHeight = (navigationBarHeight + statusBarHeight) * 0.44; //(1-0.56 = 0.44)
            this.BarLineBottomLayoutConstraint.Constant = (float)barLineBottomAdditionalHeight;

            var barLineTopAdditionalHeight = (navigationBarHeight + statusBarHeight) * 0.76; //(1-0.24 = 0.76)
            this.BarLineTopLayoutConstraint.Constant = (float)barLineTopAdditionalHeight;

            var barmanChatBubbleAdditionalHeight = (navigationBarHeight + statusBarHeight) * 0.84; //(1-0.16 = 0.84)
            this.BarmanChatBubbleBottomLayoutConstraint.Constant = (float)barmanChatBubbleAdditionalHeight;

            this.BarmanChatBubbleImageView.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());

            //Set the Basket Button
            this.BasketButton.ImageEdgeInsets = new UIEdgeInsets(11, 11, 11, 11);
            this.BasketButton.Layer.CornerRadius = this.BasketButton.Frame.Size.Height / 2;

            //Collection View
            this.WinesCollectionView.RegisterClassForCell(typeof(BarProductsCollectionViewCell), new NSString("BarProductsCellId"));
            this.WinesCollectionView.CollectionViewLayout = new WinesCollectionViewLayout(this.WinesCollectionView);
            this.WinesCollectionView.CollectionViewLayout.RegisterClassForDecorationView(typeof(WinesCollectionDecorationView), new NSString("WinesCollectionDecorationView"));
            this.WinesCollectionView.Delegate = new WinesCollectionViewDelegate();
            this.WinesCollectionView.PagingEnabled = true;
            this.WinesCollectionView.ClipsToBounds = true;
            this.WinesCollectionView.ScrollEnabled = true;

            this.WineRequestCollectionViewSelectedIndex = NSIndexPath.FromRowSection(default, default);
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Wine Request";
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            this.WineRequestCollectionViewSelectedIndex = this.WinesCollectionView?.IndexPathsForVisibleItems?.FirstOrDefault();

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
            this.WineRequestCollectionViewSelectedIndex = this.WinesCollectionView?.IndexPathsForVisibleItems?.FirstOrDefault();

            DisposeSubscriptions();
            base.DeActivated();
        }

        private void InitFlow()
        {
            if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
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

            //Check the Cache first for the Hotelconfiguration object - if not exists show error and return
            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    //Show Snackbar!
                    TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                    {
                        Duration = TimeSpan.FromSeconds(Framework.Common.Constants.AlertShowDurationSecondsShort),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    messageSnackBar.Show();
                });
                return;
            }
            else
            {
                this.HotelBarConfiguration = (JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString)).HotelBarConfiguration.Clone();
            }

            var currentLocalTime = iOSUtils.GetCurrentLocalDateTime();
            var barOpeningTime = currentLocalTime.Date.AddHours(this.HotelBarConfiguration.BarOpeningHour).AddMinutes(this.HotelBarConfiguration.BarOpeningMinutes);
            var barClosingTime = currentLocalTime.Date.AddDays(1).AddHours(this.HotelBarConfiguration.BarClosingHour).AddMinutes(this.HotelBarConfiguration.BarClosingMinutes);

            //TODO: revert this!
            //if (!(currentLocalTime >= barOpeningTime && currentLocalTime < barClosingTime))
            //{
            //	ShowBarmanDialog($"Hello! The Bar is open from {this.HotelBarConfiguration.BarOpeningHour.ToString("00")}:{this.HotelBarConfiguration.BarOpeningMinutes.ToString("00")} unntil {this.HotelBarConfiguration.BarClosingHour.ToString("00")}:{this.HotelBarConfiguration.BarClosingMinutes.ToString("00")}.");
            //	this.SelectedCategoryIndex = null;
            //	ShowBasket();
            //	return;
            //}

            var barProductsMenu = ServicesProvider.WineRequestBasket.GetMenuModel();
            if (barProductsMenu == null)
            {
                this.WinesCollectionView.Hidden = true;
                ShowBarmanDialog("Welcome!\nGetting you our menu!");

                _ = Task.Run(async () =>
                {

                    this.GetBarProductsCTS = new CancellationTokenSource();
                    string barProductsJsonString = await iOSUtils.GetJson(Urls.GetBarProductsUrl(), this.GetBarProductsCTS.Token, null);

                    if (!string.IsNullOrEmpty(barProductsJsonString))
                    {
                        ServicesProvider.WineRequestBasket.SetMenuModel(JsonConvert.DeserializeObject<BarProducts>(barProductsJsonString));
                        this.SelectedCategoryIndex = default(int);
                    }
                    else
                        this.SelectedCategoryIndex = null;


                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;

                        ShowCategoryProducts();

                        if (this.SelectedCategoryIndex != null)
                            SetSelectedCategoryButton((int)this.SelectedCategoryIndex);

                        ShowBasket();
                    });
                });
            }
            else
            {
                this.SelectedCategoryIndex = this.SelectedCategoryIndex ?? default(int);

                ShowCategoryProducts();

                if (this.SelectedCategoryIndex != null)
                    SetSelectedCategoryButton((int)this.SelectedCategoryIndex);

                ShowBasket();
            }
        }

        private void ShowBasket()
        {
            if (!UIHelpers.IsViewControllerVisible(this))
                return;

            if (ServicesProvider.WineRequestBasket.GetBasketCount() > 0 && this.SelectedCategoryIndex != null)
            {
                if (this.BasketButton.IsDisposedOrNull() || this.BasketItemsCountBadgeUILabel.IsDisposedOrNull())
                    return;

                this.BasketButton.Hidden = false;
                this.BasketItemsCountBadgeUILabel.Text = ServicesProvider.WineRequestBasket.GetBasketCount().ToString();
            }
            else
            {
                if (this.BasketButton.IsDisposedOrNull() || this.BasketItemsCountBadgeUILabel.IsDisposedOrNull())
                    return;

                this.BasketButton.Hidden = true;
                this.BasketItemsCountBadgeUILabel.Text = null;
            }
        }

        private void ShowBarmanDialog(string message)
        {
            this.BarmanChatBubbleView.Alpha = 1;
            this.BarmanChatBubbleView.Hidden = false;
            this.BarmanChatBubbleLabel.Text = message;
        }

        public void HideBarManDialog(bool animate = false)
        {
            if (animate)
            {
                FadeOut(this.BarmanChatBubbleView, UIHelpers.GetFadeOutAnimationDuration(), () =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        this.BarmanChatBubbleLabel.Text = string.Empty;
                        this.BarmanChatBubbleView.Hidden = true;
                    });
                });
            }
            else
            {
                this.BarmanChatBubbleLabel.Text = string.Empty;
                this.BarmanChatBubbleView.Hidden = true;
            }
        }

        public override void BindSubscriptions()
        {
            this.CategoryButtonZero.TouchUpInside += CategoryButtonZero_TouchUpInside;
            this.CategoryButtonOne.TouchUpInside += CategoryButtonOne_TouchUpInside;
            this.CategoryButtonTwo.TouchUpInside += CategoryButtonTwo_TouchUpInside;
            this.CategoryButtonThree.TouchUpInside += CategoryButtonThree_TouchUpInside;
            this.BasketButton.TouchUpInside += BasketButton_TouchUpInside;
        }

        private void BasketButton_TouchUpInside(object sender, EventArgs e)
        {
            //Goto WineRequestBasketViewController
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();
            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.WineRequestBasketViewController.ToString());
            (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
        }

        private void CategoryButtonZero_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 0)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 0;
            SetSelectedCategoryButton(0);
            this.WineRequestCollectionViewSelectedIndex = NSIndexPath.FromRowSection(default, default);
            ShowCategoryProducts();
        }

        private void CategoryButtonOne_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 1)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 1;
            SetSelectedCategoryButton(1);
            this.WineRequestCollectionViewSelectedIndex = NSIndexPath.FromRowSection(default, default);
            ShowCategoryProducts();
        }

        private void CategoryButtonTwo_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 2)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 2;
            SetSelectedCategoryButton(2);
            this.WineRequestCollectionViewSelectedIndex = NSIndexPath.FromRowSection(default, default);
            ShowCategoryProducts();
        }

        private void CategoryButtonThree_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 3)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 3;
            SetSelectedCategoryButton(3);
            this.WineRequestCollectionViewSelectedIndex = NSIndexPath.FromRowSection(default, default);
            ShowCategoryProducts();
        }

        private void ShowCategoryProducts()
        {
            this.WinesCollectionView.Hidden = false;
            HideBarManDialog(animate: true);

            if (this.WinesCollectionView.DataSource == null)
                this.WinesCollectionView.DataSource = new BarproductsViewDataSource(new BarProducts() { ProductCategories = new List<BarProductCategory>() });
            else
                (this.WinesCollectionView.DataSource as BarproductsViewDataSource)?.SetModel(new BarProducts() { ProductCategories = new List<BarProductCategory>() });

            this.WinesCollectionView.ReloadData();

            BarProducts barProducts = ServicesProvider.WineRequestBasket.GetMenuModel();
            if (barProducts?.ProductCategories == null || this.SelectedCategoryIndex == null)
            {
                //Show Snackbar!
                TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                {
                    Duration = TimeSpan.FromSeconds(Framework.Common.Constants.AlertShowDurationSecondsShort),
                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                };
                messageSnackBar.Show();
                return;
            }

            (this.WinesCollectionView.DataSource as BarproductsViewDataSource)?.SetModel(barProducts.Clone());
            (this.WinesCollectionView.DataSource as BarproductsViewDataSource)?.SetSelectedCategoryIndex((int)this.SelectedCategoryIndex);

            if ((this.WinesCollectionView.DataSource as BarproductsViewDataSource).GetCategoryProductsCount() > 0)
                this.WinesCollectionView.ScrollToItem(this.WineRequestCollectionViewSelectedIndex ?? NSIndexPath.FromRowSection(default, default), UICollectionViewScrollPosition.CenteredHorizontally, false);
        }

        private void SetSelectedCategoryButton(int selectedIndex)
        {
            if (this.SelectedCategoryIndex == null)
                return;

            switch (selectedIndex)
            {
                case 0:
                    {
                        CategoryButtonZero.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
                        CategoryButtonZero.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
                        break;
                    }
                case 1:
                    {
                        CategoryButtonOne.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
                        CategoryButtonOne.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
                        break;
                    }
                case 2:
                    {
                        CategoryButtonTwo.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
                        CategoryButtonTwo.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
                        break;
                    }
                case 3:
                    {
                        CategoryButtonThree.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
                        CategoryButtonThree.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void ResetSelectedCategoryButton()
        {
            if (this.SelectedCategoryIndex == null)
                return;

            switch (this.SelectedCategoryIndex)
            {
                case 0:
                    {
                        CategoryButtonZero.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
                        CategoryButtonZero.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
                        break;
                    }
                case 1:
                    {
                        CategoryButtonOne.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
                        CategoryButtonOne.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
                        break;
                    }
                case 2:
                    {
                        CategoryButtonTwo.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
                        CategoryButtonTwo.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
                        break;
                    }
                case 3:
                    {
                        CategoryButtonThree.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
                        CategoryButtonThree.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        public override void DisposeSubscriptions()
        {
            this.CategoryButtonZero.TouchUpInside -= CategoryButtonZero_TouchUpInside;
            this.CategoryButtonOne.TouchUpInside -= CategoryButtonOne_TouchUpInside;
            this.CategoryButtonTwo.TouchUpInside -= CategoryButtonTwo_TouchUpInside;
            this.CategoryButtonThree.TouchUpInside -= CategoryButtonThree_TouchUpInside;
            this.BasketButton.TouchUpInside -= BasketButton_TouchUpInside;

            this.BasketItemsCountBadgeUILabel?.RemoveFromSuperview();
            this.BasketItemsCountBadgeUILabel?.Dispose();
            this.BasketItemsCountBadgeUILabel = null;

            this.GetBarProductsCTS?.Dispose();
            this.GetBarProductsCTS = null;
        }

        public void ShowItemNotAvailableSnackbar()
        {
            //Show Snackbar!
            TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.CategoryItemNotAvailiable)
            {
                Duration = TimeSpan.FromSeconds(Framework.Common.Constants.AlertShowDurationSecondsShort),
                BottomMargin = UIHelpers.GetSnackBarBottomMargin()
            };
            messageSnackBar.Show();
        }

        private void FadeOut(UIView view, double duration, Action onFinished)
        {
            view.Alpha = (nfloat)1.0f;
            UIView.Animate(duration, () =>
            {
                view.Alpha = (nfloat)0.0f;
            }, onFinished);
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(WineRequestViewController));
            base.Dispose(disposing);
        }

        #region CollectionView
        public class BarProductsCollectionViewCell : UICollectionViewCell, ISpecialDisposable
        {
            private BarProductsCell BarProductsCell;
            private UITapGestureRecognizer CellItemGestureRecognizer;
            private UITapGestureRecognizer FirstItemGestureRecognizer;
            private UITapGestureRecognizer SecondItemGestureRecognizer;

            [Export("initWithFrame:")]
            public BarProductsCollectionViewCell(CGRect frame) : base(frame)
            {
                ContentView.Layer.BorderColor = UIColor.Clear.CGColor;
                ContentView.Layer.BorderWidth = 0.0f;
                ContentView.BackgroundColor = UIColor.Clear;

                this.BarProductsCell = BarProductsCell.Create();
                this.BarProductsCell.Frame = ContentView.Frame;
                this.BarProductsCell.Center = ContentView.Center;
                ContentView.AddSubview(this.BarProductsCell);
            }

            private string BarProductOneId;
            private string BarProductTwoId;

            public void SetImageViewOne(string barProducOneId, string imageOneName, bool isAvailable)
            {
                try
                {
                    this.BarProductOneId = barProducOneId;

                    if (string.IsNullOrEmpty(imageOneName))
                    {
                        this.BarProductsCell.ImageViewOne.Image = null;
                        return;
                    }

                    //Use the same dimensions as in the item details activity
                    var imagePixelsWidth = (int)(UIHelpers.GetPixelsFromPoints((int)UIHelpers.GetScreenWidth()) * 0.4);
                    var imagePixelsHeight = 0;


                    if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{imageOneName}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                        this.BarProductsCell.ImageViewOne.Image = UIImage.FromBundle("WineImageLoading");
                    else
                        this.BarProductsCell.ImageViewOne.Image = null;

                    //await ImageService.Instance
                    // .LoadUrl(Urls.GetBarProductImageUrl(imageOneName, imagePixelsWidth, imagePixelsHeight))
                    // .DownSample(imagePixelsWidth, imagePixelsHeight)
                    // .Retry(Framework.Common.Constants.ImageRetryAttempts)
                    // .AsUIImageAsync();

                    ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetBarProductImageUrl(imageOneName, imagePixelsWidth, imagePixelsHeight)), (image, somestring) =>
                    {
                        if (image != null)
                            Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{imageOneName}_{imagePixelsWidth}_{imagePixelsHeight}"); });

                        if (!isAvailable)
                        {
                            Task.Run(() =>
                            {
                                image = image.Grayscale();

                                MainThread.BeginInvokeOnMainThread(() =>
                                {
                                    if (this.BarProductOneId != barProducOneId)
                                        return;

                                    if (this.BarProductsCell?.ImageViewOne == null)
                                        return;

                                    this.BarProductsCell.ImageViewOne.Image = image;
                                    this.BarProductsCell.ImageViewOne.ContentMode = UIViewContentMode.ScaleAspectFit;
                                });
                            });
                        }
                        else
                        {
                            if (this.BarProductOneId != barProducOneId)
                                return;

                            if (this.BarProductsCell?.ImageViewOne == null)
                                return;

                            this.BarProductsCell.ImageViewOne.Image = image;
                            this.BarProductsCell.ImageViewOne.ContentMode = UIViewContentMode.ScaleAspectFit;
                        }
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }

            public void SetImageViewTwo(string barProducTwoId, string imageTwoName, bool isAvailable)
            {
                try
                {
                    this.BarProductTwoId = barProducTwoId;

                    if (string.IsNullOrEmpty(imageTwoName))
                    {
                        this.BarProductsCell.ImageViewTwo.Image = null;
                        return;
                    }

                    //Use the same dimensions as in the item details activity
                    var imagePixelsWidth = (int)(UIHelpers.GetPixelsFromPoints((int)UIHelpers.GetScreenWidth()) * 0.4);
                    var imagePixelsHeight = 0;

                    if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"{imageTwoName}_{imagePixelsWidth}_{imagePixelsHeight}", Enums.ImageType.BarProduct.ToString()))
                        this.BarProductsCell.ImageViewTwo.Image = UIImage.FromBundle("WineImageLoading");
                    else
                        this.BarProductsCell.ImageViewTwo.Image = null;

                    // await ImageService.Instance
                    //.LoadUrl(Urls.GetBarProductImageUrl(imageTwoName, imagePixelsWidth, imagePixelsHeight))
                    //.DownSample(imagePixelsWidth, imagePixelsHeight)
                    //.Retry(Framework.Common.Constants.ImageRetryAttempts)
                    //.AsUIImageAsync();

                    ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetBarProductImageUrl(imageTwoName, imagePixelsWidth, imagePixelsHeight)), (image, somestring) =>
                    {
                        if (image != null)
                            Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.BarProduct.ToString(), $"{imageTwoName}_{imagePixelsWidth}_{imagePixelsHeight}"); });

                        if (!isAvailable)
                        {
                            Task.Run(() =>
                            {
                                image = image.Grayscale();

                                MainThread.BeginInvokeOnMainThread(() =>
                                {
                                    if (this.BarProductTwoId != barProducTwoId)
                                        return;

                                    if (this.BarProductsCell?.ImageViewTwo == null)
                                        return;

                                    this.BarProductsCell.ImageViewTwo.Image = image;
                                    this.BarProductsCell.ImageViewTwo.ContentMode = UIViewContentMode.ScaleAspectFit;
                                });
                            });
                        }
                        else
                        {
                            if (this.BarProductTwoId != barProducTwoId)
                                return;

                            if (this.BarProductsCell?.ImageViewTwo == null)
                                return;

                            this.BarProductsCell.ImageViewTwo.Image = image;
                            this.BarProductsCell.ImageViewTwo.ContentMode = UIViewContentMode.ScaleAspectFit;
                        }
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }

            public void BindSubscriptions()
            {
                if (this.CellItemGestureRecognizer != null)
                    return;

                this.CellItemGestureRecognizer = new UITapGestureRecognizer(() => { });

                this.BarProductsCell.AddGestureRecognizer(this.CellItemGestureRecognizer);
                this.BarProductsCell.ImageViewOne.UserInteractionEnabled = true;
                this.BarProductsCell.ImageViewTwo.UserInteractionEnabled = true;

                this.FirstItemGestureRecognizer = new UITapGestureRecognizer(() =>
                {
                    var productOne = ServicesProvider.WineRequestBasket.GetMenuModel()?.ProductCategories?.SelectMany(c => c.Products)?.FirstOrDefault(p => p.Id == this.BarProductOneId);
                    if (productOne == null)
                        return;

                    if (productOne.IsAvailable)
                        GoToWineRequestItemDetailsViewController(this.BarProductOneId);
                    else
                    {
                        var wineRequestViewController = UIHelpers.GetCurrentViewController() as WineRequestViewController;
                        wineRequestViewController?.ShowItemNotAvailableSnackbar();
                    }
                });
                this.BarProductsCell.ImageViewOne.AddGestureRecognizer(this.FirstItemGestureRecognizer);

                this.SecondItemGestureRecognizer = new UITapGestureRecognizer(() =>
                {
                    var productTwo = ServicesProvider.WineRequestBasket.GetMenuModel()?.ProductCategories?.SelectMany(c => c.Products)?.FirstOrDefault(p => p.Id == this.BarProductTwoId);
                    if (productTwo == null)
                        return;

                    if (productTwo.IsAvailable)
                        GoToWineRequestItemDetailsViewController(this.BarProductTwoId);
                    else
                    {
                        var wineRequestViewController = UIHelpers.GetCurrentViewController() as WineRequestViewController;
                        wineRequestViewController?.ShowItemNotAvailableSnackbar();
                    }
                });
                this.BarProductsCell.ImageViewTwo.AddGestureRecognizer(this.SecondItemGestureRecognizer);
            }

            private void GoToWineRequestItemDetailsViewController(string productId)
            {
                //Goto WineRequestItemDetailsViewController
                UIViewController currentNavigationController = UIHelpers.GetCurrentNavigationController();
                UIViewController targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.WineRequestItemDetailsViewController.ToString());

                if (!(targetViewController is WineRequestItemDetailsViewController wineRequestItemDetailsViewController))
                    return;

                wineRequestItemDetailsViewController.ProductId = productId;

                (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }

            public void SpecialDispose()
            {
                if (this.FirstItemGestureRecognizer != null)
                    this.BarProductsCell?.ImageViewOne?.RemoveGestureRecognizer(this.FirstItemGestureRecognizer);

                if (this.SecondItemGestureRecognizer != null)
                    this.BarProductsCell?.ImageViewTwo?.RemoveGestureRecognizer(this.SecondItemGestureRecognizer);

                if (this.CellItemGestureRecognizer != null)
                    this.BarProductsCell?.RemoveGestureRecognizer(this.CellItemGestureRecognizer);
            }
        }

        public class BarproductsViewDataSource : UICollectionViewDataSource
        {
            static NSString BarProductsCellId = new NSString("BarProductsCellId");
            private BarProducts BarProducts { get; set; }
            private BarProduct[] CategoryProducts { get; set; }
            private int SelectedCategoryIndex { get; set; }

            public BarproductsViewDataSource(BarProducts barProducts)
            {
                this.BarProducts = barProducts;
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

            public int GetCategoryProductsCount()
            {
                return this.CategoryProducts?.Count() ?? default;
            }

            public override nint NumberOfSections(UICollectionView collectionView)
            {
                return 1;
            }

            public override nint GetItemsCount(UICollectionView collectionView, nint section)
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

            public override UICollectionViewCell GetCell(UICollectionView collectionView, NSIndexPath indexPath)
            {
                var barProductCllectionViewCell = (BarProductsCollectionViewCell)collectionView.DequeueReusableCell(BarProductsCellId, indexPath);

                int itemOneIndex = indexPath.Row * 2;
                int itemTwoIndex = itemOneIndex + 1;

                BarProduct modelOneItem = itemOneIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemOneIndex] : null;
                BarProduct modelTwoItem = itemTwoIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemTwoIndex] : null;


                barProductCllectionViewCell.SetImageViewOne(modelOneItem?.Id, modelOneItem?.Image, modelOneItem?.IsAvailable ?? false);
                barProductCllectionViewCell.SetImageViewTwo(modelTwoItem?.Id, modelTwoItem?.Image, modelTwoItem?.IsAvailable ?? false);

                barProductCllectionViewCell.BindSubscriptions();

                return barProductCllectionViewCell;
            }
        }

        public class WinesCollectionViewLayout : UICollectionViewFlowLayout
        {
            public WinesCollectionViewLayout(UICollectionView collectionView)
            {
                ScrollDirection = UICollectionViewScrollDirection.Horizontal;
                MinimumLineSpacing = 0.0f;
            }
        }

        private class WinesCollectionDecorationView : UICollectionReusableView
        {
            [Export("initWithFrame:")]
            public WinesCollectionDecorationView(CGRect frame) : base(frame)
            {
                BackgroundColor = UIColor.Clear;
            }
        }

        private class WinesCollectionViewDelegate : UICollectionViewDelegateFlowLayout
        {
            public WinesCollectionViewDelegate()
            {

            }

            public override bool ShouldHighlightItem(UICollectionView collectionView, NSIndexPath indexPath)
            {
                return false;
            }

            public override bool CanPerformAction(UICollectionView collectionView, Selector action, NSIndexPath indexPath, NSObject sender)
            {
                return true;
            }

            public override void PerformAction(UICollectionView collectionView, Selector action, NSIndexPath indexPath, NSObject sender)
            {

            }

            public override CGSize GetSizeForItem(UICollectionView collectionView, UICollectionViewLayout layout, NSIndexPath indexPath)
            {
                return new CGSize(collectionView.Frame.Size.Width, collectionView.Frame.Size.Height);
            }
        }
        #endregion
    }
}
