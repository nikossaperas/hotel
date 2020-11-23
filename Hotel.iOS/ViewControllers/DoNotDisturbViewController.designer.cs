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
    [Register ("DoNotDisturbViewController")]
    partial class DoNotDisturbViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView DoNotDisturbUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton DoNotDisturbUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIDatePicker DoNotDisturbUIDatePicker { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (DoNotDisturbUIActivityIndicator != null) {
                DoNotDisturbUIActivityIndicator.Dispose ();
                DoNotDisturbUIActivityIndicator = null;
            }

            if (DoNotDisturbUIButton != null) {
                DoNotDisturbUIButton.Dispose ();
                DoNotDisturbUIButton = null;
            }

            if (DoNotDisturbUIDatePicker != null) {
                DoNotDisturbUIDatePicker.Dispose ();
                DoNotDisturbUIDatePicker = null;
            }
        }
    }
}