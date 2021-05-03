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
	[Register ("BreakfastRequestDetailsViewController")]
	partial class BreakfastRequestDetailsViewController
	{
		[Outlet]
		UIKit.UIButton BreakfastRequestDetailsCloseUIButton { get; set; }

		[Outlet]
		UIKit.UITableView BreakfastRequestDetailsUITableView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BreakfastRequestDetailsCloseUIButton != null) {
				BreakfastRequestDetailsCloseUIButton.Dispose ();
				BreakfastRequestDetailsCloseUIButton = null;
			}

			if (BreakfastRequestDetailsUITableView != null) {
				BreakfastRequestDetailsUITableView.Dispose ();
				BreakfastRequestDetailsUITableView = null;
			}
		}
	}
}
