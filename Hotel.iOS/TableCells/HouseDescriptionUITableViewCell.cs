using Foundation;
using System;
using UIKit;
using IlianthosHouses.Models;
using IlianthosHouses.Helpers;

namespace IlianthosHouses
{
    public partial class HouseDescriptionUITableViewCell : UITableViewCell
    {
        public HouseDescriptionUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void BindData(House houseModel)
        {
            //General Description Text
            this.HouseDescriptionUILabel.TextAlignment = UITextAlignment.Center;
            HouseDescriptionUILabel.AttributedText = UIHelpers.GetHTMLAttributedText(houseModel.GeneralDescription);

        }
    }
}