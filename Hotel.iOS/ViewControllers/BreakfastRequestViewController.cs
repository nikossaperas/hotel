using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using Framework.Models;
using Hotel.iOS.Helpers;
using System.Threading.Tasks;
using UIKit;
using System.Threading;
using Framework.Helpers;
using Newtonsoft.Json;
using System.Reactive.Linq;
using Hotel.iOS.Interfaces;
using Microsoft.AppCenter.Crashes;
using Microsoft.AppCenter.Analytics;
using Hotel.iOS.Services;
using Microsoft.Maui.ApplicationModel;

namespace Hotel.iOS
{
    public partial class BreakfastRequestViewController : AbstractViewController
    {
        private DatabaseReference FirebaseBreakfastMenuVersionReference;
        private nuint? FirebaseBreakfastMenuVersionReferenceObserver;
        private CancellationTokenSource GetMenuCTS;
        private UILabel BasketItemsCountBadgeUILabel { get; set; }
        
        public BreakfastRequestViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.BreakfastRequestBasketButton.ImageEdgeInsets = new UIEdgeInsets(11, 11, 11, 11);
            this.BreakfastRequestBasketButton.Layer.CornerRadius = this.BreakfastRequestBasketButton.Frame.Size.Height/2;
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            this.Title = "Breakfast Request";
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

        private void InitFlow()
        {
            //Set the Basket Count Label
            this.BasketItemsCountBadgeUILabel = new UILabel(){Frame = new CoreGraphics.CGRect(44, 0, 22, 22)};
            this.BasketItemsCountBadgeUILabel.BackgroundColor = UIColor.Red;
            this.BasketItemsCountBadgeUILabel.Layer.MasksToBounds = true;
            this.BasketItemsCountBadgeUILabel.Layer.CornerRadius = 11;
            this.BasketItemsCountBadgeUILabel.TextAlignment = UITextAlignment.Center;
            this.BasketItemsCountBadgeUILabel.TextColor = UIColor.White;

            this.BreakfastRequestBasketButton.AddSubview(this.BasketItemsCountBadgeUILabel);
            this.BreakfastRequestBasketButton.BringSubviewToFront(this.BasketItemsCountBadgeUILabel);

            if (ServicesProvider.BreakfastRequestBasket.IsBreakfastRequestCompleted)
            {
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                return;
            }

            //Check the Breakfast Basket if there is a menu withinit
            //if yes create a source from this menu
            List<BreakfastMenuItemFlatModel> basketBreakfastMenu = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu();

            if (basketBreakfastMenu != null)
            {
                List<BreakfastMenuItemFlatModel> breakfastCategories = basketBreakfastMenu.Where(item => item.IsCategory).Select(item => item.GetCopy()).ToList();

                this.BreakfastRequestActivityIndicator.Hidden = true;
                this.BreakfastRequestActivityIndicator.StopAnimating();
                this.BreakfastRequestMessageLabel.Text = string.Empty;
                this.BreakfastRequestMessageLabel.Hidden = true;

                this.BreakfastCategoriesUITableView.Source = new BreakfastCategoriesTableViewSource(this, breakfastCategories, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion());

            }
            else if (basketBreakfastMenu == null || this.BreakfastCategoriesUITableView.Source == null)
            {
                this.BreakfastCategoriesUITableView.Source = new BreakfastCategoriesTableViewSource(this, new List<BreakfastMenuItemFlatModel>(), "InitNoVersion");

                this.BreakfastRequestActivityIndicator.Hidden = false;
                this.BreakfastRequestActivityIndicator.StartAnimating();
                this.BreakfastRequestMessageLabel.Text = iOSConstants.BreakfastRequestGettingMenu;
                this.BreakfastRequestMessageLabel.Hidden = false;
            }

            //Show/Hide the Basket button
            if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() == 0)
            {
                this.BreakfastRequestBasketButton.Hidden = true;
            }
            else
            {                
                this.BreakfastRequestBasketButton.Hidden = false;
                this.BasketItemsCountBadgeUILabel.Text = ServicesProvider.BreakfastRequestBasket.GetBasketCount().ToString();
            }

            CreateBreakfastMenuVersionSubscriptions();
        }

        private void CreateBreakfastMenuVersionSubscriptions()
        {
            if (this.FirebaseBreakfastMenuVersionReferenceObserver != null)
                this.FirebaseBreakfastMenuVersionReference?.RemoveObserver((nuint)FirebaseBreakfastMenuVersionReferenceObserver);

            this.FirebaseBreakfastMenuVersionReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetBreakfastMenuVersionUrl());

