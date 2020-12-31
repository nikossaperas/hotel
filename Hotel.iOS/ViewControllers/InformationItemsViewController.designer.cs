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
    [Register ("InformationItemsViewController")]
    partial class InformationItemsViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView InfoItemUITableView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView InformationItemsUIActivityIndicator { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (InfoItemUITableView != null) {
                InfoItemUITableView.Dispose ();
                InfoItemUITableView = null;
            }

            if (InformationItemsUIActivityIndicator != null) {
                InformationItemsUIActivityIndicator.Dispose ();
                InformationItemsUIActivityIndicator = null;
            }
        }
    }
}