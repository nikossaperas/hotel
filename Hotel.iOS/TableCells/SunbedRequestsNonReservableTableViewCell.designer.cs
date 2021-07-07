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
	[Register ("SunbedRequestsNonReservableTableViewCell")]
	partial class SunbedRequestsNonReservableTableViewCell
	{
		[Outlet]
		UIKit.UITextView NoReservationRequiredTextView { get; set; }

		[Outlet]
		UIKit.UITextView SunbedNumberTextView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (NoReservationRequiredTextView != null) {
				NoReservationRequiredTextView.Dispose ();
				NoReservationRequiredTextView = null;
			}

			if (SunbedNumberTextView != null) {
				SunbedNumberTextView.Dispose ();
				SunbedNumberTextView = null;
			}
		}
	}
}
