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
	[Register ("WineRequestBasketOrderItemTableViewCell")]
	partial class WineRequestBasketOrderItemTableViewCell
	{
		[Outlet]
		UIKit.UIImageView OrderItemImageView { get; set; }

		[Outlet]
		UIKit.UILabel OrderItemPriceLabel { get; set; }

		[Outlet]
		UIKit.UILabel OrderItemQuantityLabel { get; set; }

		[Outlet]
		UIKit.UIButton OrderItemRemoveButton { get; set; }

		[Outlet]
		UIKit.UILabel OrderItemTitleLabel { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (OrderItemImageView != null) {
				OrderItemImageView.Dispose ();
				OrderItemImageView = null;
			}

			if (OrderItemQuantityLabel != null) {
				OrderItemQuantityLabel.Dispose ();
				OrderItemQuantityLabel = null;
			}

			if (OrderItemTitleLabel != null) {
				OrderItemTitleLabel.Dispose ();
				OrderItemTitleLabel = null;
			}

			if (OrderItemPriceLabel != null) {
				OrderItemPriceLabel.Dispose ();
				OrderItemPriceLabel = null;
			}

			if (OrderItemRemoveButton != null) {
				OrderItemRemoveButton.Dispose ();
				OrderItemRemoveButton = null;
			}
		}
	}
}
