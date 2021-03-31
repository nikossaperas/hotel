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
		UIKit.UIButton FirstButton { get; set; }

		[Outlet]
		UIKit.UILabel FirstLabel { get; set; }

		[Outlet]
		UIKit.UIStackView FirstStackView { get; set; }

		[Outlet]
		UIKit.UIButton SecondButton { get; set; }

		[Outlet]
		UIKit.UILabel SecondLabel { get; set; }

		[Outlet]
		UIKit.UIStackView SecondStackView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (FirstStackView != null) {
				FirstStackView.Dispose ();
				FirstStackView = null;
			}

			if (FirstButton != null) {
				FirstButton.Dispose ();
				FirstButton = null;
			}

			if (FirstLabel != null) {
				FirstLabel.Dispose ();
				FirstLabel = null;
			}

			if (SecondStackView != null) {
				SecondStackView.Dispose ();
				SecondStackView = null;
			}

			if (SecondButton != null) {
				SecondButton.Dispose ();
				SecondButton = null;
			}

			if (SecondLabel != null) {
				SecondLabel.Dispose ();
				SecondLabel = null;
			}
		}
	}
}
