using System;
using Framework.Models;
using UIKit;

namespace Hotel.iOS
{
	public partial class BreakfastRequestDetailsItemTableViewCell : UITableViewCell
	{
		public BreakfastRequestDetailsItemTableViewCell (IntPtr handle) : base (handle)
		{
		}

		public void UpdateContent(BreakfastMenuItemFlatModel item)
		{
			this.BreakfastRequestDetailsItemQuantityUILabel.Text = $"{item.Quantity} x";
			this.BreakfastRequestDetailsItemTitleUILabel.Text = item.Title;		
		}
	}
}
