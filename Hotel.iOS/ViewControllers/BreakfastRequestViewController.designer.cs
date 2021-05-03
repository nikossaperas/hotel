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
	[Register ("BreakfastRequestViewController")]
	partial class BreakfastRequestViewController
	{
		[Outlet]
		UIKit.UITableView BreakfastCategoriesUITableView { get; set; }

		[Outlet]
		UIKit.UIActivityIndicatorView BreakfastRequestActivityIndicator { get; set; }

		[Outlet]
		UIKit.UIButton BreakfastRequestBasketButton { get; set; }

		[Outlet]
		UIKit.UILabel BreakfastRequestMessageLabel { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BreakfastCategoriesUITableView != null) {
				BreakfastCategoriesUITableView.Dispose ();
				BreakfastCategoriesUITableView = null;
			}

			if (BreakfastRequestActivityIndicator != null) {
				BreakfastRequestActivityIndicator.Dispose ();
				BreakfastRequestActivityIndicator = null;
			}

			if (BreakfastRequestMessageLabel != null) {
				BreakfastRequestMessageLabel.Dispose ();
				BreakfastRequestMessageLabel = null;
			}

			if (BreakfastRequestBasketButton != null) {
				BreakfastRequestBasketButton.Dispose ();
				BreakfastRequestBasketButton = null;
			}
		}
	}
}
