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
    [Register ("WhetherNotificationUIViewController")]
    partial class WhetherNotificationUIViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CardMapContainerUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CardMapUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView ChartView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel NotificationMessageUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (CardMapContainerUIView != null) {
                CardMapContainerUIView.Dispose ();
                CardMapContainerUIView = null;
            }

            if (CardMapUIView != null) {
                CardMapUIView.Dispose ();
                CardMapUIView = null;
            }

            if (ChartView != null) {
                ChartView.Dispose ();
                ChartView = null;
            }

            if (NotificationMessageUILabel != null) {
                NotificationMessageUILabel.Dispose ();
                NotificationMessageUILabel = null;
            }
        }
    }
}