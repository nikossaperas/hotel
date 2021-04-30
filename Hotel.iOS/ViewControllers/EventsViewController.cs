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

namespace Hotel.iOS
{
    public partial class EventsViewController : AbstractViewController
    {
        private CancellationTokenSource GetEventsCTS { get; set; }

        public List<Notification> Events { get; set; }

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
            EventsUIActivityIndicator.Hidden = false;
            EventsUIActivityIndicator.StartAnimating();

            Task.Run(async () =>
            {
                try
                {
                    string eventsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.Events.ToString());
                    if (!string.IsNullOrEmpty(eventsJsonString))
                    {
                        this.Events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(eventsJsonString);

                        InvokeOnMainThread(() =>
                        {
                            EventsUIActivityIndicator.Hidden = true;
                            EventsUIActivityIndicator.StopAnimating();
                            HandleModel();
                        });

                        return;
                    }

                    this.GetEventsCTS = new CancellationTokenSource();
                    eventsJsonString = await iOSUtils.GetJson(Urls.GetEventsUrl(), this.GetEventsCTS.Token, null);

                    if (string.IsNullOrEmpty(eventsJsonString))
                        return;

                    if (!string.IsNullOrEmpty(eventsJsonString))
                        ServicesProvider.Cache.Set(Enums.CacheItem.Events.ToString(), eventsJsonString, iOSUtils.GetTimespanUntilStaticContentExpiration());

                    this.Events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification>>(eventsJsonString);

                    InvokeOnMainThread(() =>
                    {
                        EventsUIActivityIndicator.Hidden = true;
                        EventsUIActivityIndicator.StopAnimating();
                        HandleModel();
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);

                    InvokeOnMainThread(() =>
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
            var selectedItem = this.Events?.ElementAtOrDefault(itemIndex);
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

        public void HandleModel()
        {
            if (this.Events == null || !this.Events.Any())
                return;

            this.EventsUITableView.Source = new EventsTableViewSource(this);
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
            this.EventsUITableView.DataSource = null;
            this.EventsUITableView.ReloadData();

            this.Events = null;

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

            public EventsTableViewSource(EventsViewController eventsViewController)
            {
                this.WeakEventsViewController = new WeakReference<EventsViewController>(eventsViewController);
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakEventsViewController.TryGetTarget(out EventsViewController eventsViewController);
                List<Notification> events = eventsViewController?.Events;
                var tableCell = tableView.DequeueReusableCell("EventUITableViewCell");
                var eventItem = events?.ElementAtOrDefault(indexPath.Row);
                if (tableCell is EventUITableViewCell eventUITableViewCell && eventItem != null)
                {
                    eventUITableViewCell.UpdateContent(eventItem);
                }

                tableCell.Tag = indexPath.Row;
                return tableCell;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                this.WeakEventsViewController.TryGetTarget(out EventsViewController transferRequestViewController);
                var events = transferRequestViewController?.Events;
                return events?.Count ?? 0;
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