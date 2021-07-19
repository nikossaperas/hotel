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
	[Register ("HotelShopViewController")]
	partial class HotelShopViewController
	{
		[Outlet]
		UIKit.UIButton HotelShopBasketButton { get; set; }

		[Outlet]
		UIKit.UIActivityIndicatorView HotelShopLoadingActivityIndicator { get; set; }

		[Outlet]
		UIKit.UIButton HotelShopOneButton { get; set; }

		[Outlet]
		UIKit.UITableView HotelShopProductsTableView { get; set; }

		[Outlet]
		UIKit.UIButton HotelShopThreeButton { get; set; }

		[Outlet]
		UIKit.UILabel HotelShopTitleLabel { get; set; }

		[Outlet]
		UIKit.UIButton HotelShopTwoButton { get; set; }

		[Outlet]
		UIKit.UIButton HotelShopZeroButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (HotelShopOneButton != null) {
				HotelShopOneButton.Dispose ();
				HotelShopOneButton = null;
			}

			if (HotelShopProductsTableView != null) {
				HotelShopProductsTableView.Dispose ();
				HotelShopProductsTableView = null;
			}

			if (HotelShopThreeButton != null) {
				HotelShopThreeButton.Dispose ();
				HotelShopThreeButton = null;
			}

			if (HotelShopTitleLabel != null) {
				HotelShopTitleLabel.Dispose ();
				HotelShopTitleLabel = null;
			}

			if (HotelShopTwoButton != null) {
				HotelShopTwoButton.Dispose ();
				HotelShopTwoButton = null;
			}

			if (HotelShopZeroButton != null) {
				HotelShopZeroButton.Dispose ();
				HotelShopZeroButton = null;
			}

			if (HotelShopLoadingActivityIndicator != null) {
				HotelShopLoadingActivityIndicator.Dispose ();
				HotelShopLoadingActivityIndicator = null;
			}

			if (HotelShopBasketButton != null) {
				HotelShopBasketButton.Dispose ();
				HotelShopBasketButton = null;
			}
		}
	}
}
