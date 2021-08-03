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
	[Register ("WineRequestBasketViewController")]
	partial class WineRequestBasketViewController
	{
		[Outlet]
		UIKit.UITableView OrderItemsTableView { get; set; }

		[Outlet]
		UIKit.UILabel OrderTotalLabel { get; set; }

		[Outlet]
		UIKit.UIActivityIndicatorView SendOrderActivityIndicator { get; set; }

		[Outlet]
		UIKit.UIButton SendOrderButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (OrderItemsTableView != null) {
				OrderItemsTableView.Dispose ();
				OrderItemsTableView = null;
			}

			if (OrderTotalLabel != null) {
				OrderTotalLabel.Dispose ();
				OrderTotalLabel = null;
			}

			if (SendOrderButton != null) {
				SendOrderButton.Dispose ();
				SendOrderButton = null;
			}

			if (SendOrderActivityIndicator != null) {
				SendOrderActivityIndicator.Dispose ();
				SendOrderActivityIndicator = null;
			}
		}
	}
}
