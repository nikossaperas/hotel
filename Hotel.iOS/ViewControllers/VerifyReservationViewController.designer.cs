// WARNING
//
// This file has been generated automatically by Visual Studio from the outlets and
// actions declared in your storyboard file.
// Manual changes to this file will not be maintained.
//
using Foundation;
using System;
using System.CodeDom.Compiler;
using UIKit;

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
        }
    }
}