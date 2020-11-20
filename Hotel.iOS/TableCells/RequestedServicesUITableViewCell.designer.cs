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
    [Register ("RequestedServicesUITableViewCell")]
    partial class RequestedServicesUITableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton RequestedServiceItemButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel RequestedServiceItemDataUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton RequestedServiceItemInProgressButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel RequestedServiceItemRequestedOnUILAbel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel RequestedServiceItemStatusUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel RequestedServiceItemTotalLabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel RequestedServiceItemTypeTitleUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView RequestedServicesItemCardUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView RequestedServicesItemCardViewContentUIView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (RequestedServiceItemButton != null) {
                RequestedServiceItemButton.Dispose ();
                RequestedServiceItemButton = null;
            }

            if (RequestedServiceItemDataUILabel != null) {
                RequestedServiceItemDataUILabel.Dispose ();
                RequestedServiceItemDataUILabel = null;
            }

            if (RequestedServiceItemInProgressButton != null) {
                RequestedServiceItemInProgressButton.Dispose ();
                RequestedServiceItemInProgressButton = null;
            }

            if (RequestedServiceItemRequestedOnUILAbel != null) {
                RequestedServiceItemRequestedOnUILAbel.Dispose ();
                RequestedServiceItemRequestedOnUILAbel = null;
            }

            if (RequestedServiceItemStatusUILabel != null) {
                RequestedServiceItemStatusUILabel.Dispose ();
                RequestedServiceItemStatusUILabel = null;
            }

            if (RequestedServiceItemTotalLabel != null) {
                RequestedServiceItemTotalLabel.Dispose ();
                RequestedServiceItemTotalLabel = null;
            }

            if (RequestedServiceItemTypeTitleUILabel != null) {
                RequestedServiceItemTypeTitleUILabel.Dispose ();
                RequestedServiceItemTypeTitleUILabel = null;
            }

            if (RequestedServicesItemCardUIView != null) {
                RequestedServicesItemCardUIView.Dispose ();
                RequestedServicesItemCardUIView = null;
            }

            if (RequestedServicesItemCardViewContentUIView != null) {
                RequestedServicesItemCardViewContentUIView.Dispose ();
                RequestedServicesItemCardViewContentUIView = null;
            }
        }
    }
}