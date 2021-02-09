using System;
using UIKit;
using Hotel.iOS.Helpers;
using Framework.Models;

namespace Hotel.iOS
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