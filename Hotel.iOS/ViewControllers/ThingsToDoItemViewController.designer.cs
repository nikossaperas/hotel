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
	[Register ("ThingsToDoItemViewController")]
	partial class ThingsToDoItemViewController
	{
		[Outlet]
		UIKit.NSLayoutConstraint StatusBarTopConstraint { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UITableView ThingsToDoItemUITableView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (ThingsToDoItemUITableView != null) {
				ThingsToDoItemUITableView.Dispose ();
				ThingsToDoItemUITableView = null;
			}

			if (StatusBarTopConstraint != null) {
				StatusBarTopConstraint.Dispose ();
				StatusBarTopConstraint = null;
			}
		}
	}
}