            this.FirebaseBreakfastMenuVersionReferenceObserver = this.FirebaseBreakfastMenuVersionReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                string latestMenuVersion = snapshot.GetValue().ToString();
                HandleBreakfastMenuVersion(latestMenuVersion);
            });
        }

        public void HandleBreakfastMenuVersion(string version)
        {
            bool fetchBreakfastMenu = false;

            //There is no adapter
            if (this.BreakfastCategoriesUITableView.Source == null)
            {
                fetchBreakfastMenu = true;
            }
            //There is an adapter but with not the current version
            else if ((this.BreakfastCategoriesUITableView.Source as BreakfastCategoriesTableViewSource)?.GetModelVersion() != version)
            {
                fetchBreakfastMenu = true;
            }
            //There is a BreakfastMenu in the Basket but with not the current version
            else if (ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion() != version)
            {
                fetchBreakfastMenu = true;
            }

            if (fetchBreakfastMenu)
            {
                Task.Run(async () =>
                {
                    this.GetMenuCTS = new CancellationTokenSource();
                    string jsonResult = await iOSUtils.GetJson(Urls.GetBreakfastMenuUrl(), this.GetMenuCTS.Token, null);
                    if (!string.IsNullOrEmpty(jsonResult))
                    {
                        BreakfastMenu breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(jsonResult);
                        MainThread.BeginInvokeOnMainThread(() => {

                            if (!UIHelpers.IsViewControllerVisible(this))
                                return;

                            HandleBreakfstMenuModel(breakfastMenuModel, null);
                        });                        
                    }
                    else
                    {
                        MainThread.BeginInvokeOnMainThread(() => {

                            if (!UIHelpers.IsViewControllerVisible(this))
                                return;

                            HandleBreakfstMenuModel(null, iOSConstants.GeneralErrorMessage);
                        });                        
                    }
                });
            }
        }

        private void HandleBreakfstMenuModel(BreakfastMenu menu, string message)
        {
            if (menu != null && string.IsNullOrEmpty(message))
            {
                ApplyModel(menu);
                //Hide the loader
                this.BreakfastRequestActivityIndicator.Hidden = true;
                this.BreakfastRequestActivityIndicator.StopAnimating();

                //Hide the message
                this.BreakfastRequestMessageLabel.Text = string.Empty;
                this.BreakfastRequestMessageLabel.Hidden = true;
            }
            else
            {
                //Hide the loader
                this.BreakfastRequestActivityIndicator.Hidden = true;
                this.BreakfastRequestActivityIndicator.StopAnimating();

                if ((this.BreakfastCategoriesUITableView.Source as BreakfastCategoriesTableViewSource)?.GetModelVersion() == "InitNoVersion")
                {
                    //Show the massage
                    this.BreakfastRequestMessageLabel.Text = message;
                    this.BreakfastRequestMessageLabel.Hidden = false;
                }               
            }
        }

        private void ApplyModel(BreakfastMenu menu)
        {
            ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);
            ServicesProvider.BreakfastRequestBasket.UpdateBasketItemsFromLatestMenu();

            List<BreakfastMenuItemFlatModel> menuFlatModel = new List<BreakfastMenuItemFlatModel>();
            menuFlatModel.AddRange(menu.ToBreakfastMenuItemFlatModels().Where(modelItem => modelItem.IsCategory).Select(i => i.GetCopy()));

            if (!(this.BreakfastCategoriesUITableView.Source is BreakfastCategoriesTableViewSource existingSource))
            {
                this.BreakfastCategoriesUITableView.Source = new BreakfastCategoriesTableViewSource(this, menuFlatModel, menu.Version);                
            }
            else
            {
                //The current Menu version has changed
                if (existingSource.GetModelVersion() != menu.Version)
                {
                    existingSource.SetModel(menuFlatModel);
                    existingSource.SetModelVersion(menu.Version);
                    this.BreakfastCategoriesUITableView.ReloadData();
                }
            }
        }

        public void HandleCategorySelected(int categoryIndex)
        {
            //Goto BreakfastRequestCategoryItemsViewController
            UIViewController currentNavigationController = UIHelpers.GetCurrentNavigationController();
            UIViewController targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BreakfastRequestCategoryItemsViewController.ToString());

            if (!(targetViewController is BreakfastRequestCategoryItemsViewController breakfastRequestCategoryItemsViewController))
                    return;

            string categoryId = (this.BreakfastCategoriesUITableView.Source as BreakfastCategoriesTableViewSource)?.GetModel()?.ElementAt(categoryIndex)?.Id;

            bool validCategoryId = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().Any(i=>i.Id == categoryId && i.IsCategory);

            if (string.IsNullOrEmpty(categoryId) || !validCategoryId)
                return;

            breakfastRequestCategoryItemsViewController.CategoryId = categoryId;

            (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
        }

        public override void BindSubscriptions()
        {
            this.BreakfastRequestBasketButton.TouchUpInside += BreakfastRequestBasketButton_TouchUpInside;
            base.BindSubscriptions();
        }

        private void BreakfastRequestBasketButton_TouchUpInside(object sender, EventArgs e)
        {
            //Goto BreakfastRequestBasketiewController
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();
            if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
            {
                UIViewController targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BreakfastRequestBasketViewController.ToString());

                (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }
        }

        public override void DisposeSubscriptions()
        {
            //Dispose all click subscriptions on all cells!
            var totalRows = this.BreakfastCategoriesUITableView.NumberOfRowsInSection(0);
            for (int i = 0; i < totalRows; i++)
            {
                try
                {
                    IDisposableTableCell disposableTableCell = this.BreakfastCategoriesUITableView.CellAt(NSIndexPath.FromRowSection(i, 0)) as IDisposableTableCell;
                    disposableTableCell?.DisposeSubscriptions();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }

            this.GetMenuCTS?.Cancel();
            this.GetMenuCTS = null;

            if (this.FirebaseBreakfastMenuVersionReferenceObserver != null)
                this.FirebaseBreakfastMenuVersionReference?.RemoveObserver((nuint)FirebaseBreakfastMenuVersionReferenceObserver);

            this.FirebaseBreakfastMenuVersionReferenceObserver = null;
            this.FirebaseBreakfastMenuVersionReference = null;

            this.BreakfastRequestBasketButton.TouchUpInside -= BreakfastRequestBasketButton_TouchUpInside;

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

        private class BreakfastCategoriesTableViewSource : UITableViewSource
        {
            private WeakReference<BreakfastRequestViewController> WeakBreakfastRequestViewController;
            private string MenuVersion;
            private List<BreakfastMenuItemFlatModel> MenuCategories;

            public BreakfastCategoriesTableViewSource(BreakfastRequestViewController breakfastRequestViewController, List<BreakfastMenuItemFlatModel> menuCtegories, string menuVersion)
            {
                this.WeakBreakfastRequestViewController = new WeakReference<BreakfastRequestViewController>(breakfastRequestViewController);
                this.MenuVersion = menuVersion;
                this.MenuCategories = menuCtegories;
            }

            public void SetModel(List<BreakfastMenuItemFlatModel> menuCategories)
            {
                this.MenuCategories = menuCategories;
            }

            public void SetModelVersion(string latestversion)
            {
                this.MenuVersion = latestversion;
            }

            public string GetModelVersion()
            {
                return this.MenuVersion;
            }

            public List<BreakfastMenuItemFlatModel> GetModel()
            {
                return this.MenuCategories;
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                if (indexPath.Row < GetRowsCount())
                {
                    var tableCell = tableView.DequeueReusableCell("BreakfastRequestCategoryItemTableViewCell");

                    tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

                    BreakfastMenuItemFlatModel categoryItem = this.MenuCategories?.ElementAtOrDefault(indexPath.Row);
                    if (tableCell is BreakfastRequestCategoryItemTableViewCell breakfastRequestCategoryItemTableViewCell && categoryItem != null)
                    {
                        breakfastRequestCategoryItemTableViewCell.MakeCardView();
                        breakfastRequestCategoryItemTableViewCell.UpdateContent(categoryItem);
                    }

                    tableCell.Tag = indexPath.Row;
                    return tableCell;
                }
                else
                {
                    //Footer Cell
                    var tableCell = tableView.DequeueReusableCell("BreakfastRequestCategoryItemFooterTableViewCell");
                    return tableCell;
                }               
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                int footerCell = 1;

                return GetRowsCount() + footerCell;
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakBreakfastRequestViewController.TryGetTarget(out BreakfastRequestViewController breakfastRequestViewController);
                breakfastRequestViewController?.HandleCategorySelected(indexPath.Row);

                tableView.DeselectRow(indexPath, false);
            }

            private int GetRowsCount()
            {
                return this.MenuCategories?.Count ?? 0;
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(BreakfastRequestViewController));
            base.Dispose(disposing);
        }
    }
}
