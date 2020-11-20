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
    [Register ("MykonosPopoverMenuViewController")]
    partial class MykonosPopoverMenuViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton EventsUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton InformationUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton MapUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton ThingsToDoButton { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (EventsUIButton != null) {
                EventsUIButton.Dispose ();
                EventsUIButton = null;
            }

            if (InformationUIButton != null) {
                InformationUIButton.Dispose ();
                InformationUIButton = null;
            }

            if (MapUIButton != null) {
                MapUIButton.Dispose ();
                MapUIButton = null;
            }

            if (ThingsToDoButton != null) {
                ThingsToDoButton.Dispose ();
                ThingsToDoButton = null;
            }
        }
    }
}