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
    [Register ("EventViewController")]
    partial class EventViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel EventDescriptionUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView EventUIImageView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (EventDescriptionUILabel != null) {
                EventDescriptionUILabel.Dispose ();
                EventDescriptionUILabel = null;
            }

            if (EventUIImageView != null) {
                EventUIImageView.Dispose ();
                EventUIImageView = null;
            }
        }
    }
}