using System;
using UIKit;

namespace Hotel.iOS
{
	public partial class BreakfastRequestDetailsItemFooterTableViewCell : UITableViewCell
	{
		public BreakfastRequestDetailsItemFooterTableViewCell (IntPtr handle) : base (handle)
		{
		}

		public void UpdateContent(string notes)
        {
			this.BreakfastRequestDetailsNotesUILabel.Text = notes + "\n";
        }
	}
}
