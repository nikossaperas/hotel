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
    [Register ("ThingsToDoItemUITableViewCell")]
    partial class ThingsToDoItemUITableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextView MoreLinkUITextView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel ThingsToDoItemTitleUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel ThingsToDoItemUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (MoreLinkUITextView != null) {
                MoreLinkUITextView.Dispose ();
                MoreLinkUITextView = null;
            }

            if (ThingsToDoItemTitleUILabel != null) {
                ThingsToDoItemTitleUILabel.Dispose ();
                ThingsToDoItemTitleUILabel = null;
            }

            if (ThingsToDoItemUILabel != null) {
                ThingsToDoItemUILabel.Dispose ();
                ThingsToDoItemUILabel = null;
            }
        }
    }
}