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
	[Register ("WineRequestViewController")]
	partial class WineRequestViewController
	{
		[Outlet]
		UIKit.NSLayoutConstraint BarLineBottomLayoutConstraint { get; set; }

		[Outlet]
		UIKit.NSLayoutConstraint BarLineTopLayoutConstraint { get; set; }

		[Outlet]
		UIKit.NSLayoutConstraint BarmanTopLayoutConstraint { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BarLineBottomLayoutConstraint != null) {
				BarLineBottomLayoutConstraint.Dispose ();
				BarLineBottomLayoutConstraint = null;
			}

			if (BarmanTopLayoutConstraint != null) {
				BarmanTopLayoutConstraint.Dispose ();
				BarmanTopLayoutConstraint = null;
			}

			if (BarLineTopLayoutConstraint != null) {
				BarLineTopLayoutConstraint.Dispose ();
				BarLineTopLayoutConstraint = null;
			}
		}
	}
}
