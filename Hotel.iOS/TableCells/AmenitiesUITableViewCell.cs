using System;
using UIKit;
using IlianthosHouses.Models;
using System.Linq;
using System.Collections.Generic;
using IlianthosHouses.Helpers;

namespace IlianthosHouses
{
    public partial class AmenitiesUITableViewCell : UITableViewCell
    {
        public AmenitiesUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void BindData(House houseModel)
        {
            //Amenities
            var amenitiesOnDisplay = houseModel.Ammentities.Groups.SelectMany(g => g.Sections.Where(s => s.OnDisplay));
            var totalAmenitiesOnDisplay = amenitiesOnDisplay.Count();
            var column1Count = (int)Math.Ceiling((decimal)(totalAmenitiesOnDisplay / 2.0));
            var column2Count = totalAmenitiesOnDisplay - column1Count;

            var column1Amenities = amenitiesOnDisplay.Take(column1Count);
            var column2Amenities = amenitiesOnDisplay.Skip(column1Count).Take(column2Count);

            var amenityTemplate = " &#8226; {0}";
            var displayTexts = new List<string>();

            foreach (var column1Amenity in column1Amenities)
            {
                var displayText = String.IsNullOrEmpty(column1Amenity.Title)
                    ? column1Amenity.Text
                    : column1Amenity.Title;
                displayTexts.Add(string.Format(amenityTemplate, displayText));
            }
            this.ColumnOneAmenitiesUILabel.AttributedText = UIHelpers.GetHTMLAttributedText(string.Join("<br/>", displayTexts.ToArray()));

            displayTexts.RemoveAll(x => true);
            foreach (var column2Amenity in column2Amenities)
            {
                var displayText = String.IsNullOrEmpty(column2Amenity.Title)
                    ? column2Amenity.Text
                    : column2Amenity.Title;
                displayTexts.Add(string.Format(amenityTemplate, displayText));
            }
            this.ColumnTwoAmenitiesUILabel.AttributedText = UIHelpers.GetHTMLAttributedText(string.Join("<br/>", displayTexts.ToArray()));

        }
    }
}