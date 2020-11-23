using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class CheckBoxUITableViewCell : UITableViewCell
    {
        public UILabel CheckBoxLabel => this.CheckBoxUILabel;

        public CheckBoxUITableViewCell(IntPtr handle) : base(handle)
        {
        }       
    }
}