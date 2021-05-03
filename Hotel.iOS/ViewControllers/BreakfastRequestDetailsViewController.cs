using Foundation;
using System;
using System.Reactive.Linq;
using UIKit;
using Hotel.iOS.Helpers;
using System.Linq;
using System.Collections.Generic;
using Hotel.iOS.Interfaces;
using Framework.Models;
using Hotel.iOS.Factories;
namespace Hotel.iOS
{
	public partial class BreakfastRequestDetailsViewController : UIViewController,IDisposableViewController
	{
        private BreakfastRequest BreakfastRequest { get; set; }
        private IOnDismissedListener DismissedListener { get; set; }

        public BreakfastRequestDetailsViewController (IntPtr handle) : base (handle)
		{
		}

        public static BreakfastRequestDetailsViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BreakfastRequestDetailsViewController.ToString()) is BreakfastRequestDetailsViewController breakfastRequestDetailsViewController))
                return null;

            breakfastRequestDetailsViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            breakfastRequestDetailsViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            breakfastRequestDetailsViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.90);

            return breakfastRequestDetailsViewController;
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
            this.BreakfastRequestDetailsUITableView.AllowsSelection = false;
        }

        private void UpdateBasketView()
        {
            if (BreakfastRequest.BasketItems.Count() == 0)
            {
                this.DismissViewController(false, null);
            }

            this.BreakfastRequestDetailsUITableView.Source = new BreakfastRequestDetailsBasketItemsTableViewSource(this.BreakfastRequest);
            this.BreakfastRequestDetailsUITableView.ReloadData();
        }

        public void Activated()
        {
            UpdateBasketView();
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.BreakfastRequestDetailsCloseUIButton.TouchUpInside += CloseUIButton_TouchUpInside;
        }

        private void CloseUIButton_TouchUpInside(object sender, EventArgs e)
        {
            this.DismissViewController(true, null);
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {
            this.BreakfastRequestDetailsCloseUIButton.TouchUpInside -= CloseUIButton_TouchUpInside;

            this.BreakfastRequest = null;
            this.BreakfastRequestDetailsUITableView.Source = null;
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

        public void Set(BreakfastRequest BreakfastRequest, IOnDismissedListener dismissedListener)
        {
            this.BreakfastRequest = BreakfastRequest;
            this.DismissedListener = dismissedListener;
        }

        public override void DismissViewController(bool animated, Action completionHandler)
        {
            DisposeSubscriptions();
            this.DismissedListener?.OnDismissed();
            this.DismissedListener = null;
            base.DismissViewController(animated, completionHandler);
        }

        private class BreakfastRequestDetailsBasketItemsTableViewSource : UITableViewSource
        {
            private BreakfastRequest BreakfastRequest { get; set; }
            private List<BreakfastMenuItemFlatModel> BasketItems { get; set; }

            public BreakfastRequestDetailsBasketItemsTableViewSource(BreakfastRequest BreakfastRequest)
            {
                this.BreakfastRequest = BreakfastRequest;
                this.BasketItems = this.BreakfastRequest.BasketItems.Values.Select(i => BreakfastRequestBasketItemModelsFactory.ToBreakfastMenuItemFlatModel(i)).ToList();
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
                UITableViewCell tableCell;
               
                //Request Item Cell
                if (indexPath.Row < GetRowsCount())
                {
                    tableCell = tableView.DequeueReusableCell("BreakfastRequestDetailsItemTableViewCell");
                    BreakfastMenuItemFlatModel item = this.BasketItems.ElementAtOrDefault(indexPath.Row);

                    if (tableCell is BreakfastRequestDetailsItemTableViewCell breakfastRequestDetailsItemTableViewCell && item != null)
                    {
                        breakfastRequestDetailsItemTableViewCell.UpdateContent(item);
                    }
                }
                //Footer Cell
                else
                {
                    tableCell = tableView.DequeueReusableCell("BreakfastRequestDetailsItemFooterTableViewCell");
                    if (tableCell is BreakfastRequestDetailsItemFooterTableViewCell footerUITableViewCell)
                    {
                        footerUITableViewCell.UpdateContent(this.BreakfastRequest.Notes);
                    }
                }               

                return tableCell;
            }

            private int GetRowsCount()
            {
               return this.BasketItems.Count();
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableView, nint section)
            {
                var tableFooterCellItem = 1;

                return GetRowsCount() + tableFooterCellItem;
            }            
        }
    }
}
