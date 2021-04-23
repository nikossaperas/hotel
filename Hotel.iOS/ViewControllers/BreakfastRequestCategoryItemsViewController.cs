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
using Microsoft.AppCenter.Analytics;

namespace Hotel.iOS
{
    public partial class BreakfastRequestCategoryItemsViewController : AbstractViewController
    {
        public string CategoryId { get; set; }
        private string ItemId { get; set; }
        private DatabaseReference FirebaseBreakfastMenuVersionReference { get; set; }
        private nuint? FirebaseBreakfastMenuVersionReferenceObserver { get; set; }
        private IDisposable CloseButtonClickObesrvable { get; set; }
        private IDisposable RemoveButtonClickObservable {get;set;}
        private IDisposable AddButtonClickObservable { get; set; }
        private IDisposable AddToMyBreakfastClickObservable { get; set; }
        private IDisposable BasketSubscription { get; set; }
        private UILabel BasketItemsCountBadgeUILabel { get; set; }
        private IDisposable GoToBasketClickObservable { get; set; }
        private CancellationTokenSource GetMenuCTS { get; set; }
        private TTGSnackbar MessageSnackBar { get; set; }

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

            this.BasketItemsCountBadgeUILabel = new UILabel()
            {
                Frame = new CoreGraphics.CGRect(44, 0, 22, 22)
            };
            this.BasketItemsCountBadgeUILabel.BackgroundColor = UIColor.Red;
            this.BasketItemsCountBadgeUILabel.Layer.MasksToBounds = true;
            this.BasketItemsCountBadgeUILabel.Layer.CornerRadius = 11;

            this.BasketItemsCountBadgeUILabel.TextAlignment = UITextAlignment.Center;
            this.BasketItemsCountBadgeUILabel.TextColor = UIColor.White;

            this.BasketButton.AddSubview(this.BasketItemsCountBadgeUILabel);
            this.BasketButton.BringSubviewToFront(this.BasketItemsCountBadgeUILabel);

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

        private void InitFlow()
        {
            BreakfastMenuItemFlatModel category = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.CategoryId && i.IsCategory);
            
            if (category == null || ServicesProvider.BreakfastRequestBasket.IsBreakfastRequestCompleted)
            {               
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                return;
            }

            this.BreakfastRequestCategoryItemsUITableView.Source = new BreakfastCategoryItemsTableViewSource(ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().Where(i=>i.CategoryId == category.Id).Select(i=>i.GetCopy()).ToList(), ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion());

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
                    string jsonResult = await iOSUtils.GetJson(Urls.GetBreakfastMenuUrl(), this.GetMenuCTS.Token, null);
                    if (!string.IsNullOrEmpty(jsonResult))
                    {
                        BreakfastMenu breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(jsonResult);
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

                string currentMenuVersion = existingSource.GetMenuVersion();

                if (currentMenuVersion != menu.Version)
                {
                    existingSource.SetModel(categoryItems);
                    existingSource.SetModelVersion(menu.Version);
                    this.BreakfastRequestCategoryItemsUITableView?.ReloadData();

                    //Show Snackbar!
                    this.MessageSnackBar = new TTGSnackbar(iOSConstants.BreakfastRequestMenuUpdated)
                    {
                        Duration = TimeSpan.FromSeconds(4),
                        BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                    };
                    this.MessageSnackBar.Show();
                }
            }
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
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

