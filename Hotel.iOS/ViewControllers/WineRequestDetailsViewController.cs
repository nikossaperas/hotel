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
    public partial class WineRequestDetailsViewController : UIViewController, IDisposableViewController
    {
        private WineRequest WineRequest { get; set; }
        private IOnDismissedListener DismissedListener { get; set; }

        public WineRequestDetailsViewController(IntPtr handle) : base(handle)
        {

        }

        public static WineRequestDetailsViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.WineRequestDetailsViewController.ToString()) is WineRequestDetailsViewController wineRequestDetailsViewController))
                return null;

            wineRequestDetailsViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            wineRequestDetailsViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            wineRequestDetailsViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.90);

            return wineRequestDetailsViewController;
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
            this.WineRequestDetailsTableView.AllowsSelection = false;
        }

        private void UpdateBasketView()
        {
            if (WineRequest.BasketItems.Count() == 0)
            {
                this.DismissViewController(false, null);
            }

            this.WineRequestDetailsTableView.Source = new WineRequestDetailsBasketItemsTableViewSource(this.WineRequest);
            this.WineRequestDetailsTableView.ReloadData();
        }

        public void Activated()
        {
            UpdateBasketView();
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.WineRequestDetailsCloseUIButton.TouchUpInside += CloseUIButton_TouchUpInside;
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
            this.WineRequestDetailsCloseUIButton.TouchUpInside -= CloseUIButton_TouchUpInside;

            this.WineRequest = null;
            this.WineRequestDetailsTableView.Source = null;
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

        public void Set(WineRequest wineRequest, IOnDismissedListener dismissedListener)
        {
            this.WineRequest = wineRequest;
            this.DismissedListener = dismissedListener;
        }

        public override void DismissViewController(bool animated, Action completionHandler)
        {
            DisposeSubscriptions();
            this.DismissedListener?.OnDismissed();
            this.DismissedListener = null;
            base.DismissViewController(animated, completionHandler);
        }

        private class WineRequestDetailsBasketItemsTableViewSource : UITableViewSource
        {
            private WineRequest WineRequest { get; set; }
            private List<BarBasketProduct> BasketItems { get; set; }

            public WineRequestDetailsBasketItemsTableViewSource(WineRequest wineRequest)
            {
                this.WineRequest = wineRequest;
                this.BasketItems = this.WineRequest.BasketItems.Values.Select(i => WineRequestBasketItemModelsFactory.FromWineRequestBasketItemModel(i)).ToList();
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

                tableCell = tableView.DequeueReusableCell("WineRequestDetailsItemTableViewCell");
                BarBasketProduct item = this.BasketItems.ElementAtOrDefault(indexPath.Row);

                if (tableCell is WineRequestDetailsItemTableViewCell breakfastRequestDetailsItemTableViewCell && item != null)
                {
                    breakfastRequestDetailsItemTableViewCell.UpdateContent(item);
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
                return GetRowsCount();
            }
        }
    }
}
