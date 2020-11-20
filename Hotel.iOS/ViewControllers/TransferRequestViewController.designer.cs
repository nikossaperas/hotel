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
    [Register ("TransferRequestViewController")]
    partial class TransferRequestViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton BackButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView MapLoadingWrapperUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView MapViewWrapper { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView TransferRequestCheckBoxesUITableView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UICollectionView TransferRequestUICollectionView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (BackButton != null) {
                BackButton.Dispose ();
                BackButton = null;
            }

            if (MapLoadingWrapperUIView != null) {
                MapLoadingWrapperUIView.Dispose ();
                MapLoadingWrapperUIView = null;
            }

            if (MapViewWrapper != null) {
                MapViewWrapper.Dispose ();
                MapViewWrapper = null;
            }

            if (TransferRequestCheckBoxesUITableView != null) {
                TransferRequestCheckBoxesUITableView.Dispose ();
                TransferRequestCheckBoxesUITableView = null;
            }

            if (TransferRequestUICollectionView != null) {
                TransferRequestUICollectionView.Dispose ();
                TransferRequestUICollectionView = null;
            }
        }
    }
}