            //GoToBasketClick Observable
            this.GoToBasketClickObservable = this.GoToBasketClickObservable ?? Observable.FromEventPattern(
                   handler => this.BasketButton.TouchUpInside += handler,
                   handler => this.BasketButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration / 2)))
               .SelectMany(x => x.Take(1))
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe(onNext:
                   (obj) => {

                       //Goto BreakfastRequestBasketiewController
                       var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                       if (currentNavigationController.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString())
                       {
                           var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BreakfastRequestBasketViewController.ToString());

                           (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                       }

                   });

            //Bind Bottom Sheet Dialog Subscriptions
            this.CloseButtonClickObesrvable = CloseButtonClickObesrvable ?? Observable.FromEventPattern(
                    handler => this.CloseButton.TouchUpInside += handler,
                    handler => this.CloseButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext:(obj)=> {
                    HideBottomSheetDialogView();
                });

            this.RemoveButtonClickObservable = RemoveButtonClickObservable ?? Observable.FromEventPattern(
                   handler => this.RemoveButton.TouchUpInside += handler,
                   handler => this.RemoveButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsNormalDuration)))
               .SelectMany(x => x.Take(1))
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe(onNext: (obj) => {

                   //Remove Button Logic
                   int currentCount = int.Parse(this.QuantityLabel.Text);
                   int newCount = currentCount - 1;
                   if (newCount < 0)
                   { }
                   else if (newCount == 0)
                   {
                       this.QuantityLabel.Text = newCount.ToString();
                       this.AddToBreakfastButton.SetTitle(iOSConstants.RemoveFromMyBreakfast,UIControlState.Normal);
                   }
                   else
                   {
                       this.QuantityLabel.Text = (--currentCount).ToString();
                   }
               });

            this.AddButtonClickObservable = AddButtonClickObservable ?? Observable.FromEventPattern(
                  handler => this.AddButton.TouchUpInside += handler,
                  handler => this.AddButton.TouchUpInside -= handler)
              .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsNormalDuration)))
              .SelectMany(x => x.Take(1))
              .SubscribeOn(TaskPoolScheduler.Default)
              .ObserveOn(SynchronizationContext.Current)
              .Subscribe(onNext: (obj) => {

                  //Add Button Logic
                  int currentCount = int.Parse(this.QuantityLabel.Text);
                  this.AddToBreakfastButton.SetTitle(iOSConstants.AddToMyBreakfast,UIControlState.Normal);
                  this.QuantityLabel.Text = (++currentCount).ToString();
              });

            this.AddToMyBreakfastClickObservable = AddToMyBreakfastClickObservable ?? Observable.FromEventPattern(
                 handler => this.AddToBreakfastButton.TouchUpInside += handler,
                 handler => this.AddToBreakfastButton.TouchUpInside -= handler)
             .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsNormalDuration)))
             .SelectMany(x => x.Take(1))
             .SubscribeOn(TaskPoolScheduler.Default)
             .ObserveOn(SynchronizationContext.Current)
             .Subscribe(onNext: (obj) => {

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

             });


            base.BindSubscriptions();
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

            this.MessageSnackBar?.Dismiss();
            this.MessageSnackBar = null;

            //Menu Version Change Listener Subscription
            if (this.FirebaseBreakfastMenuVersionReferenceObserver != null)
                this.FirebaseBreakfastMenuVersionReference?.RemoveObserver((nuint)FirebaseBreakfastMenuVersionReferenceObserver);

            this.FirebaseBreakfastMenuVersionReferenceObserver = null;
            this.FirebaseBreakfastMenuVersionReference = null;

            //Dispose Basket Subscription
            this.BasketSubscription?.Dispose();
            this.BasketSubscription = null;

            //Dispose GoToBasket Subscription
            this.GoToBasketClickObservable?.Dispose();
            this.GoToBasketClickObservable = null;

            //Dispose Bottom Sheet Dialog Subscriptions
            this.CloseButtonClickObesrvable?.Dispose();
            this.CloseButtonClickObesrvable = null;

            this.AddButtonClickObservable?.Dispose();
            this.AddButtonClickObservable = null;

            this.RemoveButtonClickObservable?.Dispose();
            this.RemoveButtonClickObservable = null;

            this.AddToMyBreakfastClickObservable?.Dispose();
            this.AddToMyBreakfastClickObservable = null;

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
                this.MessageSnackBar = new TTGSnackbar(iOSConstants.CategoryItemNotAvailiable)
                {
                    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds/2),
                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                };
                this.MessageSnackBar.Show();
            }            
        }

        private void ShowBottomSheetDialogView()
        {
            BreakfastMenuItemFlatModel item = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.ItemId);

            if (item == null)
                return;

            //Set the title
            this.ItemTitleLabel.Text = item.Title;

            //Set the image
            ImageService.Instance.LoadUrl(Urls.GetBreakfastImageUrl(item.Image, UIHelpers.GetPixelsFromPoints(UIHelpers.GetBreakfastImageWidth()), UIHelpers.GetPixelsFromPoints(UIHelpers.GetBreakfastImageHeight())))
               .Retry(Constants.ImageRetryAttempts)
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

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                var tableCell = tableView.DequeueReusableCell("BreakfastRequestCategoryItemsTableViewCell");

                tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

                int itemOneIndex = indexPath.Row * 2;
                int itemTwoIndex = itemOneIndex + 1;

                BreakfastMenuItemFlatModel modelOneItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemOneIndex] : null;
                BreakfastMenuItemFlatModel modelTwoItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemTwoIndex] : null;

                if (tableCell is BreakfastRequestCategoryItemsTableViewCell breakfastRequestCategoryItemsTableViewCell)
                {
                    breakfastRequestCategoryItemsTableViewCell.MakeLayout();
                    breakfastRequestCategoryItemsTableViewCell.UpdateContent(modelOneItem,modelTwoItem);
                    breakfastRequestCategoryItemsTableViewCell.SetClickListener(new CategoryItemClickListener());
                    breakfastRequestCategoryItemsTableViewCell.BindSubscriptions();
                }

                return tableCell;
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return (int)Math.Ceiling((decimal)this.BreakfastCategoryItemsModels.Count / 2);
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
            Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(BreakfastRequestCategoryItemsViewController));
            base.Dispose(disposing);
        }
    }
}
