using Foundation;
using Hotel.iOS.CustomViews;
using Hotel.iOS.Helpers;
using System;
using System.Drawing;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Helpers;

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
            //This was added so that the table view slips down the status bar
            float statusBarHeight = (float)UIApplication.SharedApplication.StatusBarFrame.Height;
            StatusBarTopConstraint.Constant = -statusBarHeight;

            var parallaxHeader = new ParallaxHeader(null, new RectangleF(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()),this.ThingsToDoItem.GetDisplayText());
            parallaxHeader.Initialize(this.ThingsToDoItem.ToString());

            this.ThingsToDoItemUITableView.TableHeaderView = parallaxHeader;
            this.ThingsToDoItemUITableView.Source = new ThingsToDoTableViewSource(this.ThingsToDoItem);
            this.ThingsToDoItemUITableView.AllowsSelection = false;

            this.ThingsToDoItemUITableView.ReloadData();
        }

        private class ThingsToDoTableViewSource : UITableViewSource
        {
            private Enums.ThingsToDo ThingsToDoItem { get; set; }
            private UIImageView TableHeaderImageView { get; set; }
            private float OriginalTableHeaderHeight = UIHelpers.GetStandardImageHeight();
           
            public ThingsToDoTableViewSource(Enums.ThingsToDo thingsToDoItem)
            {
                this.ThingsToDoItem = thingsToDoItem;               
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
                            return 5;
                        }
                    case Enums.ThingsToDo.Cruises:
                        {
                            return 2;
                        }
                    default:
                        return 0;
                }
            }

            public override void Scrolled(UIScrollView scrollView)
            {
                //This value was added so that the table view slips down the status bar
                float statusBarHeight = (float)UIApplication.SharedApplication.StatusBarFrame.Height;

                float scrollOffset = (float)scrollView.ContentOffset.Y + statusBarHeight;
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