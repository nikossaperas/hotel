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
    [Register ("EventsViewController")]
    partial class EventsViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView EventsUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView EventsUITableView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (EventsUIActivityIndicator != null) {
                EventsUIActivityIndicator.Dispose ();
                EventsUIActivityIndicator = null;
            }

            if (EventsUITableView != null) {
                EventsUITableView.Dispose ();
                EventsUITableView = null;
            }
        }
    }
}