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
    [Register ("PaymentMethodSelectionViewController")]
    partial class PaymentMethodSelectionViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView ChargeTheRoomActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton ChargeTheRoomButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView ChargeTheRoomImageView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView ChargeTheRoomWrapper { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton CreditCardButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView CreditCardImageView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CreditCardWrapper { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (ChargeTheRoomActivityIndicator != null) {
                ChargeTheRoomActivityIndicator.Dispose ();
                ChargeTheRoomActivityIndicator = null;
            }

            if (ChargeTheRoomButton != null) {
                ChargeTheRoomButton.Dispose ();
                ChargeTheRoomButton = null;
            }

            if (ChargeTheRoomImageView != null) {
                ChargeTheRoomImageView.Dispose ();
                ChargeTheRoomImageView = null;
            }

            if (ChargeTheRoomWrapper != null) {
                ChargeTheRoomWrapper.Dispose ();
                ChargeTheRoomWrapper = null;
            }

            if (CreditCardButton != null) {
                CreditCardButton.Dispose ();
                CreditCardButton = null;
            }

            if (CreditCardImageView != null) {
                CreditCardImageView.Dispose ();
                CreditCardImageView = null;
            }

            if (CreditCardWrapper != null) {
                CreditCardWrapper.Dispose ();
                CreditCardWrapper = null;
            }
        }
    }
}