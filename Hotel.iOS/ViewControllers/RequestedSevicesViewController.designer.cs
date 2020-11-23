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
    [Register ("RequestedSevicesViewController")]
    partial class RequestedSevicesViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel RequestedServiceItemsUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView RequestedServicesUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView RequestedServicesUITableView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (RequestedServiceItemsUILabel != null) {
                RequestedServiceItemsUILabel.Dispose ();
                RequestedServiceItemsUILabel = null;
            }

            if (RequestedServicesUIActivityIndicator != null) {
                RequestedServicesUIActivityIndicator.Dispose ();
                RequestedServicesUIActivityIndicator = null;
            }

            if (RequestedServicesUITableView != null) {
                RequestedServicesUITableView.Dispose ();
                RequestedServicesUITableView = null;
            }
        }
    }
}