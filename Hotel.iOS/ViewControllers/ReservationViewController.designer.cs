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
    [Register ("ReservationViewController")]
    partial class ReservationViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView PageViewConotrllerWrapper { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UISegmentedControl ReservationUISegmentedControl { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (PageViewConotrllerWrapper != null) {
                PageViewConotrllerWrapper.Dispose ();
                PageViewConotrllerWrapper = null;
            }

            if (ReservationUISegmentedControl != null) {
                ReservationUISegmentedControl.Dispose ();
                ReservationUISegmentedControl = null;
            }
        }
    }
}