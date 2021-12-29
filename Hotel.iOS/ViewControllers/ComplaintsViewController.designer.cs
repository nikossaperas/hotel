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
	[Register ("ComplaintsViewController")]
	partial class ComplaintsViewController
	{
		[Outlet]
		UIKit.UITextView ComplaintsTextView { get; set; }

		[Outlet]
		UIKit.UIActivityIndicatorView SubmitComplaintActivityIndicator { get; set; }

		[Outlet]
		UIKit.UIButton SubmitComplaintButton { get; set; }

		[Outlet]
		UIKit.NSLayoutConstraint TextViewConstraint { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (SubmitComplaintActivityIndicator != null) {
				SubmitComplaintActivityIndicator.Dispose ();
				SubmitComplaintActivityIndicator = null;
			}

			if (SubmitComplaintButton != null) {
				SubmitComplaintButton.Dispose ();
				SubmitComplaintButton = null;
			}

			if (TextViewConstraint != null) {
				TextViewConstraint.Dispose ();
				TextViewConstraint = null;
			}

			if (ComplaintsTextView != null) {
				ComplaintsTextView.Dispose ();
				ComplaintsTextView = null;
			}
		}
	}
}
