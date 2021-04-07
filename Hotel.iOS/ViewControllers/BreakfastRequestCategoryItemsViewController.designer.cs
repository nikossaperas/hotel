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
	[Register ("BreakfastRequestCategoryItemsViewController")]
	partial class BreakfastRequestCategoryItemsViewController
	{
		[Outlet]
		UIKit.UIButton AddButton { get; set; }

		[Outlet]
		UIKit.UIButton AddToBreakfastButton { get; set; }

		[Outlet]
		UIKit.NSLayoutConstraint BreakfastRequestBottomSheetDialogViewHeightConstraint { get; set; }

		[Outlet]
		UIKit.UITableView BreakfastRequestCategoryItemsUITableView { get; set; }

		[Outlet]
		UIKit.UIButton CloseButton { get; set; }

		[Outlet]
		UIKit.UIImageView ItemImageView { get; set; }

		[Outlet]
		UIKit.UILabel ItemTitleLabel { get; set; }

		[Outlet]
		UIKit.UILabel QuantityLabel { get; set; }

		[Outlet]
		UIKit.UIButton RemoveButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BreakfastRequestBottomSheetDialogViewHeightConstraint != null) {
				BreakfastRequestBottomSheetDialogViewHeightConstraint.Dispose ();
				BreakfastRequestBottomSheetDialogViewHeightConstraint = null;
			}

			if (BreakfastRequestCategoryItemsUITableView != null) {
				BreakfastRequestCategoryItemsUITableView.Dispose ();
				BreakfastRequestCategoryItemsUITableView = null;
			}

			if (CloseButton != null) {
				CloseButton.Dispose ();
				CloseButton = null;
			}

			if (ItemImageView != null) {
				ItemImageView.Dispose ();
				ItemImageView = null;
			}

			if (ItemTitleLabel != null) {
				ItemTitleLabel.Dispose ();
				ItemTitleLabel = null;
			}

			if (RemoveButton != null) {
				RemoveButton.Dispose ();
				RemoveButton = null;
			}

			if (AddButton != null) {
				AddButton.Dispose ();
				AddButton = null;
			}

			if (QuantityLabel != null) {
				QuantityLabel.Dispose ();
				QuantityLabel = null;
			}

			if (AddToBreakfastButton != null) {
				AddToBreakfastButton.Dispose ();
				AddToBreakfastButton = null;
			}
		}
	}
}
