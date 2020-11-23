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
    [Register ("TransferRequestPickUpCell")]
    partial class TransferRequestPickUpCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel PickUpAddressUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView PickUpLocationUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton SetPickUpLocationUIButton { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (PickUpAddressUILabel != null) {
                PickUpAddressUILabel.Dispose ();
                PickUpAddressUILabel = null;
            }

            if (PickUpLocationUIActivityIndicator != null) {
                PickUpLocationUIActivityIndicator.Dispose ();
                PickUpLocationUIActivityIndicator = null;
            }

            if (SetPickUpLocationUIButton != null) {
                SetPickUpLocationUIButton.Dispose ();
                SetPickUpLocationUIButton = null;
            }
        }
    }
}