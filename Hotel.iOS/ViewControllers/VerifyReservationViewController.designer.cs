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
	[Register ("VerifyReservationViewController")]
	partial class VerifyReservationViewController
	{
		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UIView AccountElementsUIView { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UILabel AccountUILabel { get; set; }

		[Outlet]
		UIKit.UIButton ECheckInButton { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UIButton LogOutUIButton { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UIButton QRCodeUIButton { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UIActivityIndicatorView ReservationFormUIActivityIndicator { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UITextField VerifyReservationTextField { get; set; }

		[Outlet]
		[GeneratedCode ("iOS Designer", "1.0")]
		UIKit.UIButton VerifyReservationUIButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (AccountElementsUIView != null) {
				AccountElementsUIView.Dispose ();
				AccountElementsUIView = null;
			}

			if (AccountUILabel != null) {
				AccountUILabel.Dispose ();
				AccountUILabel = null;
			}

			if (LogOutUIButton != null) {
				LogOutUIButton.Dispose ();
				LogOutUIButton = null;
			}

			if (QRCodeUIButton != null) {
				QRCodeUIButton.Dispose ();
				QRCodeUIButton = null;
			}

			if (ReservationFormUIActivityIndicator != null) {
				ReservationFormUIActivityIndicator.Dispose ();
				ReservationFormUIActivityIndicator = null;
			}

			if (VerifyReservationTextField != null) {
				VerifyReservationTextField.Dispose ();
				VerifyReservationTextField = null;
			}

			if (VerifyReservationUIButton != null) {
				VerifyReservationUIButton.Dispose ();
				VerifyReservationUIButton = null;
			}

			if (ECheckInButton != null) {
				ECheckInButton.Dispose ();
				ECheckInButton = null;
			}
		}
	}
}
