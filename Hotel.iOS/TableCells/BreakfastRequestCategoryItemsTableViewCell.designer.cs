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
	[Register ("BreakfastRequestCategoryItemsTableViewCell")]
	partial class BreakfastRequestCategoryItemsTableViewCell
	{
		[Outlet]
		UIKit.UIImageView FirstImageView { get; set; }

		[Outlet]
		UIKit.UILabel FirstLabel { get; set; }

		[Outlet]
		UIKit.UIStackView FirstStackView { get; set; }

		[Outlet]
		UIKit.UIImageView SecondImageView { get; set; }

		[Outlet]
		UIKit.UILabel SecondLabel { get; set; }

		[Outlet]
		UIKit.UIStackView SecondStackView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (FirstLabel != null) {
				FirstLabel.Dispose ();
				FirstLabel = null;
			}

			if (FirstImageView != null) {
				FirstImageView.Dispose ();
				FirstImageView = null;
			}

			if (FirstStackView != null) {
				FirstStackView.Dispose ();
				FirstStackView = null;
			}

			if (SecondLabel != null) {
				SecondLabel.Dispose ();
				SecondLabel = null;
			}

			if (SecondImageView != null) {
				SecondImageView.Dispose ();
				SecondImageView = null;
			}

			if (SecondStackView != null) {
				SecondStackView.Dispose ();
				SecondStackView = null;
			}
		}
	}
}
