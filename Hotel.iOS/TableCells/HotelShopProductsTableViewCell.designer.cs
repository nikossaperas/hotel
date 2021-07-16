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
	[Register ("HotelShopProductsTableViewCell")]
	partial class HotelShopProductsTableViewCell
	{
		[Outlet]
		UIKit.UIImageView HotelShopProductOneImageView { get; set; }

		[Outlet]
		UIKit.UILabel HotelShopProductOnePriceLabel { get; set; }

		[Outlet]
		UIKit.UILabel HotelShopProductOneTitleLabel { get; set; }

		[Outlet]
		UIKit.UIImageView HotelShopProductTwoImageView { get; set; }

		[Outlet]
		UIKit.UILabel HotelShopProductTwoPriceLabel { get; set; }

		[Outlet]
		UIKit.UILabel HotelShopProductTwoTitleLabel { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (HotelShopProductOneImageView != null) {
				HotelShopProductOneImageView.Dispose ();
				HotelShopProductOneImageView = null;
			}

			if (HotelShopProductTwoImageView != null) {
				HotelShopProductTwoImageView.Dispose ();
				HotelShopProductTwoImageView = null;
			}

			if (HotelShopProductOneTitleLabel != null) {
				HotelShopProductOneTitleLabel.Dispose ();
				HotelShopProductOneTitleLabel = null;
			}

			if (HotelShopProductOnePriceLabel != null) {
				HotelShopProductOnePriceLabel.Dispose ();
				HotelShopProductOnePriceLabel = null;
			}

			if (HotelShopProductTwoTitleLabel != null) {
				HotelShopProductTwoTitleLabel.Dispose ();
				HotelShopProductTwoTitleLabel = null;
			}

			if (HotelShopProductTwoPriceLabel != null) {
				HotelShopProductTwoPriceLabel.Dispose ();
				HotelShopProductTwoPriceLabel = null;
			}
		}
	}
}
