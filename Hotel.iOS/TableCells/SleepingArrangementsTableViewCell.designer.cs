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
    [Register ("SleepingArrangementsTableViewCell")]
    partial class SleepingArrangementsTableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel SleepingArrangementsText { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel SleepingArrangementsTitle { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView SleepingArrangementsUIImageViewOne { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView SleepingArrangementsUIImageViewTwo { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (SleepingArrangementsText != null) {
                SleepingArrangementsText.Dispose ();
                SleepingArrangementsText = null;
            }

            if (SleepingArrangementsTitle != null) {
                SleepingArrangementsTitle.Dispose ();
                SleepingArrangementsTitle = null;
            }

            if (SleepingArrangementsUIImageViewOne != null) {
                SleepingArrangementsUIImageViewOne.Dispose ();
                SleepingArrangementsUIImageViewOne = null;
            }

            if (SleepingArrangementsUIImageViewTwo != null) {
                SleepingArrangementsUIImageViewTwo.Dispose ();
                SleepingArrangementsUIImageViewTwo = null;
            }
        }
    }
}