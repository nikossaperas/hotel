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
	[Register ("ECheckInTermsViewController")]
	partial class ECheckInTermsViewController
	{
		[Outlet]
		UIKit.UIButton GoToStepTwoButton { get; set; }

		[Outlet]
		UIKit.UIImageView SignatureImageView { get; set; }

		[Outlet]
		UIKit.UIButton SignButton { get; set; }

		[Outlet]
		UIKit.UITextView TermsTextView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (GoToStepTwoButton != null) {
				GoToStepTwoButton.Dispose ();
				GoToStepTwoButton = null;
			}

			if (SignatureImageView != null) {
				SignatureImageView.Dispose ();
				SignatureImageView = null;
			}

			if (SignButton != null) {
				SignButton.Dispose ();
				SignButton = null;
			}

			if (TermsTextView != null) {
				TermsTextView.Dispose ();
				TermsTextView = null;
			}
		}
	}
}
