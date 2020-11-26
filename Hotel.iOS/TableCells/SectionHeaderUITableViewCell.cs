using System;
using UIKit;

namespace Hotel.iOS
{
    public partial class SectionHeaderUITableViewCell : UITableViewCell
    {
        public SectionHeaderUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void UpdateContent(string sectionTitle)
        {
            this.SectionTitleUILabel.Text = sectionTitle;
        }
    }
}