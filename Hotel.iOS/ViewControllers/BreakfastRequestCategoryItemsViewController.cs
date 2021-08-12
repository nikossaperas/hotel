using System;
using System.Linq;
using Foundation;
using Hotel.iOS.Helpers;
using Framework.Models;
using UIKit;
using System.Collections.Generic;
using Hotel.iOS.Interfaces;
using Microsoft.AppCenter.Crashes;
using System.Reactive.Linq;
using Framework.Common;
using System.Reactive.Concurrency;
using System.Threading;
using FFImageLoading;
using Framework.Helpers;
using Xamarin.Essentials;
using Firebase.Database;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TTGSnackBar;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Analytics;

namespace Hotel.iOS
{
    public partial class BreakfastRequestCategoryItemsViewController : AbstractViewController
    {
        public string CategoryId { get; set; }
        private string ItemId { get; set; }
        private DatabaseReference FirebaseBreakfastMenuVersionReference { get; set; }
        private nuint? FirebaseBreakfastMenuVersionReferenceObserver { get; set; }  
        private IDisposable BasketSubscription { get; set; }
        private UILabel BasketItemsCountBadgeUILabel { get; set; }        
        private CancellationTokenSource GetMenuCTS { get; set; }        

        public BreakfastRequestCategoryItemsViewController (IntPtr handle) : base (handle)
		{

		}

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.AddToBreakfastButton.Layer.CornerRadius = 4;
            
            //Make the item image round
            this.ItemImageView.Layer.CornerRadius = this.ItemImageView.Frame.Size.Height/2;
            this.ItemImageView.Layer.MasksToBounds = false;
            this.ItemImageView.ClipsToBounds = true;
            this.ItemImageView.ContentMode = UIViewContentMode.ScaleAspectFill;

            //Set the Basket Button
            this.BasketButton.ImageEdgeInsets = new UIEdgeInsets(11, 11, 11, 11);
            this.BasketButton.Layer.CornerRadius = this.BasketButton.Frame.Size.Height/2;

            //Set Corner Radious on the dialog sheet
            this.BottomSheetDialogView.ClipsToBounds = true;
            this.BottomSheetDialogView.Layer.CornerRadius = 4;
            this.BottomSheetDialogView.Layer.MaskedCorners = CoreAnimation.CACornerMask.MaxXMinYCorner|CoreAnimation.CACornerMask.MinXMinYCorner;
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            BreakfastMenuItemFlatModel category = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.CategoryId && i.IsCategory);
            if (category == null)
                return;

            this.Title = category.Title;
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            if(this.IsMovingFromParentViewController)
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

            this.BasketButton.AddSubview(this.BasketItemsCountBadgeUILabel);
            this.BasketButton.BringSubviewToFront(this.BasketItemsCountBadgeUILabel);

