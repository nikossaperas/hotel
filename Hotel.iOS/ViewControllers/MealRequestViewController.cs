using Firebase.Database;
using Foundation;
using Hotel.iOS.CustomViews;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using System;
using System.Drawing;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using TTGSnackBar;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class MealRequestViewController : AbstractViewController
    {
        private string MenuVersion;
        private DatabaseReference FirebaseMealMenuVersionReference;
        private nuint? FirebaseMealMenuVersionReferenceObserver;
        private MealMenu MealMenuModel;
        private TTGSnackbar MessageSnackBar { get; set; }
        private CancellationTokenSource GetMenuCTS;
        private UILabel BasketItemsCountBadgeUILabel { get; set; }
        private IDisposable GoToBasketClickObservable { get; set; }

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
            InitMealRequestFlow();
        }

        private void Initialize()
        {
            this.ActivityIndicatorContraint.Constant = (-UIHelpers.GetStandardImageHeight()/2);
         
            this.MealRequestBasketButton.ImageEdgeInsets = new UIEdgeInsets(11,11,11,11);

            this.BasketItemsCountBadgeUILabel = new UILabel()
            {
                Frame = new CoreGraphics.CGRect(44, 0, 22, 22)
            };
            this.BasketItemsCountBadgeUILabel.BackgroundColor = UIColor.Red;
            this.BasketItemsCountBadgeUILabel.Layer.MasksToBounds = true;
            this.BasketItemsCountBadgeUILabel.Layer.CornerRadius = 11;            
           
            this.BasketItemsCountBadgeUILabel.TextAlignment = UITextAlignment.Center;
            this.BasketItemsCountBadgeUILabel.TextColor = UIColor.White;

            this.MealRequestBasketButton.AddSubview(this.BasketItemsCountBadgeUILabel);
            this.MealRequestBasketButton.BringSubviewToFront(this.BasketItemsCountBadgeUILabel);
            
            this.MenuVersion = "InitNoVersion";

            var parallaxHeader = new ParallaxHeader(UIImage.FromBundle("MealRequestMenu"), new RectangleF(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()));
            parallaxHeader.Initialize();
            this.MealMenuUITableView.TableHeaderView = parallaxHeader;           
        }

        private void InitMealRequestFlow()
        {
            try
            {
                var basketCount = ServicesProvider.MealRequestBasket.GetBasketCount();
                if(basketCount == 0)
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

                if (this.MenuVersion == "InitNoVersion")
                {
                    this.MealRequestUIActivityIndicator.Hidden = false;
                    this.MealRequestUIActivityIndicator.StartAnimating();
                    this.MealRequestUILabel.Hidden = false;
                }

                if (this.FirebaseMealMenuVersionReferenceObserver != null)
                    this.FirebaseMealMenuVersionReference?.RemoveObserver((nuint)FirebaseMealMenuVersionReferenceObserver);
                
                this.FirebaseMealMenuVersionReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetMealMenuVersionUrl());

                this.FirebaseMealMenuVersionReferenceObserver = this.FirebaseMealMenuVersionReference.ObserveEvent(DataEventType.Value, snapshot =>
                {
                    var latestMenuVersion = snapshot.GetValue().ToString();
                    if (this.MenuVersion == latestMenuVersion)
                        return;

                    Task.Run(async () =>
                    {
                        this.GetMenuCTS = new CancellationTokenSource();
                        var jsonResult = await Helpers.iOSUtils.GetJson(Urls.GetMealMenuUrl(), this.GetMenuCTS.Token, null);

                        try
                        {
                            this.MealMenuModel = JsonConvert.DeserializeObject<MealMenu>(jsonResult);
                        }
                        catch (Exception ex)
                        {
                            Crashes.TrackError(ex);
                        }

                        if (this.MealMenuModel != null)
                        {
                            InvokeOnMainThread(() =>
                            {                                
                                if (!UIHelpers.IsViewConstrollerVisible(this))
                                    return;

                                if (this.MenuVersion == "InitNoVersion" || this.MenuVersion == this.MealMenuModel.Version)
                                {
                                  this.MealRequestUIActivityIndicator.StopAnimating();
                                  this.MealRequestUILabel.Hidden = true;
                                }  
                                else
                                {
                                    this.MessageSnackBar = new TTGSnackbar("Meal Menu has just been updated!")
                                    {
                                        Duration = TimeSpan.FromSeconds(4),
                                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                                    };
                                    this.MessageSnackBar.Show();
                                }

                                this.MenuVersion = this.MealMenuModel.Version;

                                this.MealMenuUITableView.Source = new MealMenuTableViewSource(this);
                                this.MealMenuUITableView.ReloadData();

                            });
                        }
                        else
                        {
                            InvokeOnMainThread(() =>
                            {
                                if (this.MenuVersion == "InitNoVersion")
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
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public override void ViewWillDisappear(bool animated)
        {

            UIBarButtonItem backButton = new UIBarButtonItem("Menu", UIBarButtonItemStyle.Bordered, null, null);
            this.NavigationItem.BackBarButtonItem = backButton;

            base.ViewWillDisappear(animated);
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this.GoToBasketClickObservable = this.GoToBasketClickObservable ?? Observable.FromEventPattern(
                    handler => this.MealRequestBasketButton.TouchUpInside += handler,
                    handler => this.MealRequestBasketButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration / 2)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext:
                    (obj) => {

                        //Goto MealRequestBasketiewController
                        var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                        if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
                        {
                            var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MealRequestBasketViewController.ToString());
                                                                                   
                            (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                        }

                    });

            base.BindSubscriptions();
        }

        public void HandleMealItemSelected(int section,int itemIndex)
        {
            var selectedItem = this.MealMenuModel.MenuCategories.ElementAtOrDefault(section)?.CategoryItems.ElementAtOrDefault(itemIndex);
            if (selectedItem != null)
            {
                //Goto MealMenuItemViewController
                var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
                {
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MealRequestItemViewController.ToString());

                    if (!(targetViewController is MealRequestItemViewController mealRequestItemViewController))
                        return;

                    var mealMenuItemFlatModels = this.MealMenuModel.ToMealMenuItemFlatModels();
                    var selectedFlatModel = mealMenuItemFlatModels.FirstOrDefault(x => x.Id == selectedItem.Id);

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

            this.GoToBasketClickObservable?.Dispose();
            this.GoToBasketClickObservable = null;

            this.GetMenuCTS?.Cancel();
            this.GetMenuCTS = null;

            this.MessageSnackBar?.Dismiss();
            this.MessageSnackBar = null;

            base.DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitMealRequestFlow();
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
                this.WeakMealRequestViewController.TryGetTarget(out MealRequestViewController mealRequestViewController);

                var categoryName = mealRequestViewController?.MealMenuModel?.MenuCategories?.ElementAtOrDefault((int)section)?.Name;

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
                var item = mealRequestViewController?.MealMenuModel?.MenuCategories?.ElementAtOrDefault(section)?.CategoryItems?.ElementAtOrDefault(row);

                UITableViewCell tableCell = tableView.DequeueReusableCell("MenuItemUITableViewCell");

                if (tableCell is MenuItemUITableViewCell menuItemUITableViewCell && item != null)
                {
                    menuItemUITableViewCell.UpdateContent(item);
                }

                return tableCell;
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                this.WeakMealRequestViewController.TryGetTarget(out MealRequestViewController mealRequestViewController);

                return mealRequestViewController?.MealMenuModel?.MenuCategories?.Count() ?? 0;
            }

            public override nint RowsInSection(UITableView tableView, nint section)
            {
                this.WeakMealRequestViewController.TryGetTarget(out MealRequestViewController mealRequestViewController);

                var category = mealRequestViewController?.MealMenuModel?.MenuCategories?.ElementAtOrDefault((int)section);

                return category?.CategoryItems?.Count() ?? 0;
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
                mealRequestViewController?.HandleMealItemSelected(indexPath.Section,indexPath.Row);

                tableView.DeselectRow(indexPath, false);
            }
        }
    }
}