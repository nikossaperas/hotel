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
	[Register ("ECheckInSubmitViewController")]
	partial class ECheckInSubmitViewController
	{
		[Outlet]
		UIKit.UIImageView IdentificationDocumentImageView { get; set; }

		[Outlet]
		UIKit.UIActivityIndicatorView SendActivityIndicator { get; set; }

		[Outlet]
		UIKit.UIButton SendButton { get; set; }

		[Outlet]
		UIKit.UIImageView SignatureImageView { get; set; }

		[Outlet]
		UIKit.UITextView TermsTextView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (TermsTextView != null) {
				TermsTextView.Dispose ();
				TermsTextView = null;
			}

			if (SignatureImageView != null) {
				SignatureImageView.Dispose ();
				SignatureImageView = null;
			}

			if (IdentificationDocumentImageView != null) {
				IdentificationDocumentImageView.Dispose ();
				IdentificationDocumentImageView = null;
			}

			if (SendButton != null) {
				SendButton.Dispose ();
				SendButton = null;
			}

			if (SendActivityIndicator != null) {
				SendActivityIndicator.Dispose ();
				SendActivityIndicator = null;
			}
		}
	}
}
