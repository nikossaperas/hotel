using System;
using System.Linq;
using System.Threading.Tasks;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using UIKit;
using Xamarin.Essentials;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class WineRequestBasketViewController : AbstractViewController
    {
        private ClickRegulator OrderSubmitClickRegulator;
        private IDisposable BasketSubscription;
        private WineRequest WineRequest;

        public WineRequestBasketViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            this.OrderItemsTableView.AllowsSelection = false;
            this.SendOrderButton.Layer.CornerRadius = 4;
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
            if (ServicesProvider.WineRequestBasket.IsWineRequestCompleted)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            var basketCount = ServicesProvider.WineRequestBasket.GetBasketCount();
            if (basketCount == 0)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            this.SendOrderActivityIndicator.Hidden = true;

            this.OrderItemsTableView.Source = new WineRequestBasketItemsTableViewSource();
            this.OrderItemsTableView.ReloadData();

            this.OrderTotalLabel.Text = $"Total {Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal())} €";
        }

        public override void BindSubscriptions()
        {
            this.OrderSubmitClickRegulator = new ClickRegulator();

            this.SendOrderButton.TouchUpInside += SendOrderButton_TouchUpInside;

            this.BasketSubscription?.Dispose();
            this.BasketSubscription = ServicesProvider.WineRequestBasket.Notifications.Subscribe(onNext: (obj) =>
            {
                UpdateBasketView();
            });

            base.BindSubscriptions();
        }

        private void SendOrderButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.OrderSubmitClickRegulator.GetAndSet(nameof(SendOrderButton_TouchUpInside)))
                return;

            SubmitWineOrder();
        }

        private void UpdateBasketView()
        {
            if (ServicesProvider.WineRequestBasket.GetBasketCount() == 0)
            {
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
            }
            else
            {

            }
        }

        private void SubmitWineOrder()
        {
            this.SendOrderActivityIndicator.Hidden = false;
            this.SendOrderActivityIndicator.StartAnimating();

            //Get the Wine Menu
        }

        public override void DisposeSubscriptions()
        {
            this.SendOrderButton.TouchUpInside -= SendOrderButton_TouchUpInside;
            base.DisposeSubscriptions();
        }

        private class WineRequestBasketItemsTableViewSource : UITableViewSource
        {
            public WineRequestBasketItemsTableViewSource()
            {
                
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
                UITableViewCell tableCell = tableView.DequeueReusableCell("WineRequestBasketOrderItemTableViewCell");
                var item = ServicesProvider.WineRequestBasket.GetBasketItems().ElementAtOrDefault(indexPath.Row);

                if (tableCell is WineRequestBasketOrderItemTableViewCell wineItemUITableViewCell && item != null)
                {
                    wineItemUITableViewCell.UpdateContent(item);
                    wineItemUITableViewCell.BindSubscriptions();
                }               

                return tableCell;
            } 

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableView, nint section)
            {
                var basketCount = ServicesProvider.WineRequestBasket.GetBasketItems().Select(x => x.Id).Count();
                 
                return basketCount;
            }            
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(WineRequestBasketViewController));
            base.Dispose(disposing);
        }
    }
}
