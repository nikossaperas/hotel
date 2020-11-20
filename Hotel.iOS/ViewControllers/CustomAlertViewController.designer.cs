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
    [Register ("CustomAlertViewController")]
    partial class CustomAlertViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CustomAlertImageWrapperUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton CustomAlertUIBottonPositive { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton CustomAlertUIButtonNegative { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel CustomAlertUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CustomAlertWrapperUIView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (CustomAlertImageWrapperUIView != null) {
                CustomAlertImageWrapperUIView.Dispose ();
                CustomAlertImageWrapperUIView = null;
            }

            if (CustomAlertUIBottonPositive != null) {
                CustomAlertUIBottonPositive.Dispose ();
                CustomAlertUIBottonPositive = null;
            }

            if (CustomAlertUIButtonNegative != null) {
                CustomAlertUIButtonNegative.Dispose ();
                CustomAlertUIButtonNegative = null;
            }

            if (CustomAlertUILabel != null) {
                CustomAlertUILabel.Dispose ();
                CustomAlertUILabel = null;
            }

            if (CustomAlertWrapperUIView != null) {
                CustomAlertWrapperUIView.Dispose ();
                CustomAlertWrapperUIView = null;
            }
        }
    }
}