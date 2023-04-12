using System;
using System.Drawing;
using System.Linq;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Firebase.Database;
using Foundation;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.CustomViews;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
//using TTGSnackBar;
using UIKit;
using Microsoft.AppCenter.Analytics;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class MealRequestViewController : AbstractViewController
    {
        private DatabaseReference FirebaseMealMenuVersionReference;
        private nuint? FirebaseMealMenuVersionReferenceObserver;
        private CancellationTokenSource GetMenuCTS;
        private UILabel BasketItemsCountBadgeUILabel { get; set; }

        public MealRequestViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.NavigationController.NavigationBar.Hidden = false;
            this.Title = "Meal Request";

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            UIBarButtonItem backButton = new UIBarButtonItem("Menu", UIBarButtonItemStyle.Bordered, null, null);
            this.NavigationItem.BackBarButtonItem = backButton;

            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);
        }

        private void Initialize()
        {
            this.ActivityIndicatorContraint.Constant = (-UIHelpers.GetStandardImageHeight() / 2);

            this.MealRequestBasketButton.ImageEdgeInsets = new UIEdgeInsets(11, 11, 11, 11);

            var parallaxHeader = new ParallaxHeader(UIImage.FromBundle("MealRequestMenu"), new RectangleF(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()));
            parallaxHeader.Initialize();
            this.MealMenuUITableView.TableHeaderView = parallaxHeader;
        }

        private void InitFlow()
        {
            //Set the Basket Count Label
            this.BasketItemsCountBadgeUILabel = new UILabel() { Frame = new CoreGraphics.CGRect(44, 0, 22, 22) };
            this.BasketItemsCountBadgeUILabel.BackgroundColor = UIColor.Red;
            this.BasketItemsCountBadgeUILabel.Layer.MasksToBounds = true;
            this.BasketItemsCountBadgeUILabel.Layer.CornerRadius = 11;
            this.BasketItemsCountBadgeUILabel.TextAlignment = UITextAlignment.Center;
            this.BasketItemsCountBadgeUILabel.TextColor = UIColor.White;

            this.MealRequestBasketButton.AddSubview(this.BasketItemsCountBadgeUILabel);
            this.MealRequestBasketButton.BringSubviewToFront(this.BasketItemsCountBadgeUILabel);

            if (ServicesProvider.MealRequestBasket.IsMealRequestCompleted)
            {
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                return;
            }

            var basketCount = ServicesProvider.MealRequestBasket.GetBasketCount();
            if (basketCount == 0)
            {
                this.MealRequestBasketButton.Hidden = true;
            }
            else
            {
                this.MealRequestBasketButton.Hidden = false;
                this.BasketItemsCountBadgeUILabel.Text = basketCount.ToString();
            }

            if (this.MealMenuUITableView.TableHeaderView == null)
            {
                var parallaxHeader = new ParallaxHeader(UIImage.FromBundle("MealRequestMenu"), new RectangleF(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()));
                parallaxHeader.Initialize();
                this.MealMenuUITableView.TableHeaderView = parallaxHeader;
            }

            if (ServicesProvider.MealRequestBasket.GetMenuVersion() == "InitNoVersion")
            {
                this.MealRequestUIActivityIndicator.Hidden = false;
                this.MealRequestUIActivityIndicator.StartAnimating();
                this.MealRequestUILabel.Hidden = false;
            }

            if (this.FirebaseMealMenuVersionReferenceObserver != null)
                this.FirebaseMealMenuVersionReference?.RemoveObserver((nuint)FirebaseMealMenuVersionReferenceObserver);

            this.FirebaseMealMenuVersionReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetMealMenuVersionUrl());

            this.FirebaseMealMenuVersionReferenceObserver = this.FirebaseMealMenuVersionReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                var latestMenuVersion = snapshot.GetValue().ToString();
                if (ServicesProvider.MealRequestBasket.GetMenuVersion() == latestMenuVersion)
                    return;

                Task.Run(async () =>
                {
                    this.GetMenuCTS = new CancellationTokenSource();
                    string jsonResult = await iOSUtils.GetJson(Urls.GetMealMenuUrl(), this.GetMenuCTS.Token, null);

                    bool mealMenuUpdated = false;

                    try
                    {
                        MealMenu mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(jsonResult);

                        if (ServicesProvider.MealRequestBasket.GetMenuVersion() != "InitNoVersion" && ServicesProvider.MealRequestBasket.GetMenuVersion() != mealMenuModel.Version)
                        {
                            mealMenuUpdated = true;
                        }

                        ServicesProvider.MealRequestBasket.SetMenuModel(mealMenuModel.ToMealMenuItemFlatModels(), mealMenuModel.Version);
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }

                    if (ServicesProvider.MealRequestBasket.GetMenuModel() != null)
                    {
                        Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelpers.IsViewControllerVisible(this))
                                return;

                            if(mealMenuUpdated)
                            {
                                //TTGSnackbar messageSnackBar = new TTGSnackbar("Meal Menu has just been updated!")
                                //{
                                //    Duration = TimeSpan.FromSeconds(4),
                                //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                                //};
                                //messageSnackBar.Show();
                            }
                            else
                            {
                                this.MealRequestUIActivityIndicator.StopAnimating();
                                this.MealRequestUILabel.Hidden = true;
                            }

                            this.MealMenuUITableView.Source = new MealMenuTableViewSource(this);
                            this.MealMenuUITableView.ReloadData();
                        });
                    }
                    else
                    {
                        Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!UIHelpers.IsViewControllerVisible(this))
                                return;

                            if (ServicesProvider.MealRequestBasket.GetMenuVersion() == "InitNoVersion")
                            {
                                this.MealRequestUIActivityIndicator.StopAnimating();
                                this.MealRequestUILabel.Hidden = true;
                                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                            }
                        });
                    }
                });
            });
        }

        public override void BindSubscriptions()
        {
            this.MealRequestBasketButton.TouchUpInside += MealRequestBasketButton_TouchUpInside;
            base.BindSubscriptions();
        }

        private void MealRequestBasketButton_TouchUpInside(object sender, EventArgs e)
        {
            //Goto MealRequestBasketiewController
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();
            if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
            {
                var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MealRequestBasketViewController.ToString());

                (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }
        }

        public void HandleMealItemSelected(int section, int itemIndex)
        {
            MealMenuItemFlatModel selectedCategory = ServicesProvider.MealRequestBasket.GetMenuModel()?.FirstOrDefault(m => m.IsCategory && m.CategoryOrder == section);

            MealMenuItemFlatModel selectedItem = ServicesProvider.MealRequestBasket.GetMenuModel().Where(m => !m.IsCategory && m.CategoryId == selectedCategory?.Id)?.OrderBy(x => x.Order)?.ElementAtOrDefault(itemIndex);

            if (selectedItem != null)
            {
                //Goto MealMenuItemViewController
                var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
                {
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MealRequestItemViewController.ToString());

                    if (!(targetViewController is MealRequestItemViewController mealRequestItemViewController))
                        return;
                                        
                    var selectedFlatModel = ServicesProvider.MealRequestBasket.GetMenuModel().FirstOrDefault(x => x.Id == selectedItem.Id);

                    if (selectedFlatModel == null)
                        return;

                    mealRequestItemViewController.MealMenuItemModel = selectedFlatModel;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
        }

        public override void DisposeSubscriptions()
        {
            if (this.FirebaseMealMenuVersionReferenceObserver != null)
                this.FirebaseMealMenuVersionReference?.RemoveObserver((nuint)FirebaseMealMenuVersionReferenceObserver);

            this.FirebaseMealMenuVersionReferenceObserver = null;
            this.FirebaseMealMenuVersionReference = null;

            this.MealRequestBasketButton.TouchUpInside -= MealRequestBasketButton_TouchUpInside;

            this.GetMenuCTS?.Cancel();
            this.GetMenuCTS = null;

            this.BasketItemsCountBadgeUILabel?.RemoveFromSuperview();
            this.BasketItemsCountBadgeUILabel?.Dispose();
            this.BasketItemsCountBadgeUILabel = null;

            base.DisposeSubscriptions();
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

        private class MealMenuTableViewSource : UITableViewSource
        {
            private float originalTableHeaderHeight = UIHelpers.GetStandardImageHeight();

            private WeakReference<MealRequestViewController> WeakMealRequestViewController;

            public MealMenuTableViewSource(MealRequestViewController mealRequestViewController)
            {
                this.WeakMealRequestViewController = new WeakReference<MealRequestViewController>(mealRequestViewController);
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
                if (cell is IDisposableTableCell bindableCell)
                {
                    bindableCell.DisposeSubscriptions();
                }
            }

            public override UIView GetViewForHeader(UITableView tableView, nint section)
            {
                string categoryName = ServicesProvider.MealRequestBasket.GetMenuModel()?.FirstOrDefault(m => m.IsCategory && m.CategoryOrder == section)?.Title;

                var headerTableCell = tableView.DequeueReusableCell("SectionHeaderUITableViewCell");

                if (!string.IsNullOrEmpty(categoryName) && headerTableCell is SectionHeaderUITableViewCell sectionHeaderUITableViewCell)
                {
                    sectionHeaderUITableViewCell.UpdateContent(categoryName);
                }

                return headerTableCell;
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                var section = indexPath.Section;
                var row = indexPath.Row;

                this.WeakMealRequestViewController.TryGetTarget(out MealRequestViewController mealRequestViewController);

                MealMenuItemFlatModel selectedCategory = ServicesProvider.MealRequestBasket.GetMenuModel()?.FirstOrDefault(m => m.IsCategory && m.CategoryOrder == section);

                MealMenuItemFlatModel item = ServicesProvider.MealRequestBasket.GetMenuModel().Where(m => !m.IsCategory && m.CategoryId == selectedCategory?.Id)?.OrderBy(x => x.Order)?.ElementAtOrDefault(row);
                
                UITableViewCell tableCell = tableView.DequeueReusableCell("MenuItemUITableViewCell");

                if (tableCell is MenuItemUITableViewCell menuItemUITableViewCell && item != null)
                {
                    menuItemUITableViewCell.UpdateContent(item);
                }

                return tableCell;
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return ServicesProvider.MealRequestBasket.GetMenuModel().Count(m => m.IsCategory);   
            }

            public override nint RowsInSection(UITableView tableView, nint section)
            {
                MealMenuItemFlatModel selectedCategory = ServicesProvider.MealRequestBasket.GetMenuModel()?.FirstOrDefault(m => m.IsCategory && m.CategoryOrder == section);

                int categoryCount = ServicesProvider.MealRequestBasket.GetMenuModel().Count(m => m.CategoryId == selectedCategory.Id);

                return categoryCount;
            }

            public override void Scrolled(UIScrollView scrollView)
            {
                this.WeakMealRequestViewController.TryGetTarget(out MealRequestViewController mealRequestViewController);
                if (mealRequestViewController == null)
                    return;

                var tableHeaderImageView = (mealRequestViewController.MealMenuUITableView.TableHeaderView as ParallaxHeader)?.ImageView;

                if (tableHeaderImageView == null)
                    return;

                float scrollOffset = (float)scrollView.ContentOffset.Y;
                var headerImageFrame = tableHeaderImageView.Frame;

                if (scrollOffset < 0)
                {
                    headerImageFrame.Height = originalTableHeaderHeight - scrollOffset;
                    headerImageFrame.Y = 0 - (scrollOffset * -1);
                }
                else
                {
                    headerImageFrame.Height = originalTableHeaderHeight;
                    headerImageFrame.Y = 0 + (scrollOffset / 2);
                }

                tableHeaderImageView.Frame = headerImageFrame;
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakMealRequestViewController.TryGetTarget(out MealRequestViewController mealRequestViewController);
                mealRequestViewController?.HandleMealItemSelected(indexPath.Section, indexPath.Row);

                tableView.DeselectRow(indexPath, false);
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(MealRequestViewController));
            base.Dispose(disposing);
        }
    }
}