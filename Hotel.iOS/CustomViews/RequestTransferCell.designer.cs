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
    [Register ("RequestTransferCell")]
    partial class RequestTransferCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel CostUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel DestinationAddressUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel PickUpAddressUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView RequestTransferUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton SendTransferRequestUIButton { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (CostUILabel != null) {
                CostUILabel.Dispose ();
                CostUILabel = null;
            }

            if (DestinationAddressUILabel != null) {
                DestinationAddressUILabel.Dispose ();
                DestinationAddressUILabel = null;
            }

            if (PickUpAddressUILabel != null) {
                PickUpAddressUILabel.Dispose ();
                PickUpAddressUILabel = null;
            }

            if (RequestTransferUIActivityIndicator != null) {
                RequestTransferUIActivityIndicator.Dispose ();
                RequestTransferUIActivityIndicator = null;
            }

            if (SendTransferRequestUIButton != null) {
                SendTransferRequestUIButton.Dispose ();
                SendTransferRequestUIButton = null;
            }
        }
    }
}