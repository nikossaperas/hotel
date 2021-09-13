using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Framework.Helpers;
using Hotel.iOS.Services;
using Framework.Common;
using Microsoft.AppCenter.Analytics;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS
{
    public partial class EventsViewController : AbstractViewController
    {
        private CancellationTokenSource GetEventsCTS { get; set; }

        public EventsViewController(IntPtr handle) : base(handle)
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

            this.NavigationController.NavigationBar.Hidden = true;
            //if (this.NavigationController.NavigationBar.TopItem != null)
            //{
            //    this.NavigationController.NavigationBar.TopItem.Title = "Events";
            //}

            BindSubscriptions();
            InitFlow();
        }

        public override void ViewWillDisappear(bool animated)
        {
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();

            base.ViewWillDisappear(animated);
        }

        private void InitFlow()
        {
            if (this.EventsUITableView?.Source!=null)
                return;

            EventsUIActivityIndicator.Hidden = false;
            EventsUIActivityIndicator.StartAnimating();

            Task.Run(async () =>
            {
                try
                {
                    List<Notification> events;
                    string eventsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.Events.ToString());
                    if (!string.IsNullOrEmpty(eventsJsonString))
                    {
                        events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(eventsJsonString);

                        Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                        {
                            EventsUIActivityIndicator.Hidden = true;
                            EventsUIActivityIndicator.StopAnimating();
                            HandleModel(events);
                        });

                        return;
                    }

                    this.GetEventsCTS = new CancellationTokenSource();
                    eventsJsonString = await iOSUtils.GetJson(Urls.GetEventsUrl(), this.GetEventsCTS.Token, null);

                    if (string.IsNullOrEmpty(eventsJsonString))
                        return;

                    if (!string.IsNullOrEmpty(eventsJsonString))
                        ServicesProvider.Cache.Set(Enums.CacheItem.Events.ToString(), eventsJsonString, iOSUtils.GetTimespanUntilStaticContentExpiration());

                    events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(eventsJsonString);

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        EventsUIActivityIndicator.Hidden = true;
                        EventsUIActivityIndicator.StopAnimating();
                        HandleModel(events);
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);

                    Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                    {
                        EventsUIActivityIndicator.Hidden = true;
                        EventsUIActivityIndicator.StopAnimating();
                        ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                    });
                }
            });
        }

        public void HandleEventSelected(int itemIndex)
        {
            List<Notification> events = null;
            string eventsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.Events.ToString());
            if (!string.IsNullOrEmpty(eventsJsonString))
            {
                events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(eventsJsonString);
            }

            var selectedItem = events?.ElementAtOrDefault(itemIndex);
            if (selectedItem != null)
            {
                //Goto EventViewController
                var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                if (currentNavigationController.Title == iOSEnums.NavigationControllers.MykonosUINavigationController.ToString())
                {
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.EventViewController.ToString());

                    if (!(targetViewController is EventViewController eventViewController))
                        return;

                    eventViewController.Event = selectedItem;

                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
        }

        public void HandleModel(List<Notification> events)
        {
            this.EventsUITableView.Source = new EventsTableViewSource(this,events);
            this.EventsUITableView.ReloadData();
        }

        public override void BindSubscriptions()
        {
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this.GetEventsCTS?.Cancel(true);
            this.GetEventsCTS = null;

            //Dispose all click subscriptions on all cells!
            for (int s = 0; s < this.EventsUITableView.NumberOfSections(); s++)
            {
                var totalRows = this.EventsUITableView.NumberOfRowsInSection(s);
                for (int i = 0; i < totalRows; i++)
                {
                    try
                    {
                        IDisposableTableCell disposableTableCell = this.EventsUITableView.CellAt(NSIndexPath.FromRowSection(i, 0)) as IDisposableTableCell;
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

        private void Initialize()
        {
            //removes extra separators lines below the filled rows
            this.EventsUITableView.TableFooterView = new UIView();
        }

        private class EventsTableViewSource : UITableViewSource
        {
            private WeakReference<EventsViewController> WeakEventsViewController;
            private List<Notification> Events;

            public EventsTableViewSource(EventsViewController eventsViewController, List<Notification> events)
            {
                this.WeakEventsViewController = new WeakReference<EventsViewController>(eventsViewController);
                this.Events = events;
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakEventsViewController.TryGetTarget(out EventsViewController eventsViewController);
                var tableCell = tableView.DequeueReusableCell("EventUITableViewCell");
                var eventItem = this.Events?.ElementAtOrDefault(indexPath.Row);
                if (tableCell is EventUITableViewCell eventUITableViewCell && eventItem != null)
                {
                    eventUITableViewCell.UpdateContent(eventItem);
                }

                tableCell.Tag = indexPath.Row;
                return tableCell;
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

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return this.Events?.Count ?? 0;
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakEventsViewController.TryGetTarget(out EventsViewController eventsViewController);
                eventsViewController?.HandleEventSelected(indexPath.Row);

                tableView.DeselectRow(indexPath, false);
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(EventsViewController));
            base.Dispose(disposing);
        }
    }
}