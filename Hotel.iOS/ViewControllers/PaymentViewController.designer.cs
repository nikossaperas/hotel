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

namespace IlianthosHouses
{
    [Register ("PaymentViewController")]
    partial class PaymentViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextField CardCVVUITextFiled { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextField CardExpirationMonthYearUITextField { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CardFormUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextField CardNumberUITextFiled { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView PaymentUIActivityIndicatorView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton PayUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel TotalCostUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (CardCVVUITextFiled != null) {
                CardCVVUITextFiled.Dispose ();
                CardCVVUITextFiled = null;
            }

            if (CardExpirationMonthYearUITextField != null) {
                CardExpirationMonthYearUITextField.Dispose ();
                CardExpirationMonthYearUITextField = null;
            }

            if (CardFormUIView != null) {
                CardFormUIView.Dispose ();
                CardFormUIView = null;
            }

            if (CardNumberUITextFiled != null) {
                CardNumberUITextFiled.Dispose ();
                CardNumberUITextFiled = null;
            }

            if (PaymentUIActivityIndicatorView != null) {
                PaymentUIActivityIndicatorView.Dispose ();
                PaymentUIActivityIndicatorView = null;
            }

            if (PayUIButton != null) {
                PayUIButton.Dispose ();
                PayUIButton = null;
            }

            if (TotalCostUILabel != null) {
                TotalCostUILabel.Dispose ();
                TotalCostUILabel = null;
            }
        }
    }
}