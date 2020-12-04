using Foundation;
using Hotel.iOS.CustomViews;
using Hotel.iOS.Helpers;
using System;
using System.Drawing;
using System.Linq;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class ThingsToDoItemViewController : UIViewController
    {
        public Enums.ThingsToDo ThingsToDoItem { get; set; }

        public ThingsToDoItemViewController(IntPtr handle) : base(handle)
        {
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            var mainController = (UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController as MainController;

            var safeAreaHeight = UIApplication.SharedApplication.KeyWindow.SafeAreaInsets.Top;

            var mykonosUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.MykonosUINavigationController.ToString());

            var navigationBarHeight = (mykonosUiNavigationController as UINavigationController)?.NavigationBar.Frame.Size.Height ?? 0;

            var topHeight = navigationBarHeight + safeAreaHeight;

            var parallaxHeader = new ParallaxHeader(null, new RectangleF(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()));
            parallaxHeader.Initialize(this.ThingsToDoItem.ToString());

            this.ThingsToDoItemUITableView.TableHeaderView = parallaxHeader;
            this.ThingsToDoItemUITableView.Source = new ThingsToDoTableViewSource(this.ThingsToDoItem, topHeight);
            this.ThingsToDoItemUITableView.AllowsSelection = false;

            this.ThingsToDoItemUITableView.ReloadData();
        }

        private class ThingsToDoTableViewSource : UITableViewSource
        {
            private Enums.ThingsToDo ThingsToDoItem { get; set; }
            private UIImageView TableHeaderImageView { get; set; }
            private float OriginalTableHeaderHeight = UIHelpers.GetStandardImageHeight();
            private float TopHeight { get; set; }

            public ThingsToDoTableViewSource(Enums.ThingsToDo thingsToDoItem, nfloat topHeight)
            {
                this.ThingsToDoItem = thingsToDoItem;
                this.TopHeight = (float)topHeight;
            }

            public override void WillDisplay(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
                if (cell is IDisposableTableCell bindableCell)
                {
                    bindableCell.BindSubscriptions();
                }
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                if(indexPath.Row == GetCellCount(this.ThingsToDoItem) - 1)
                {
                    ThingsToDoItemUITableViewCell tableCell = tableView.DequeueReusableCell("ThingsToDoItemUITableViewCell") as ThingsToDoItemUITableViewCell;
                    tableCell.UpdateContent(this.ThingsToDoItem, indexPath.Row);
                    return tableCell;                    
                }
                else
                {
                    ThingsToDoItemSimpleUITableViewCell tableCell = tableView.DequeueReusableCell("ThingsToDoItemSimpleUITableViewCell") as ThingsToDoItemSimpleUITableViewCell;
                    tableCell.UpdateContent(this.ThingsToDoItem, indexPath.Row);
                    return tableCell;
                }                
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                this.TableHeaderImageView = (tableview.TableHeaderView as ParallaxHeader)?.ImageView;

               return GetCellCount(this.ThingsToDoItem);
            }


            private int GetCellCount(Enums.ThingsToDo thingsToDoItem)
            {
                switch (thingsToDoItem)
                {
                    case Enums.ThingsToDo.Rizes:
                        {
                            return 4;
                        }
                    case Enums.ThingsToDo.Vioma:
                        {
                            return 2;
                        }
                    case Enums.ThingsToDo.HorseLand:
                        {
                            return 3;
                        }
                    case Enums.ThingsToDo.AroundMykonos:
                        {
                            return 7;
                        }
                    default:
                        return 0;
                }
            }

            public override void Scrolled(UIScrollView scrollView)
            {
                float scrollOffset = (float)scrollView.ContentOffset.Y + this.TopHeight;
                var headerImageFrame = this.TableHeaderImageView.Frame;

                if (scrollOffset < 0)
                {
                    headerImageFrame.Height = OriginalTableHeaderHeight - scrollOffset;
                    headerImageFrame.Y = 0 - (scrollOffset * -1);
                }
                else
                {
                    headerImageFrame.Height = OriginalTableHeaderHeight;
                    headerImageFrame.Y = 0 + (scrollOffset / 2);
                }

                this.TableHeaderImageView.Frame = headerImageFrame;
            }
        }
    }
}