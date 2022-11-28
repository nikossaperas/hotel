// WARNING
//
// This file has been generated automatically by Visual Studio to store outlets and
// actions made in the UI designer. If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace Hotel.iOS.CustomViews
{
	[Register ("BarProductsCell")]
	partial class BarProductsCell
	{
		[Outlet]
		UIKit.UIImageView ProductOneImageView { get; set; }

		[Outlet]
		UIKit.UITextView ProductOneTextView { get; set; }

		[Outlet]
		UIKit.UIImageView ProductTwoImageView { get; set; }

		[Outlet]
		UIKit.UITextView ProductTwoTextView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (ProductOneImageView != null) {
				ProductOneImageView.Dispose ();
				ProductOneImageView = null;
			}

			if (ProductTwoImageView != null) {
				ProductTwoImageView.Dispose ();
				ProductTwoImageView = null;
			}

			if (ProductOneTextView != null) {
				ProductOneTextView.Dispose ();
				ProductOneTextView = null;
			}

			if (ProductTwoTextView != null) {
				ProductTwoTextView.Dispose ();
				ProductTwoTextView = null;
			}
		}
	}
}
