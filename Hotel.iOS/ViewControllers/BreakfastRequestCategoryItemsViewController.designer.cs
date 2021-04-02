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
		UIKit.NSLayoutConstraint BreakfastRequestBottomSheetDialogViewHeightConstraint { get; set; }

		[Outlet]
		UIKit.UITableView BreakfastRequestCategoryItemsUITableView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BreakfastRequestCategoryItemsUITableView != null) {
				BreakfastRequestCategoryItemsUITableView.Dispose ();
				BreakfastRequestCategoryItemsUITableView = null;
			}

			if (BreakfastRequestBottomSheetDialogViewHeightConstraint != null) {
				BreakfastRequestBottomSheetDialogViewHeightConstraint.Dispose ();
				BreakfastRequestBottomSheetDialogViewHeightConstraint = null;
			}
		}
	}
}
