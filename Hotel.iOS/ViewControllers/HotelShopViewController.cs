using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
    public partial class HotelShopViewController : AbstractViewController
    {
        private int? SelectedCategoryIndex { get; set; }
        private IDisposable HotelShopBasketSubscription { get; set; }
        private HotelShopConfiguration HotelShopConfiguration { get; set; }

        public HotelShopViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            SetButton(this.HotelShopZeroButton, imageName: "GiftsSouvenirs");
            SetButton(this.HotelShopOneButton, imageName: "CigarettesCigars");
            SetButton(this.HotelShopTwoButton, imageName: "PharmaceuticalProducts");
            SetButton(this.HotelShopThreeButton, imageName: "PersonalHygiene");

            this.HotelShopTitleLabel.Layer.CornerRadius = 4;
            this.HotelShopTitleLabel.ClipsToBounds = true;

            this.HotelShopTitleLabel.Font = UIFont.FromName("Laila SemiBold", 17);

            this.HotelShopProductsTableView.AllowsSelection = false;
        }

        private void SetButton(UIButton button, string imageName)
        {
            button.Layer.CornerRadius = 4;

            var leftImageHeight = button.Frame.Size.Height;
            var leftImageWidth = leftImageHeight;
            var imageMargin = 6;
            var titleMargin = 0;

            button.ImageView.Frame = new CoreGraphics.CGRect(0, 0, 0, 0);
            button.TitleEdgeInsets = new UIEdgeInsets(titleMargin, titleMargin + leftImageWidth, titleMargin, titleMargin);

            var newImageView = new UIImageView(new CoreGraphics.CGRect(0, button.TitleLabel.Frame.Y, leftImageWidth - imageMargin, leftImageHeight - imageMargin));
            UIImage image = UIImage.FromBundle(imageName).ImageWithRenderingMode(UIImageRenderingMode.AlwaysOriginal);

            newImageView.Image = image;
            newImageView.Center = new CoreGraphics.CGPoint((0 + leftImageWidth) / 2, button.Center.Y);
            newImageView.ContentMode = UIViewContentMode.ScaleAspectFit;

            button.AddSubview(newImageView);
            button.SendSubviewToBack(newImageView);
        }

        private void ResetSelectedCategoryButton()
        {
            if (this.SelectedCategoryIndex == null)
                return;

            switch (this.SelectedCategoryIndex)
            {
                case 0:
                    {
                        this.HotelShopZeroButton.Font = UIFont.FromName("Laila Medium", 16);
                        this.HotelShopZeroButton.Layer.BorderWidth = 0;
                        break;
                    }
                case 1:
                    {
                        this.HotelShopOneButton.Font = UIFont.FromName("Laila Medium", 16);
                        this.HotelShopOneButton.Layer.BorderWidth = 0;
                        break;
                    }
                case 2:
                    {
                        this.HotelShopTwoButton.Font = UIFont.FromName("Laila Medium", 16);
                        this.HotelShopTwoButton.Layer.BorderWidth = 0;
                        break;
                    }
                case 3:
                    {
                        this.HotelShopThreeButton.Font = UIFont.FromName("Laila Medium", 16);
                        this.HotelShopThreeButton.Layer.BorderWidth = 0;
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void ResetAllCategoryButtons()
        {
            this.HotelShopZeroButton.Font = UIFont.FromName("Laila Medium", 16);
            this.HotelShopZeroButton.Layer.BorderWidth = 0;

            this.HotelShopOneButton.Font = UIFont.FromName("Laila Medium", 16);
            this.HotelShopOneButton.Layer.BorderWidth = 0;

            this.HotelShopTwoButton.Font = UIFont.FromName("Laila Medium", 16);
            this.HotelShopTwoButton.Layer.BorderWidth = 0;

            this.HotelShopThreeButton.Font = UIFont.FromName("Laila Medium", 16);
            this.HotelShopThreeButton.Layer.BorderWidth = 0;
        }

        private void SetSelectedCategoryButton(int selectedIndex)
        {
            if (this.SelectedCategoryIndex == null)
                return;

            switch (selectedIndex)
            {
                case 0:
                    {
                        this.HotelShopZeroButton.Font = UIFont.FromName("Laila SemiBold", 16);
                        this.HotelShopZeroButton.Layer.BorderWidth = 1;
                        break;
                    }
                case 1:
                    {
                        this.HotelShopOneButton.Font = UIFont.FromName("Laila SemiBold", 16);
                        this.HotelShopOneButton.Layer.BorderWidth = 1;
                        break;
                    }
                case 2:
                    {
                        this.HotelShopTwoButton.Font = UIFont.FromName("Laila SemiBold", 16);
                        this.HotelShopTwoButton.Layer.BorderWidth = 1;
                        break;
                    }
                case 3:
                    {
                        this.HotelShopThreeButton.Font = UIFont.FromName("Laila SemiBold", 16);
                        this.HotelShopThreeButton.Layer.BorderWidth = 1;
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Hotel Shop";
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
            ResetAllCategoryButtons();

            this.HotelShopZeroButton.Font = UIFont.FromName("Laila SemiBold", 17);
            this.HotelShopZeroButton.Layer.BorderWidth = 1;

            //Check the Cache first for the Hotelconfiguration object - if not exists show error and return
            string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
            if (string.IsNullOrEmpty(hotelConfigurationJsonString))
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    //Show Snackbar!
                    TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                    {
                        Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    messageSnackBar.Show();
                });
                return;
            }
            else
            {
                this.HotelShopConfiguration = (JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString)).HotelShopConfiguration.Clone();
            }

            this.HotelShopBasketButton.Hidden = this.HotelShopConfiguration.HotelShopEnabled ? false : true;

            var hotelShopProductCategoriesJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelShopProducts.ToString());

            if (string.IsNullOrEmpty(hotelShopProductCategoriesJson))
            {
                this.HotelShopProductsTableView.Hidden = true;
                this.HotelShopLoadingActivityIndicator.Hidden = false;
                this.HotelShopLoadingActivityIndicator.StartAnimating();

                Task.Run(async () =>
                {

                    string hotelShopProductsJsonString = await iOSUtils.GetJson(Urls.GetHotelShopProductsUrl(), CancellationToken.None, null);
                    if (!string.IsNullOrEmpty(hotelShopProductsJsonString))
                    {
                        ServicesProvider.Cache.Set(Enums.CacheItem.HotelShopProducts.ToString(), hotelShopProductsJsonString, TimeSpan.FromDays(365));
                        this.SelectedCategoryIndex = 0;
                    }
                    else
                        this.SelectedCategoryIndex = null;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!UIHelpers.IsViewControllerVisible(this))
                            return;

                        ShowCategoryProducts();
                    });
                });
            }
            else
            {
                this.SelectedCategoryIndex = 0;
                ShowCategoryProducts();
            }
        }

        public override void BindSubscriptions()
        {
            this.HotelShopZeroButton.TouchUpInside += HotelShopZeroButton_TouchUpInside;
            this.HotelShopOneButton.TouchUpInside += HotelShopOneButton_TouchUpInside;
            this.HotelShopTwoButton.TouchUpInside += HotelShopTwoButton_TouchUpInside;
            this.HotelShopThreeButton.TouchUpInside += HotelShopThreeButton_TouchUpInside;

            this.HotelShopBasketSubscription?.Dispose();
            this.HotelShopBasketSubscription = ServicesProvider.HotelShopBasket.Notifications.Subscribe(onNext: (obj) =>
            {
                if (this.HotelShopConfiguration == null)
                    return;

                if (!this.HotelShopConfiguration.HotelShopEnabled)
                    return;

                //Show the pop up!
            });
        }

        private void HotelShopZeroButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 0)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 0;
            SetSelectedCategoryButton(0);
            ShowCategoryProducts();
        }

        private void HotelShopOneButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 1)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 1;
            SetSelectedCategoryButton(1);
            ShowCategoryProducts();
        }

        private void HotelShopTwoButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 1)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 1;
            SetSelectedCategoryButton(1);
            ShowCategoryProducts();
        }

        private void HotelShopThreeButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 2)
                return;

            ResetSelectedCategoryButton();
            this.SelectedCategoryIndex = 2;
            SetSelectedCategoryButton(2);
            ShowCategoryProducts();
        }

        private void ShowCategoryProducts()
        {
            this.HotelShopProductsTableView.Hidden = false;
            this.HotelShopLoadingActivityIndicator.Hidden = true;
            this.HotelShopLoadingActivityIndicator.StopAnimating();

            //Clear the existing showing Products
            if (this.HotelShopProductsTableView.Source == null)
                this.HotelShopProductsTableView.Source = new HotelShopProductsTableViewSource(new HotelShopProducts() { ProductCategories = new List<HotelShopProductCategory>() }, this.HotelShopConfiguration?.HotelShopEnabled ?? false);
            else
                (this.HotelShopProductsTableView.Source as HotelShopProductsTableViewSource)?.SetModel(new HotelShopProducts() { ProductCategories = new List<HotelShopProductCategory>() });

            this.HotelShopProductsTableView.ReloadData();

            var categoryProductsJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelShopProducts.ToString());
            if (string.IsNullOrEmpty(categoryProductsJson) || this.SelectedCategoryIndex == null)
            {
                TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
                {
                    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                };
                messageSnackBar.Show();
                return;
            }

            HotelShopProducts hotelShopCategoryProducts = JsonConvert.DeserializeObject<HotelShopProducts>(categoryProductsJson);

            HotelShopProductCategory selectedCategory = hotelShopCategoryProducts.ProductCategories.FirstOrDefault(c => c.Index == this.SelectedCategoryIndex);
            if (selectedCategory == null)
                return;

            SetSelectedCategoryButton((int)this.SelectedCategoryIndex);

            this.HotelShopTitleLabel.Text = selectedCategory.CategoryName;

            (this.HotelShopProductsTableView.Source as HotelShopProductsTableViewSource)?.SetModel(hotelShopCategoryProducts.Clone());
            (this.HotelShopProductsTableView.Source as HotelShopProductsTableViewSource)?.SetSelectedCategoryIndex((int)this.SelectedCategoryIndex);
            this.HotelShopProductsTableView.ReloadData();
        }


        public override void DisposeSubscriptions()
        {
            //Dispose all click subscriptions on all cells!
            if (this.HotelShopProductsTableView == null)
                return;

            for (int s = 0; s < this.HotelShopProductsTableView.NumberOfSections(); s++)
            {
                var totalRows = this.HotelShopProductsTableView.NumberOfRowsInSection(s);
                for (int i = 0; i < totalRows; i++)
                {
                    try
                    {
                        IDisposableTableCell disposableTableCell = this.HotelShopProductsTableView.CellAt(NSIndexPath.FromRowSection(i, s)) as IDisposableTableCell;
                        disposableTableCell?.DisposeSubscriptions();
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }
                }
            }


            this.HotelShopZeroButton.TouchUpInside -= HotelShopZeroButton_TouchUpInside;
            this.HotelShopOneButton.TouchUpInside -= HotelShopOneButton_TouchUpInside;
            this.HotelShopTwoButton.TouchUpInside -= HotelShopTwoButton_TouchUpInside;
            this.HotelShopThreeButton.TouchUpInside -= HotelShopThreeButton_TouchUpInside;

            this.HotelShopBasketSubscription?.Dispose();

            base.DisposeSubscriptions();
        }

        private class HotelShopProductsTableViewSource : UITableViewSource
        {
            private HotelShopProducts HotelShopProducts { get; set; }
            private HotelShopProduct[] CategoryProducts { get; set; }
            private int SelectedCategoryIndex { get; set; }
            private bool HotelShopEnabled { get; set; }

            public HotelShopProductsTableViewSource(HotelShopProducts hotelShopProducts, bool hotelShopEnabled)
            {
                this.HotelShopProducts = hotelShopProducts;
                this.SelectedCategoryIndex = default;
                this.HotelShopEnabled = hotelShopEnabled;
                SetCategoryProducts();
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

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                var tableCell = tableView.DequeueReusableCell("HotelShopProductsTableViewCell");

                tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

                if (tableCell is HotelShopProductsTableViewCell hotelShopProductsTableViewCell)
                {
                    int itemOneIndex = indexPath.Row * 2;
                    int itemTwoIndex = itemOneIndex + 1;

                    var modelOneItem = itemOneIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemOneIndex] : null;
                    var modelTwoItem = itemTwoIndex <= this.CategoryProducts.Count() - 1 ? this.CategoryProducts[itemTwoIndex] : null;

                    hotelShopProductsTableViewCell.MakeLayout();
                    hotelShopProductsTableViewCell.UpdateContent(modelOneItem, modelTwoItem);
                }

                return tableCell;
            }

            public override void WillDisplay(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
                if (cell is IDisposableTableCell bindableCell)
                {
                    bindableCell.BindSubscriptions();
                }
            }

            public override void CellDisplayingEnded(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
                if (cell is HotelShopProductsTableViewCell hotelShopProductsTableViewCell)
                {
                    hotelShopProductsTableViewCell?.DisposeSubscriptions();
                }
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return GetRowsCount();
            }

            private int GetRowsCount()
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

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(HotelShopViewController));
            base.Dispose(disposing);
        }
    }
}
