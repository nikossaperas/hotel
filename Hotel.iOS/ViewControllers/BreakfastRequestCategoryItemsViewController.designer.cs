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
		UIKit.UIActivityIndicatorView AddToBreakfastActivityIndicator { get; set; }

		[Outlet]
		UIKit.UIButton AddToBreakfastButton { get; set; }

		[Outlet]
		UIKit.UIButton BasketButton { get; set; }

		[Outlet]
		UIKit.UIView BottomSheetBackgroundView { get; set; }

		[Outlet]
		UIKit.UIView BottomSheetDialogView { get; set; }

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
			if (AddButton != null) {
				AddButton.Dispose ();
				AddButton = null;
			}

			if (AddToBreakfastButton != null) {
				AddToBreakfastButton.Dispose ();
				AddToBreakfastButton = null;
			}

			if (BasketButton != null) {
				BasketButton.Dispose ();
				BasketButton = null;
			}

			if (BottomSheetBackgroundView != null) {
				BottomSheetBackgroundView.Dispose ();
				BottomSheetBackgroundView = null;
			}

			if (BottomSheetDialogView != null) {
				BottomSheetDialogView.Dispose ();
				BottomSheetDialogView = null;
			}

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

			if (QuantityLabel != null) {
				QuantityLabel.Dispose ();
				QuantityLabel = null;
			}

			if (RemoveButton != null) {
				RemoveButton.Dispose ();
				RemoveButton = null;
			}

			if (AddToBreakfastActivityIndicator != null) {
				AddToBreakfastActivityIndicator.Dispose ();
				AddToBreakfastActivityIndicator = null;
			}
		}
	}
}
