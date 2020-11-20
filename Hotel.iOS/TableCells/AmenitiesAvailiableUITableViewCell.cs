using Foundation;
using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class AmenitiesAvailiableUITableViewCell : UITableViewCell
    {
        public UILabel CheckBoxLabel => this.AmenitiesAvailiableTitleUILabel;

        public AmenitiesAvailiableUITableViewCell (IntPtr handle) : base (handle)
        {
        }
    }
}