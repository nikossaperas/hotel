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
    [Register ("HomeViewController")]
    partial class HomeViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton ContactButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView HomeViewTableView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (ContactButton != null) {
                ContactButton.Dispose ();
                ContactButton = null;
            }

            if (HomeViewTableView != null) {
                HomeViewTableView.Dispose ();
                HomeViewTableView = null;
            }
        }
    }
}