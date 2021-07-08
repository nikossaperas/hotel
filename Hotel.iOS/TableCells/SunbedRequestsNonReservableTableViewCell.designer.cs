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
		UIKit.UILabel NoReservationRequiredLabel { get; set; }

		[Outlet]
		UIKit.UILabel SunbedNumberLabel { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (SunbedNumberLabel != null) {
				SunbedNumberLabel.Dispose ();
				SunbedNumberLabel = null;
			}

			if (NoReservationRequiredLabel != null) {
				NoReservationRequiredLabel.Dispose ();
				NoReservationRequiredLabel = null;
			}
		}
	}
}
