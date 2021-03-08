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
    [Register ("InfoItemUITableViewCell")]
    partial class InfoItemUITableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView BottomUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CardUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIView CardViewContentUIView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel InfoItemContentUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIStackView InfoItemsUIStackView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel InfoItemTitleUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView InfoItemUIImageView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextView MoreLinkUITextView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton ShareUIButton { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (BottomUIView != null) {
                BottomUIView.Dispose ();
                BottomUIView = null;
            }

            if (CardUIView != null) {
                CardUIView.Dispose ();
                CardUIView = null;
            }

            if (CardViewContentUIView != null) {
                CardViewContentUIView.Dispose ();
                CardViewContentUIView = null;
            }

            if (InfoItemContentUILabel != null) {
                InfoItemContentUILabel.Dispose ();
                InfoItemContentUILabel = null;
            }

            if (InfoItemsUIStackView != null) {
                InfoItemsUIStackView.Dispose ();
                InfoItemsUIStackView = null;
            }

            if (InfoItemTitleUILabel != null) {
                InfoItemTitleUILabel.Dispose ();
                InfoItemTitleUILabel = null;
            }

            if (InfoItemUIImageView != null) {
                InfoItemUIImageView.Dispose ();
                InfoItemUIImageView = null;
            }

            if (MoreLinkUITextView != null) {
                MoreLinkUITextView.Dispose ();
                MoreLinkUITextView = null;
            }

            if (ShareUIButton != null) {
                ShareUIButton.Dispose ();
                ShareUIButton = null;
            }
        }
    }
}