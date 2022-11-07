using Foundation;
using Hotel.iOS.ViewControllers;
using System;
using System.Collections.Generic;
using System.Linq;
using UIKit;
using Framework.Common;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class AmenitiesRequestViewController : BasicServiceViewController
    {
        public AmenitiesRequestViewController (IntPtr handle) : base (handle)
        {

        }

        public override string ServiceType { get => Enums.RoomServices.Amenities.ToString(); }
        public override string ServiceRequestCollectionName { get => Utils.GetCollectionName(Enums.RoomServices.Amenities); }
        public override string ServiceTitle { get => "Amenities"; }
        public override UIButton ServiceSubmitUIButton { get => this.AmenitiesRequestUIButton; }
        public override UIActivityIndicatorView ServiceActivityIndicator { get => this.AmenitiesRequestUIActivityindicator; }

        public override void InitializeServiceControlls()
        {
            this.AmenitiesAvailiableUITableView.Source = new AmenitiesCheckBoxesTableViewSource(this);
            this.AmenitiesAvailiableUITableView.ReloadData();
        }

        public override string GetActionData()
        {
            var actionData = new List<string>();

            var seletedAmenities = this.AmenitiesAvailiableUITableView.VisibleCells.Where(c => c.Accessory == UITableViewCellAccessory.Checkmark).Select(c=>c.Tag).ToList();

            if (seletedAmenities.Any())
            {
                foreach(int selectedAmenity in seletedAmenities)
                {
                    actionData.Add(((Enums.AmenitiesRequest)selectedAmenity).ToString());
                }
            }

            return string.Join("-",actionData);
        }

        public override void ResetServiceViewController()
        {
            foreach (var cell in this.AmenitiesAvailiableUITableView.VisibleCells)
            {
                cell.Selected = false;
                cell.Accessory = UITableViewCellAccessory.None;
            }                              
        }

        public void HandleCheckBoxSelected(int selection)
        {
            var selectedCell = this.AmenitiesAvailiableUITableView.VisibleCells.FirstOrDefault(cell => cell.Tag == selection);

            if (selectedCell == null)
                return;

            if (selectedCell.Accessory == UITableViewCellAccessory.None)
            {
                selectedCell.Accessory = UITableViewCellAccessory.Checkmark;
            }
            else
            {
                selectedCell.Accessory = UITableViewCellAccessory.None;
            }           
        }
               
        private class AmenitiesCheckBoxesTableViewSource : UITableViewSource
        {
            private WeakReference<AmenitiesRequestViewController> WeakAmenitiesRequestViewController;

            public AmenitiesCheckBoxesTableViewSource(AmenitiesRequestViewController amenitiesRequestViewController)
            {
                this.WeakAmenitiesRequestViewController = new WeakReference<AmenitiesRequestViewController>(amenitiesRequestViewController);
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                UITableViewCell tableCell = null;
                switch (indexPath.Row)
                {
                    case (int)Enums.AmenitiesRequest.Towels:
                        {
                            tableCell = tableView.DequeueReusableCell("AmenitiesAvailiableUITableViewCell");
                            tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;
                            tableCell.Tag = (int)Enums.AmenitiesRequest.Towels;

                            if (tableCell is AmenitiesAvailiableUITableViewCell amenitiesAvailiableUITableViewCell)
                                amenitiesAvailiableUITableViewCell.CheckBoxLabel.Text = "Towels";
                            
                            break;
                        }
                    case (int)Enums.AmenitiesRequest.ToiletPapper:
                        {
                            tableCell = tableView.DequeueReusableCell("AmenitiesAvailiableUITableViewCell");
                            tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;
                            tableCell.Tag = (int)Enums.AmenitiesRequest.ToiletPapper;

                            if (tableCell is AmenitiesAvailiableUITableViewCell amenitiesAvailiableUITableViewCell)
                                amenitiesAvailiableUITableViewCell.CheckBoxLabel.Text = "Toilet Paper";

                            break;
                        }
                    case (int)Enums.AmenitiesRequest.ExtraPillow:
                        {
                            tableCell = tableView.DequeueReusableCell("AmenitiesAvailiableUITableViewCell");
                            tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;
                            tableCell.Tag = (int)Enums.AmenitiesRequest.ExtraPillow;

                            if (tableCell is AmenitiesAvailiableUITableViewCell amenitiesAvailiableUITableViewCell)
                                amenitiesAvailiableUITableViewCell.CheckBoxLabel.Text = "Extra Pillow";

                            break;
                        }
                    case (int)Enums.AmenitiesRequest.Shampoo:
                        {
                            tableCell = tableView.DequeueReusableCell("AmenitiesAvailiableUITableViewCell");
                            tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;
                            tableCell.Tag = (int)Enums.AmenitiesRequest.Shampoo;

                            if (tableCell is AmenitiesAvailiableUITableViewCell amenitiesAvailiableUITableViewCell)
                                amenitiesAvailiableUITableViewCell.CheckBoxLabel.Text = "Shampoo";

                            break;
                        }
                    case (int)Enums.AmenitiesRequest.ShowerGel:
                        {
                            tableCell = tableView.DequeueReusableCell("AmenitiesAvailiableUITableViewCell");
                            tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;
                            tableCell.Tag = (int)Enums.AmenitiesRequest.ShowerGel;

                            if (tableCell is AmenitiesAvailiableUITableViewCell amenitiesAvailiableUITableViewCell)
                                amenitiesAvailiableUITableViewCell.CheckBoxLabel.Text = "Shower Gel";

                            break;
                        }
                    default:
                        {
                            break;
                        }
                }

                return tableCell;
            }            

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return 5;
            }

            public override void RowDeselected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakAmenitiesRequestViewController.TryGetTarget(out AmenitiesRequestViewController amenitiesRequestViewController);
                amenitiesRequestViewController?.HandleCheckBoxSelected(indexPath.Row);
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakAmenitiesRequestViewController.TryGetTarget(out AmenitiesRequestViewController amenitiesRequestViewController);
                amenitiesRequestViewController?.HandleCheckBoxSelected(indexPath.Row);
            }
        }
    }
}