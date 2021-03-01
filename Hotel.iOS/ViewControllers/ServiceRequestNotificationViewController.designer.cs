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
    [Register ("ServiceRequestNotificationViewController")]
    partial class ServiceRequestNotificationViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView ServiceRequestNotificationImageUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel ServiceRequestnotificationUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (ServiceRequestNotificationImageUIView != null) {
                ServiceRequestNotificationImageUIView.Dispose ();
                ServiceRequestNotificationImageUIView = null;
            }

            if (ServiceRequestnotificationUILabel != null) {
                ServiceRequestnotificationUILabel.Dispose ();
                ServiceRequestnotificationUILabel = null;
            }
        }
    }
}