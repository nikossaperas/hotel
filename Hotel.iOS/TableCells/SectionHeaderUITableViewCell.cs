using System;
using UIKit;

namespace IlianthosHouses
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