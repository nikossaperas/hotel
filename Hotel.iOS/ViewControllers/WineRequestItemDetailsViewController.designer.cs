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
	[Register ("WineRequestItemDetailsViewController")]
	partial class WineRequestItemDetailsViewController
	{
		[Outlet]
		UIKit.UIButton AddQuantityButton { get; set; }

		[Outlet]
		UIKit.UIButton BasketButton { get; set; }

		[Outlet]
		UIKit.UIButton OKButton { get; set; }

		[Outlet]
		UIKit.UILabel ProductDescriptionLabel { get; set; }

		[Outlet]
		UIKit.UIImageView ProductImageView { get; set; }

		[Outlet]
		UIKit.UILabel ProductPriceLabel { get; set; }

		[Outlet]
		UIKit.UILabel ProductTitleLabel { get; set; }

		[Outlet]
		UIKit.UILabel QuantityLabel { get; set; }

		[Outlet]
		UIKit.UIButton RemoveQuantityButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (ProductImageView != null) {
				ProductImageView.Dispose ();
				ProductImageView = null;
			}

			if (ProductTitleLabel != null) {
				ProductTitleLabel.Dispose ();
				ProductTitleLabel = null;
			}

			if (ProductDescriptionLabel != null) {
				ProductDescriptionLabel.Dispose ();
				ProductDescriptionLabel = null;
			}

			if (ProductPriceLabel != null) {
				ProductPriceLabel.Dispose ();
				ProductPriceLabel = null;
			}

			if (AddQuantityButton != null) {
				AddQuantityButton.Dispose ();
				AddQuantityButton = null;
			}

			if (QuantityLabel != null) {
				QuantityLabel.Dispose ();
				QuantityLabel = null;
			}

			if (RemoveQuantityButton != null) {
				RemoveQuantityButton.Dispose ();
				RemoveQuantityButton = null;
			}

			if (OKButton != null) {
				OKButton.Dispose ();
				OKButton = null;
			}

			if (BasketButton != null) {
				BasketButton.Dispose ();
				BasketButton = null;
			}
		}
	}
}
