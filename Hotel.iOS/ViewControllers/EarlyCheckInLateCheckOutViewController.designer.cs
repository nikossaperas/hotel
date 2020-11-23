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
    [Register ("EarlyCheckInLateCheckOutViewController")]
    partial class EarlyCheckInLateCheckOutViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel EarlyChckInLateCheckOutUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView EarlyCheckInLateCheckOutUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton EarlyCheckInLateCheckOutUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIDatePicker EarlyCheckInLateCheckOutUIDatePicker { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (EarlyChckInLateCheckOutUILabel != null) {
                EarlyChckInLateCheckOutUILabel.Dispose ();
                EarlyChckInLateCheckOutUILabel = null;
            }

            if (EarlyCheckInLateCheckOutUIActivityIndicator != null) {
                EarlyCheckInLateCheckOutUIActivityIndicator.Dispose ();
                EarlyCheckInLateCheckOutUIActivityIndicator = null;
            }

            if (EarlyCheckInLateCheckOutUIButton != null) {
                EarlyCheckInLateCheckOutUIButton.Dispose ();
                EarlyCheckInLateCheckOutUIButton = null;
            }

            if (EarlyCheckInLateCheckOutUIDatePicker != null) {
                EarlyCheckInLateCheckOutUIDatePicker.Dispose ();
                EarlyCheckInLateCheckOutUIDatePicker = null;
            }
        }
    }
}