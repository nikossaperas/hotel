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
    [Register ("TransferRequestDestinationCell")]
    partial class TransferRequestDestinationCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel DestinationAddressUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView DestinationLocationUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton SetDestinationLocationUIButton { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (DestinationAddressUILabel != null) {
                DestinationAddressUILabel.Dispose ();
                DestinationAddressUILabel = null;
            }

            if (DestinationLocationUIActivityIndicator != null) {
                DestinationLocationUIActivityIndicator.Dispose ();
                DestinationLocationUIActivityIndicator = null;
            }

            if (SetDestinationLocationUIButton != null) {
                SetDestinationLocationUIButton.Dispose ();
                SetDestinationLocationUIButton = null;
            }
        }
    }
}