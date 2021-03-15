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
	[Register ("HomeViewController")]
	partial class HomeViewController
	{
		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UIButton ContactButton { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UITableView HomeViewTableView { get; set; }

		[Outlet]
		UIKit.NSLayoutConstraint StatusBarHeightConstraint { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (StatusBarHeightConstraint != null) {
				StatusBarHeightConstraint.Dispose ();
				StatusBarHeightConstraint = null;
			}

			if (ContactButton != null) {
				ContactButton.Dispose ();
				ContactButton = null;
			}

			if (HomeViewTableView != null) {
				HomeViewTableView.Dispose ();
				HomeViewTableView = null;
			}
		}
	}
}
