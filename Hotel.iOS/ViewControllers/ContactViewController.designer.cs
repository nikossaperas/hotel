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
    [Register ("ContactViewController")]
    partial class ContactViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton MailUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView MailUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton PhoneUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView PhoneUIView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (MailUIButton != null) {
                MailUIButton.Dispose ();
                MailUIButton = null;
            }

            if (MailUIView != null) {
                MailUIView.Dispose ();
                MailUIView = null;
            }

            if (PhoneUIButton != null) {
                PhoneUIButton.Dispose ();
                PhoneUIButton = null;
            }

            if (PhoneUIView != null) {
                PhoneUIView.Dispose ();
                PhoneUIView = null;
            }
        }
    }
}