// WARNING
//
// This file has been generated automatically by Visual Studio to store outlets and
// actions made in the UI designer. If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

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
		UIKit.UIImageView InfoItemUILoadingImageView { get; set; }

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

			if (InfoItemUILoadingImageView != null) {
				InfoItemUILoadingImageView.Dispose ();
				InfoItemUILoadingImageView = null;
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
