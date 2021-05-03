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
	[Register ("BreakfastRequestDetailsItemTableViewCell")]
	partial class BreakfastRequestDetailsItemTableViewCell
	{
		[Outlet]
		UIKit.UILabel BreakfastRequestDetailsItemQuantityUILabel { get; set; }

		[Outlet]
		UIKit.UILabel BreakfastRequestDetailsItemTitleUILabel { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BreakfastRequestDetailsItemQuantityUILabel != null) {
				BreakfastRequestDetailsItemQuantityUILabel.Dispose ();
				BreakfastRequestDetailsItemQuantityUILabel = null;
			}

			if (BreakfastRequestDetailsItemTitleUILabel != null) {
				BreakfastRequestDetailsItemTitleUILabel.Dispose ();
				BreakfastRequestDetailsItemTitleUILabel = null;
			}
		}
	}
}
