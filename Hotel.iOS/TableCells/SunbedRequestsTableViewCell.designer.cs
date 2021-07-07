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
	[Register ("SunbedRequestsTableViewCell")]
	partial class SunbedRequestsTableViewCell
	{
		[Outlet]
		UIKit.UITextView SunbedNumberTextView { get; set; }

		[Outlet]
		UIKit.UIButton TimeIntervalButtonOne { get; set; }

		[Outlet]
		UIKit.UIButton TimeIntervalButtonThree { get; set; }

		[Outlet]
		UIKit.UIButton TimeIntervalButtonTwo { get; set; }

		[Outlet]
		UIKit.UIButton TimeIntervalButtonZero { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (SunbedNumberTextView != null) {
				SunbedNumberTextView.Dispose ();
				SunbedNumberTextView = null;
			}

			if (TimeIntervalButtonOne != null) {
				TimeIntervalButtonOne.Dispose ();
				TimeIntervalButtonOne = null;
			}

			if (TimeIntervalButtonZero != null) {
				TimeIntervalButtonZero.Dispose ();
				TimeIntervalButtonZero = null;
			}

			if (TimeIntervalButtonTwo != null) {
				TimeIntervalButtonTwo.Dispose ();
				TimeIntervalButtonTwo = null;
			}

			if (TimeIntervalButtonThree != null) {
				TimeIntervalButtonThree.Dispose ();
				TimeIntervalButtonThree = null;
			}
		}
	}
}
