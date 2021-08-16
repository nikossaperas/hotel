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
	[Register ("WineRequestDetailsViewController")]
	partial class WineRequestDetailsViewController
	{
		[Outlet]
		UIKit.UIButton WineRequestDetailsCloseUIButton { get; set; }

		[Outlet]
		UIKit.UITableView WineRequestDetailsTableView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (WineRequestDetailsCloseUIButton != null) {
				WineRequestDetailsCloseUIButton.Dispose ();
				WineRequestDetailsCloseUIButton = null;
			}

			if (WineRequestDetailsTableView != null) {
				WineRequestDetailsTableView.Dispose ();
				WineRequestDetailsTableView = null;
			}
		}
	}
}
