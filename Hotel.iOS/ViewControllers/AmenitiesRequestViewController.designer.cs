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
    [Register ("AmenitiesRequestViewController")]
    partial class AmenitiesRequestViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView AmenitiesAvailiableUITableView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView AmenitiesRequestUIActivityindicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton AmenitiesRequestUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel AmenitiesRequestUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (AmenitiesAvailiableUITableView != null) {
                AmenitiesAvailiableUITableView.Dispose ();
                AmenitiesAvailiableUITableView = null;
            }

            if (AmenitiesRequestUIActivityindicator != null) {
                AmenitiesRequestUIActivityindicator.Dispose ();
                AmenitiesRequestUIActivityindicator = null;
            }

            if (AmenitiesRequestUIButton != null) {
                AmenitiesRequestUIButton.Dispose ();
                AmenitiesRequestUIButton = null;
            }

            if (AmenitiesRequestUILabel != null) {
                AmenitiesRequestUILabel.Dispose ();
                AmenitiesRequestUILabel = null;
            }
        }
    }
}