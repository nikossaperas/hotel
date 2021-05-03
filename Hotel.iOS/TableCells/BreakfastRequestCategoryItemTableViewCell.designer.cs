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
	[Register ("BreakfastRequestCategoryItemTableViewCell")]
	partial class BreakfastRequestCategoryItemTableViewCell
	{
		[Outlet]
		UIKit.UIImageView BreakfastRequestCategoryItemCardImageView { get; set; }

		[Outlet]
		UIKit.UILabel BreakfastRequestCategoryItemCardLabel { get; set; }

		[Outlet]
		UIKit.UIView BreakfastRequestCategoryItemCardView { get; set; }

		[Outlet]
		UIKit.UIView BreakfastRequestCategoryItemCardWrapper { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BreakfastRequestCategoryItemCardView != null) {
				BreakfastRequestCategoryItemCardView.Dispose ();
				BreakfastRequestCategoryItemCardView = null;
			}

			if (BreakfastRequestCategoryItemCardWrapper != null) {
				BreakfastRequestCategoryItemCardWrapper.Dispose ();
				BreakfastRequestCategoryItemCardWrapper = null;
			}

			if (BreakfastRequestCategoryItemCardImageView != null) {
				BreakfastRequestCategoryItemCardImageView.Dispose ();
				BreakfastRequestCategoryItemCardImageView = null;
			}

			if (BreakfastRequestCategoryItemCardLabel != null) {
				BreakfastRequestCategoryItemCardLabel.Dispose ();
				BreakfastRequestCategoryItemCardLabel = null;
			}
		}
	}
}
