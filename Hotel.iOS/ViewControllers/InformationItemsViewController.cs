using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Framework.Models;
using Framework.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;
using Framework.Common;
using Microsoft.AppCenter.Analytics;

namespace Hotel.iOS
{
    public partial class InformationItemsViewController : AbstractViewController
    {
        public iOSEnums.InfoOptions Option { get; set; }

        private CancellationTokenSource GetInformationItemsCTS { get; set; }

        public InformationItemsViewController(IntPtr handle) : base(handle)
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

            this.Title = Option.ToString();
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            DisposeSubscriptions();
        }

        private void Initialize()
        {

        }

        private void InitFlow()
        {
            if (this.InfoItemUITableView?.Source != null)
            {
                return;
            }                

            InformationItemsUIActivityIndicator.Hidden = false;
            InformationItemsUIActivityIndicator.StartAnimating();

            Task.Run(async () =>
            {
                try
                {
                    string informationItemsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.InformationItems.ToString() + this.Option.ToString());
                    List<InformationItem> infoItems = null;
                    if (!string.IsNullOrEmpty(informationItemsJsonString))
                    {
                        infoItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(informationItemsJsonString);
                        Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                        {
                            HandleModel(infoItems);
                            InformationItemsUIActivityIndicator.Hidden = true;
                            InformationItemsUIActivityIndicator.StopAnimating();
                        });
                        return;
                    }

                    this.GetInformationItemsCTS = new CancellationTokenSource();
                    informationItemsJsonString = await iOSUtils.GetJson(Urls.GetInfosUrl(this.Option.ToString()), this.GetInformationItemsCTS.Token, null);

                    if (!string.IsNullOrEmpty(informationItemsJsonString))
                    {
                        ServicesProvider.Cache.Set(Enums.CacheItem.InformationItems.ToString() + this.Option.ToString(), informationItemsJsonString, iOSUtils.GetTimespanUntilStaticContentExpiration());
                        infoItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(informationItemsJsonString);
                    }

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (infoItems !=null && infoItems.Any())
                            HandleModel(infoItems);

                        InformationItemsUIActivityIndicator.Hidden = true;
                        InformationItemsUIActivityIndicator.StopAnimating();
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        InformationItemsUIActivityIndicator.Hidden = true;
                        InformationItemsUIActivityIndicator.StopAnimating();
                        ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                    });
                }
            });
        }

        public void HandleModel(List<InformationItem> infoItems)
        {
            this.InfoItemUITableView.Source = new InfoItemsTableViewSource(infoItems);
            this.InfoItemUITableView.ReloadData();
        }

        public override void BindSubscriptions()
        {

            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            GetInformationItemsCTS?.Cancel(true);
            GetInformationItemsCTS = null;

            //Dispose all click subscriptions on all cells!
            if (this.InfoItemUITableView == null)
                return;

            for (int s = 0; s < this.InfoItemUITableView.NumberOfSections(); s++)
            {
                var totalRows = this.InfoItemUITableView.NumberOfRowsInSection(s);
                for (int i = 0; i < totalRows; i++)
                {
                    try
                    {
                        IDisposableTableCell disposableTableCell = this.InfoItemUITableView.CellAt(NSIndexPath.FromRowSection(i, 0)) as IDisposableTableCell;
                        disposableTableCell?.DisposeSubscriptions();
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }
                }
            }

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

        private class InfoItemsTableViewSource : UITableViewSource
        {
            private List<InformationItem> InfoItems { get; set; }

            public InfoItemsTableViewSource(List<InformationItem> infoItems)
            {
                this.InfoItems = infoItems;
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
                var tableCell = tableView.DequeueReusableCell("InfoItemUITableViewCell");
                var infoItem = InfoItems?.ElementAtOrDefault(indexPath.Row);

                if (tableCell is InfoItemUITableViewCell infoItemUITableViewCell && infoItem != null)
                {

                    infoItemUITableViewCell.MakeCardView();
                    infoItemUITableViewCell.UpdateContent(infoItem);
                }

                tableCell.Tag = indexPath.Row;
                return tableCell;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return InfoItems?.Count ?? 0;
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {

            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(InformationItemsViewController));
            base.Dispose(disposing);
        }
    }
}