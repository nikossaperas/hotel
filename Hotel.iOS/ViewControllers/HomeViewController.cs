using System;
using System.Drawing;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Foundation;
using Hotel.iOS.CustomViews;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class HomeViewController : AbstractViewController
    {
        private IDisposable _goToContactClickObservable;

        public HomeViewController(IntPtr handle) : base(handle)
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
            BindSubscriptions();
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void DisposeSubscriptions()
        {
            this._goToContactClickObservable?.Dispose();
            this._goToContactClickObservable = null;

            this.HomeViewTableView.VisibleCells.ToList().ForEach(cell =>
            {
                if (cell is IDisposableTableCell tableCell)
                {
                    tableCell.DisposeSubscriptions();
                }
            });

            base.DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this.HomeViewTableView.VisibleCells.ToList().ForEach(cell =>
            {
                if (cell is IDisposableTableCell tableCell)
                {
                    tableCell.BindSubscriptions();
                }
            });


            this._goToContactClickObservable = this._goToContactClickObservable ?? Observable.FromEventPattern(
                 handler => this.ContactButton.TouchUpInside += handler,
                 handler => this.ContactButton.TouchUpInside -= handler)
             .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
             .SelectMany(x => x.Take(1))
             .SubscribeOn(TaskPoolScheduler.Default)
             .ObserveOn(SynchronizationContext.Current)
             .Subscribe(onNext: (obj) =>
             {
                 if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
                     return;

                 var homeUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.HomeUINavigationController.ToString());
                 var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ContactViewController.ToString());

                 (homeUiNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

             });


            base.BindSubscriptions();
        }

        public override void ViewDidAppear(bool animated)
        {
            base.ViewDidAppear(animated);

            var notification = ServicesProvider.StaticDataHolder.GetStaticObject("Notification") as NotificationBase;
            if (notification == null)
                return;

            PresentNotification(notification);

            ServicesProvider.StaticDataHolder.RemoveStaticObject("Notification");
        }

        private void Initialize()
        {

            //This was added so that the table view slips down the status bar
            float statusBarHeight = (float)UIApplication.SharedApplication.StatusBarFrame.Height;
            this.StatusBarHeightConstraint.Constant = -statusBarHeight;

            this.ContactButton.ImageEdgeInsets = new UIEdgeInsets(11, 11, 11, 11);

            var parallaxHeader = new ParallaxHeader(UIImage.FromBundle("Welcome"), new RectangleF(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()));
            parallaxHeader.Initialize();
            this.HomeViewTableView.TableHeaderView = parallaxHeader;
            this.HomeViewTableView.Source = new HomeTableViewSource();

            this.HomeViewTableView.AllowsSelection = false;
        }

        private class HomeTableViewSource : UITableViewSource
        {
            private float originalTableHeaderHeight = UIHelpers.GetStandardImageHeight();
            private UIImageView tableHeaderImageView;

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
                this.tableHeaderImageView = (tableView.TableHeaderView as ParallaxHeader)?.ImageView;

                UITableViewCell tableCell = null;
                switch (indexPath.Row)
                {
                    case (int)HomeTableViewRows.HomeMenuTableViewCell:
                        tableCell = tableView.DequeueReusableCell(HomeTableViewRows.HomeMenuTableViewCell.ToString());
                        break;
                    case (int)HomeTableViewRows.WelcomeTitleTableViewCell:
                        tableCell = tableView.DequeueReusableCell(HomeTableViewRows.WelcomeTitleTableViewCell.ToString());
                        break;
                    case (int)HomeTableViewRows.WelcomeTextTableViewCell:
                        tableCell = tableView.DequeueReusableCell(HomeTableViewRows.WelcomeTextTableViewCell.ToString());
                        break;
                    case (int)HomeTableViewRows.FloralTableViewCell:
                        tableCell = tableView.DequeueReusableCell(HomeTableViewRows.FloralTableViewCell.ToString());
                        break;
                    case (int)HomeTableViewRows.MapTableViewCell:
                        {
                            var mapTableViewCell = tableView.DequeueReusableCell(HomeTableViewRows.MapTableViewCell.ToString()) as MapTableViewCell;
                            mapTableViewCell.InitializeMap();
                            tableCell = mapTableViewCell;
                            break;
                        }
                    case (int)HomeTableViewRows.DirectionsTitleTableViewCell:
                        {
                            tableCell = tableView.DequeueReusableCell(HomeTableViewRows.DirectionsTitleTableViewCell.ToString());
                            break;
                        }
                    case (int)HomeTableViewRows.DirectionsTextTableViewCell:
                        {
                            tableCell = tableView.DequeueReusableCell(HomeTableViewRows.DirectionsTextTableViewCell.ToString());
                            break;
                        }
                }

                return tableCell;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return Enum.GetValues(typeof(HomeTableViewRows)).Cast<int>().Max() + 1;
            }

            public override void Scrolled(UIScrollView scrollView)
            {
                if (this.tableHeaderImageView == null)
                    return;

                //This value was added so that the table view slips down the status bar
                float statusBarHeight = (float)UIApplication.SharedApplication.StatusBarFrame.Height;

                float scrollOffset = (float)scrollView.ContentOffset.Y + statusBarHeight;
                var headerImageFrame = this.tableHeaderImageView.Frame;

                if (scrollOffset < 0)
                {
                    headerImageFrame.Height = originalTableHeaderHeight - scrollOffset;
                    headerImageFrame.Y = 0 - (scrollOffset * -1);
                }
                else
                {
                    headerImageFrame.Height = originalTableHeaderHeight;
                    headerImageFrame.Y = 0 + (scrollOffset / 2);
                }

                this.tableHeaderImageView.Frame = headerImageFrame;
            }
        }

        private enum HomeTableViewRows
        {
            HomeMenuTableViewCell = 0,
            WelcomeTitleTableViewCell = 1,
            WelcomeTextTableViewCell = 2,
            FloralTableViewCell = 3,
            MapTableViewCell = 4,
            DirectionsTitleTableViewCell = 5,
            DirectionsTextTableViewCell = 6
        }
    }
}