            BreakfastMenuItemFlatModel category = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.CategoryId && i.IsCategory);
            
            if (category == null || ServicesProvider.BreakfastRequestBasket.IsBreakfastRequestCompleted)
            {               
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                return;
            }

            this.BreakfastRequestCategoryItemsUITableView.Source = new BreakfastCategoryItemsTableViewSource(ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().Where(i=>i.CategoryId == category.Id).Select(i=>i.GetCopy()).ToList(), ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion());
            this.BreakfastRequestCategoryItemsUITableView.ReloadData();

            HideBottomSheetDialogView();

            UpdateBasketView();

            CreateBreakfastMenuVersionSubscriptions();
        }

        private void CreateBreakfastMenuVersionSubscriptions()
        {
            if (this.FirebaseBreakfastMenuVersionReferenceObserver != null)
                this.FirebaseBreakfastMenuVersionReference?.RemoveObserver((nuint)FirebaseBreakfastMenuVersionReferenceObserver);

            this.FirebaseBreakfastMenuVersionReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetBreakfastMenuVersionUrl());

            this.FirebaseBreakfastMenuVersionReferenceObserver = this.FirebaseBreakfastMenuVersionReference.ObserveEvent(DataEventType.Value, snapshot =>
            {
                string latestMenuVersion = snapshot.GetValue()?.ToString();
                HandleBreakfastMenuVersion(latestMenuVersion);
            });
        }

        public void HandleBreakfastMenuVersion(string newVersion)
        {
            string currentVersion = (this.BreakfastRequestCategoryItemsUITableView?.Source as BreakfastCategoryItemsTableViewSource)?.GetMenuVersion();

            if (!string.IsNullOrEmpty(newVersion) && currentVersion != newVersion)
            {
                //Make an Async call to get the model from the server
                Task.Run(async () =>
                {
                    this.GetMenuCTS = new CancellationTokenSource();
                    string menuJsonString = await iOSUtils.GetJson(Urls.GetBreakfastMenuUrl(), this.GetMenuCTS.Token, null);
                    if (!string.IsNullOrEmpty(menuJsonString))
                    {
                        ServicesProvider.Cache.Set(Enums.CacheItem.BreakfastMenu.ToString(), menuJsonString, TimeSpan.MaxValue);

                        BreakfastMenu breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(menuJsonString);
                        InvokeOnMainThread(() => {
                            HandleBreakfstMenuModel(breakfastMenuModel, null);
                        });
                    }
                    else
                    {
                        InvokeOnMainThread(() => {
                            HandleBreakfstMenuModel(null, iOSConstants.GeneralErrorMessage);
                        });
                    }
                });
            }
        }

        private void HandleBreakfstMenuModel(BreakfastMenu menu,string message)
        {
            if (menu != null && string.IsNullOrEmpty(message))
            {
                ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);
                ServicesProvider.BreakfastRequestBasket.UpdateBasketItemsFromLatestMenu();

                List<BreakfastMenuItemFlatModel> categoryItems = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu()?
                    .Where(i => i.IsCategory == false && i.CategoryId == this.CategoryId)?
                    .Select(i => i.GetCopy())?.ToList();

                BreakfastCategoryItemsTableViewSource existingSource = this.BreakfastRequestCategoryItemsUITableView?.Source as BreakfastCategoryItemsTableViewSource;

                if (existingSource == null)
                    return;

                string newCategoryVersion = menu.MenuCategories.FirstOrDefault(c => c.Id == this.CategoryId)?.Version;
                string currentCategoryVersion = existingSource.GetCategoryVersion();

                if (string.IsNullOrEmpty(newCategoryVersion) || string.IsNullOrEmpty(currentCategoryVersion))
                    return;

                if (currentCategoryVersion != newCategoryVersion)
                {
                    existingSource.SetModel(categoryItems);
                    existingSource.SetModelVersion(menu.Version);
                    this.BreakfastRequestCategoryItemsUITableView?.ReloadData();

                    //Show Snackbar!
                    TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.BreakfastRequestMenuUpdated)
                    {
                        Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    messageSnackBar.Show();
                }
            }
        }

        public override void BindSubscriptions()
        {
            //Create Basket subscription
            this.BasketSubscription?.Dispose();
            this.BasketSubscription = ServicesProvider.BreakfastRequestBasket.GetObservable().
             SubscribeOn(TaskPoolScheduler.Default)
            .ObserveOn(SynchronizationContext.Current)
            .Subscribe(onNext:
                 (obj) =>
                 {
                     MainThread.BeginInvokeOnMainThread(() =>
                     {
                         UpdateBasketView();
                     });
                 });

            //GoToBasketClick            
            this.BasketButton.TouchUpInside += BasketButton_TouchUpInside;

            //Bind Bottom Sheet Dialog Subscriptions           
            this.CloseButton.TouchUpInside += CloseButton_TouchUpInside;
            this.RemoveButton.TouchUpInside += RemoveButton_TouchUpInside;
            this.AddButton.TouchUpInside += AddButton_TouchUpInside;
            this.AddToBreakfastButton.TouchUpInside += AddToBreakfastButton_TouchUpInside; 

            base.BindSubscriptions();
        }

        private void BasketButton_TouchUpInside(object sender, EventArgs e)
        {
            //Goto BreakfastRequestBasketiewController
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();
            if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
            {
                var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BreakfastRequestBasketViewController.ToString());

                (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
            }
        }

        private void CloseButton_TouchUpInside(object sender, EventArgs e)
        {
            HideBottomSheetDialogView();
        }

        private void RemoveButton_TouchUpInside(object sender, EventArgs e)
        {
            //Remove Button Logic
            int currentCount = int.Parse(this.QuantityLabel.Text);
            int newCount = currentCount - 1;
            if (newCount < 0)
            { }
            else if (newCount == 0)
            {
                this.QuantityLabel.Text = newCount.ToString();
                this.AddToBreakfastButton.SetTitle(iOSConstants.RemoveFromMyBreakfast, UIControlState.Normal);
            }
            else
            {
                this.QuantityLabel.Text = (--currentCount).ToString();
            }
        }

        private void AddButton_TouchUpInside(object sender, EventArgs e)
        {
            //Add Button Logic
            int currentCount = int.Parse(this.QuantityLabel.Text);
            this.AddToBreakfastButton.SetTitle(iOSConstants.AddToMyBreakfast, UIControlState.Normal);
            this.QuantityLabel.Text = (++currentCount).ToString();
        }

        private void AddToBreakfastButton_TouchUpInside(object sender, EventArgs e)
        {
            int newItemQuantity = int.Parse(this.QuantityLabel.Text);

            if (newItemQuantity == 0)
            {
                ServicesProvider.BreakfastRequestBasket.RemoveItemFromBasket(this.ItemId);
            }
            else
            {
                BreakfastMenuItemFlatModel item = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.ItemId)?.GetCopy();
                item.Quantity = newItemQuantity;
                ServicesProvider.BreakfastRequestBasket.SetItemToBasket(item);
            }

            HideBottomSheetDialogView();
        }

        private void UpdateBasketView()
        {            
            int breakfastItemCount = ServicesProvider.BreakfastRequestBasket.GetBasketCount();
            if (breakfastItemCount == 0)
            {
                //Hide the basket
                this.BasketButton.Hidden = true;
                this.BasketItemsCountBadgeUILabel.Hidden = true;               
            }
            else
            {
                //Set the bakset items count		
                this.BasketButton.Hidden = false;
                this.BasketItemsCountBadgeUILabel.Hidden = false;
                this.BasketItemsCountBadgeUILabel.Text = breakfastItemCount.ToString();
            }
        }

        public override void DisposeSubscriptions()
        {
            //Dispose all click subscriptions on all cells!
            var totalRows = this.BreakfastRequestCategoryItemsUITableView.NumberOfRowsInSection(0);
            for(int i = 0; i < totalRows; i++)
            {
                try
                {                    
                    IDisposableTableCell disposableTableCell = this.BreakfastRequestCategoryItemsUITableView.CellAt(NSIndexPath.FromRowSection(i,0)) as IDisposableTableCell;
                    disposableTableCell?.DisposeSubscriptions();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }

            this.BasketButton.TouchUpInside -= BasketButton_TouchUpInside;
            this.CloseButton.TouchUpInside -= CloseButton_TouchUpInside;
            this.RemoveButton.TouchUpInside -= RemoveButton_TouchUpInside;
            this.AddButton.TouchUpInside -= AddButton_TouchUpInside;
            this.AddToBreakfastButton.TouchUpInside -= AddToBreakfastButton_TouchUpInside;

            //Cancel Get Menu 
            this.GetMenuCTS?.Cancel(true);
            this.GetMenuCTS = null;

            //Menu Version Change Listener Subscription
            if (this.FirebaseBreakfastMenuVersionReferenceObserver != null)
                this.FirebaseBreakfastMenuVersionReference?.RemoveObserver((nuint)FirebaseBreakfastMenuVersionReferenceObserver);

            this.FirebaseBreakfastMenuVersionReferenceObserver = null;
            this.FirebaseBreakfastMenuVersionReference = null;

            //Dispose Basket Subscription
            this.BasketSubscription?.Dispose();
            this.BasketSubscription = null;

            this.BasketItemsCountBadgeUILabel?.RemoveFromSuperview();
            this.BasketItemsCountBadgeUILabel?.Dispose();
            this.BasketItemsCountBadgeUILabel = null;

            HideBottomSheetDialogView();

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

        public void CategoryItemClicked(string itemId)
        {
            MainThread.BeginInvokeOnMainThread(async () => {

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
                    BreakfastMenuItemFlatModel item = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == itemId);
                    if (item == null)
                        return;

                    if (item.IsAvailable)
                    {
                        //Show the botom shit dialog fragment
                        this.ItemId = itemId;
                        ShowBottomSheetDialogView();
                    }
                    else
                    {
                        //Show Snackbar!
                        TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.CategoryItemNotAvailiable)
                        {
                            Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds / 2),
                            BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                        };
                        messageSnackBar.Show();
                    }
                }
            });
        }

        private void ShowBottomSheetDialogView()
        {
            BreakfastMenuItemFlatModel item = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.ItemId);

            if (item == null)
                return;

            //Set the title
            this.ItemTitleLabel.Text = item.Title;

            //Set the image
            int heightPixelsSize = UIHelpers.GetPixelsFromPoints(UIHelpers.GetBreakfastImageHeight());

            ImageService.Instance
               .LoadUrl(Urls.GetBreakfastImageUrl(item.Image, 0, heightPixelsSize)).Retry(Constants.ImageRetryAttempts).Retry(Constants.ImageRetryAttempts)
               .DownSample(0, heightPixelsSize)
               .FadeAnimation(true)
               .Into(this.ItemImageView);

            //Set the count
            int itemCount = ServicesProvider.BreakfastRequestBasket.GetBasketItems().FirstOrDefault(i => i.Id == this.ItemId)?.Quantity ?? 0;
            this.QuantityLabel.Text = itemCount == 0 ? "1" : itemCount.ToString();

            //Show the dialog
            this.BottomSheetBackgroundView.Hidden = false;

            UIView.Animate(0.3, () => {
                BreakfastRequestBottomSheetDialogViewHeightConstraint.Constant = 409;
                this.View.LayoutIfNeeded();
            });
        }

        private void HideBottomSheetDialogView()
        {
            this.ItemId = null;
            this.ItemImageView.Image = null;

            //ImageService.Instance.CancelWorkForView(this.ItemImageView);

            //Hide the dialog
            this.BottomSheetBackgroundView.Hidden = true;

            UIView.Animate(0.3, () => {

                BreakfastRequestBottomSheetDialogViewHeightConstraint.Constant = 0;
                this.View.LayoutIfNeeded();
            });
        }

        private class BreakfastCategoryItemsTableViewSource : UITableViewSource
        {
            private List<BreakfastMenuItemFlatModel> BreakfastCategoryItemsModels { get; set; }

            private string MenuVersion { get; set; }

            public BreakfastCategoryItemsTableViewSource(List<BreakfastMenuItemFlatModel> categoryItems,string menuVersion)
            {
                this.BreakfastCategoryItemsModels = categoryItems;
                this.MenuVersion = menuVersion;
            }

            public void SetModel(List<BreakfastMenuItemFlatModel> menuCategoryItems)
            {
                this.BreakfastCategoryItemsModels = menuCategoryItems;
            }

            public void SetModelVersion(string latestversion)
            {
                this.MenuVersion = latestversion;
            }

            public string GetMenuVersion()
            {
                return this.MenuVersion;
            }

            public string GetCategoryVersion()
            {
                return this.BreakfastCategoryItemsModels.FirstOrDefault()?.CategoryVersion ?? string.Empty;
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                //Request Item Cell
                if (indexPath.Row < GetRowsCount())
                {
                    var tableCell = tableView.DequeueReusableCell("BreakfastRequestCategoryItemsTableViewCell");

                    tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

                    int itemOneIndex = indexPath.Row * 2;
                    int itemTwoIndex = itemOneIndex + 1;

                    BreakfastMenuItemFlatModel modelOneItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemOneIndex] : null;
                    BreakfastMenuItemFlatModel modelTwoItem = itemTwoIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemTwoIndex] : null;

                    if (tableCell is BreakfastRequestCategoryItemsTableViewCell breakfastRequestCategoryItemsTableViewCell)
                    {
                        breakfastRequestCategoryItemsTableViewCell.MakeLayout();
                        breakfastRequestCategoryItemsTableViewCell.UpdateContent(modelOneItem, modelTwoItem);
                        breakfastRequestCategoryItemsTableViewCell.SetClickListener(new CategoryItemClickListener());
                        breakfastRequestCategoryItemsTableViewCell.BindSubscriptions();
                    }

                    return tableCell;
                }
                else
                {
                    //Footer Cell
                    var tableCell = tableView.DequeueReusableCell("BreakfastRequestCategoryItemsFooterTableViewCell");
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

            private int GetRowsCount()
            {
                return ((int)Math.Ceiling((decimal)this.BreakfastCategoryItemsModels.Count / 2));
            }
        }

        private class CategoryItemClickListener : IOnClickListener
        {
            public void OnClick(object input = null)
            {
                //Get current View controller
                var currentViewController = UIHelpers.GetCurrentViewController();
                if(currentViewController is BreakfastRequestCategoryItemsViewController breakfastRequestCategoryItemsViewController)
                {
                    breakfastRequestCategoryItemsViewController.CategoryItemClicked(input?.ToString());                    
                }                
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(BreakfastRequestCategoryItemsViewController));
            base.Dispose(disposing);
        }
    }
}
