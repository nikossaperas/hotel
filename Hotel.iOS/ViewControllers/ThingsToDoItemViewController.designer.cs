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
    [Register ("ThingsToDoItemViewController")]
    partial class ThingsToDoItemViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView ThingsToDoItemUITableView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (ThingsToDoItemUITableView != null) {
                ThingsToDoItemUITableView.Dispose ();
                ThingsToDoItemUITableView = null;
            }
        }
    }
}