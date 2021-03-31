using System;
using Foundation;
using Framework.Models;
using UIKit;

namespace Hotel.iOS
{
	public partial class BreakfastRequestCategoryItemsTableViewCell : UITableViewCell
	{
		public BreakfastRequestCategoryItemsTableViewCell (IntPtr handle) : base (handle)
		{

		}

		//TODO:Make the Buttons round
		public void MakeLayout()
        {
			this.FirstButton.Layer.CornerRadius = 22;
			this.SecondButton.Layer.CornerRadius = 22;
        }

		public void UpdateContent(BreakfastMenuItemFlatModel firstCategoryItem, BreakfastMenuItemFlatModel secondCategoryItem)
        {

        }
	}
}
