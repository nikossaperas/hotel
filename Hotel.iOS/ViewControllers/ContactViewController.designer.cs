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
	[Register ("ContactViewController")]
	partial class ContactViewController
	{
		[Outlet]
		UIKit.UIButton ComplaintsUIButton { get; set; }

		[Outlet]
		UIKit.UIView ComplaintsUIView { get; set; }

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

			if (ComplaintsUIButton != null) {
				ComplaintsUIButton.Dispose ();
				ComplaintsUIButton = null;
			}

			if (ComplaintsUIView != null) {
				ComplaintsUIView.Dispose ();
				ComplaintsUIView = null;
			}
		}
	}
}
