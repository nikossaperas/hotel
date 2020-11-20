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
    [Register ("BaggageRequestViewController")]
    partial class BaggageRequestViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView BaggageRequestActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIDatePicker BaggageRequestDatePicker { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UISegmentedControl BaggageRequestSegmentedControl { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton BaggageRequestSubmitButton { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (BaggageRequestActivityIndicator != null) {
                BaggageRequestActivityIndicator.Dispose ();
                BaggageRequestActivityIndicator = null;
            }

            if (BaggageRequestDatePicker != null) {
                BaggageRequestDatePicker.Dispose ();
                BaggageRequestDatePicker = null;
            }

            if (BaggageRequestSegmentedControl != null) {
                BaggageRequestSegmentedControl.Dispose ();
                BaggageRequestSegmentedControl = null;
            }

            if (BaggageRequestSubmitButton != null) {
                BaggageRequestSubmitButton.Dispose ();
                BaggageRequestSubmitButton = null;
            }
        }
    }
}