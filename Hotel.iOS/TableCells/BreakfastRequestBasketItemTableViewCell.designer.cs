// WARNING
//
// This file has been generated automatically by Visual Studio to store outlets and
// actions made in the UI designer. If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace Hotel.iOS
{
	[Register ("BreakfastRequestBasketItemTableViewCell")]
	partial class BreakfastRequestBasketItemTableViewCell
	{
		[Outlet]
		UIKit.UIImageView ItemImageView { get; set; }

		[Outlet]
		UIKit.UILabel ItemQuantityLabel { get; set; }

		[Outlet]
		UIKit.UIButton ItemRemoveButton { get; set; }

		[Outlet]
		UIKit.UILabel ItemTitleLabel { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (ItemImageView != null) {
				ItemImageView.Dispose ();
				ItemImageView = null;
			}

			if (ItemQuantityLabel != null) {
				ItemQuantityLabel.Dispose ();
				ItemQuantityLabel = null;
			}

			if (ItemTitleLabel != null) {
				ItemTitleLabel.Dispose ();
				ItemTitleLabel = null;
			}

			if (ItemRemoveButton != null) {
				ItemRemoveButton.Dispose ();
				ItemRemoveButton = null;
			}
		}
	}
}
