using Foundation;
using System;
using System.Collections.Generic;
using System.Linq;
using UIKit;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Framework.Models;
using Hotel.iOS.Services;
using Framework.Common;
using Newtonsoft.Json;

namespace Hotel.iOS
{
    public partial class HouseViewController : AbstractViewController
    {
        public iOSEnums.Houses House { get; set; }
               

        public HouseViewController(IntPtr handle) : base(handle)
        {
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        private void Initialize()
        {
            string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());

            if (string.IsNullOrEmpty(hotelConfigurationModelJson))
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

            HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);

            House houseModel = hotelConfiguration.RoomTypesConfiguration.FirstOrDefault(house => house.Name == this.House.ToString());

            if (houseModel == null)
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                       
            this.Title = Constants.HotelName;

            this.NavigationController.NavigationBar.BackgroundColor = UIColor.FromCGColor(UIHelpers.GetPrimaryBackgroundColor());
            this.NavigationController.NavigationBar.BarTintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryBackgroundColor());

            this.HouseUITableView.Source = new HouseTableViewSource(houseModel);
            this.HouseUITableView.AllowsSelection = false;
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

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            this.NavigationController.NavigationBar.Hidden = false;
            if (this.NavigationController.NavigationBar.TopItem != null)
              this.NavigationController.NavigationBar.TopItem.Title = "Home";
            
            BindSubscriptions();
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this.HouseUITableView.VisibleCells.ToList().ForEach(cell =>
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
            this.HouseUITableView.VisibleCells.ToList().ForEach(cell =>
            {
                if (cell is IDisposableTableCell tableCell)
                {
                    tableCell.BindSubscriptions();
                }
            });

            base.BindSubscriptions();
        }               

        private class HouseTableViewSource : UITableViewSource
        {
            private House HouseModel { get; set; }
            private List<FlatAmenity> SleepingArrangements { get; set; }

            public HouseTableViewSource(House houseModel)
            {
                this.HouseModel = houseModel;
                this.SleepingArrangements = ConvertToFlatAmenities(this.HouseModel.SleepigArrangments);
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
                switch (indexPath.Row)
                {
                    case (int)HouseTableViewRows.CarouselUITableViewCell:
                        tableCell = tableView.DequeueReusableCell(HouseTableViewRows.CarouselUITableViewCell.ToString());
                        (tableCell as CarouselUITableViewCell)?.MakeLayout(this.HouseModel);
                        (tableCell as CarouselUITableViewCell)?.BindData(this.HouseModel);
                        break;
                    case (int)HouseTableViewRows.HouseDescriptionUITableViewCell:
                        tableCell = tableView.DequeueReusableCell(HouseTableViewRows.HouseDescriptionUITableViewCell.ToString());
                        (tableCell as HouseDescriptionUITableViewCell)?.BindData(this.HouseModel);
                        break;
                    case (int)HouseTableViewRows.FloralUITableViewCell:
                        tableCell = tableView.DequeueReusableCell(HouseTableViewRows.FloralUITableViewCell.ToString());
                        break;
                    case (int)HouseTableViewRows.AmentiesUITableViewCell:
                        tableCell = tableView.DequeueReusableCell(HouseTableViewRows.AmentiesUITableViewCell.ToString());
                        (tableCell as AmenitiesUITableViewCell)?.BindData(this.HouseModel);
                        break;
                    case (int)HouseTableViewRows.SleepingArrangementsTitle:
                        tableCell = tableView.DequeueReusableCell(HouseTableViewRows.SleepingArrangementsTitle.ToString());                       
                        break;
                    default:
                        {
                            tableCell = tableView.DequeueReusableCell("SleepingArrangementsTableViewCell");
                            var amenityIndex = 0;
                            switch (indexPath.Row)
                            {
                                case 5:
                                    {
                                        amenityIndex = 0;
                                        break;
                                    }
                                case 6:
                                    {
                                        amenityIndex = 1;
                                        break;
                                    }
                                case 7:
                                    {
                                        amenityIndex = 2;
                                        break;
                                    }
                            }
                            (tableCell as SleepingArrangementsTableViewCell)?.BindData(this.SleepingArrangements.ElementAt(amenityIndex));
                            break;
                        }
                }

                return tableCell;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return Enum.GetValues(typeof(HouseTableViewRows)).Cast<int>().Max() + this.SleepingArrangements.Count() + 1;
            }

            private List<FlatAmenity> ConvertToFlatAmenities(Ammentities amenities)
            {
                var flatAmenities = new List<FlatAmenity>();

                foreach (var group in amenities.Groups)
                {
                    foreach (var section in group.Sections)
                    {
                        var title = string.IsNullOrEmpty(section.Title) ? group.Title : section.Title;

                        flatAmenities.Add(new FlatAmenity { Title = title, Text = section.Text, Type = FlatAmenityType.GroupItem });
                    }
                }
                return flatAmenities;
            }
        }

        private enum HouseTableViewRows
        {
            CarouselUITableViewCell = 0,
            HouseDescriptionUITableViewCell = 1,
            FloralUITableViewCell = 2,
            AmentiesUITableViewCell = 3,
            SleepingArrangementsTitle = 4
        }
    }
}