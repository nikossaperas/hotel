using System;
using UIKit;

namespace Hotel.iOS
{
    public partial class CheckBoxUITableViewCell : UITableViewCell
    {
        public UILabel CheckBoxLabel => this.CheckBoxUILabel;

        public CheckBoxUITableViewCell(IntPtr handle) : base(handle)
        {
        }       
    }
}