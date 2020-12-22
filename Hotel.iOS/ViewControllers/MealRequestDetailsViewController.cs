using Foundation;
using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using UIKit;
using Hotel.iOS.Helpers;
using System.Linq;
using System.Collections.Generic;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Factories;

namespace Hotel.iOS
{
    public partial class MealRequestDetailsViewController : UIViewController, IDisposableViewController
    {        
        private IDisposable CloseClickObservable { get; set; }
        private MealRequest MealRequest { get; set; }
        private IOnDismissedListener DismissedListener { get; set; }

        public MealRequestDetailsViewController (IntPtr handle) : base (handle)
        {

        }

        public static MealRequestDetailsViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MealRequestDetailsViewController.ToString()) is MealRequestDetailsViewController mealRequestDetailsViewController))
                return null;

            mealRequestDetailsViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            mealRequestDetailsViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            mealRequestDetailsViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.90);

            return mealRequestDetailsViewController;
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            UpdateBasketView();
            BindSubscriptions();
        }

        private void Initialize()
        {
            this.MealRequestDetailsBasketItemsUITableView.AllowsSelection = false;
        }

        private void UpdateBasketView()
        {
            if (MealRequest.BasketItems.Count() == 0)
            {
                this.DismissViewController(false, null);
            }
            
            this.MealRequestDetailsBasketItemsUITableView.Source = new MealRequestDetailsBasketItemsTableViewSource(this.MealRequest);
            this.MealRequestDetailsBasketItemsUITableView.ReloadData();
        }

        public void Activated()
        {
            UpdateBasketView();
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.CloseClickObservable = this.CloseClickObservable ?? Observable.FromEventPattern(
                  handler => this.CloseUIButton.TouchUpInside += handler,
                  handler => this.CloseUIButton.TouchUpInside -= handler)
              .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
              .SelectMany(x => x.Take(1))
              .SubscribeOn(TaskPoolScheduler.Default)
              .ObserveOn(SynchronizationContext.Current)
              .Subscribe(onNext: (obj) =>
              {                  
                  this.DismissViewController(true, null);
              });
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {
            this.CloseClickObservable?.Dispose();
            this.CloseClickObservable = null;
            this.MealRequest = null;
            this.MealRequestDetailsBasketItemsUITableView.Source = null;
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public void Show()
        {
            var currentNavigationController = UIHelpers.GetCurrentNavigationController();

            if (currentNavigationController == null)
                return;
                       
            currentNavigationController.PresentViewController(this, true, null);            
        }

        public void Set(MealRequest mealRequest,IOnDismissedListener dismissedListener)
        {
            this.MealRequest = mealRequest;
            this.DismissedListener = dismissedListener;           
        }

        public override void DismissViewController(bool animated, Action completionHandler)
        {
            DisposeSubscriptions();
            this.DismissedListener?.OnDismissed();
            this.DismissedListener = null;
            base.DismissViewController(animated, completionHandler);
        }
         
        private class MealRequestDetailsBasketItemsTableViewSource : UITableViewSource
        {           
            private MealRequest MealRequest { get; set; }
            private List<MealMenuItemFlatModel> BasketItems { get; set; }

            public MealRequestDetailsBasketItemsTableViewSource(MealRequest mealRequest)
            {                
                this.MealRequest = mealRequest;
                this.BasketItems = this.MealRequest.BasketItems.Values.Select(i => MealRequestBasketItemModelsFactory.ToMealMenuItemFlatModel(i)).ToList();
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

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                var basketCount = this.BasketItems.Count();      

                UITableViewCell tableCell;
                //Header Cell
                if (indexPath.Row == 0)
                {
                    tableCell = tableView.DequeueReusableCell("MealRequestBasketItemHeaderUITableViewCell");
                    if (tableCell is MealRequestBasketItemHeaderUITableViewCell menuItemHeaderUIRableViewcell)
                    {
                        menuItemHeaderUIRableViewcell.UpdateContent(true, this.MealRequest.HaveOnRestaurant);
                    }
                }
                //Footer Cell
                else if (indexPath.Row == basketCount + 1)
                {
                    tableCell = tableView.DequeueReusableCell("MealRequestBasketItemFooterUITableViewCell");
                    if (tableCell is MealRequestBasketItemFooterUITableViewCell footerUITableViewCell)
                    {
                        footerUITableViewCell.UpdateContent(viewmode:true,total:this.MealRequest.Total);
                    }
                }
                //Basket Item Cell
                else
                {
                    tableCell = tableView.DequeueReusableCell("MealRequestBasketItemsUITableViewCell");
                    var item = this.BasketItems.ElementAtOrDefault(indexPath.Row - 1);
                    
                    if (tableCell is MealRequestBasketItemsUITableViewCell menuItemUITableViewCell && item != null)
                    {
                        menuItemUITableViewCell.UpdateContent(item,viewMode:true);
                    }
                }

                return tableCell;
            }
                        
            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableView, nint section)
            {
                var basketCount = this.BasketItems.Count();

                var tableHeaderCellItem = 1;

                var tableFooterCellItem = 1;

                return basketCount + tableHeaderCellItem + tableFooterCellItem;
            }

            public override nfloat GetHeightForRow(UITableView tableView, NSIndexPath indexPath)
            {
                var basketCount = this.BasketItems.Count();

                //HeaderHeight 
                if (indexPath.Row == 0)
                {
                    return UIHelpers.GetBasketHeaderCellHeight();
                }
                //Footer Height
                if (indexPath.Row == basketCount + 1)
                {
                    return UIHelpers.GetBasketFooterCellHeight();
                }
                //Cell Height
                else
                {
                    var item = this.BasketItems.ElementAtOrDefault(indexPath.Row - 1);

                    var notesHeight = 0.0f;
                    if (!string.IsNullOrEmpty(item.Notes))
                    {
                        var totalLines = item.Notes.Split('#', StringSplitOptions.RemoveEmptyEntries).ToList().Count();
                        notesHeight = (float)UIHelpers.GetHeightForLabel() * totalLines;
                    }

                    return UIHelpers.GetBasketItemCellHeight() + notesHeight;
                }
            }           
        }
    }
}