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
	[Register ("ECheckInIdentificationDocumentViewController")]
	partial class ECheckInIdentificationDocumentViewController
	{
		[Outlet]
		UIKit.UIButton CaptureButton { get; set; }

		[Outlet]
		UIKit.UIButton CaptureOKButton { get; set; }

		[Outlet]
		UIKit.UIImageView IdentityImageView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (CaptureButton != null) {
				CaptureButton.Dispose ();
				CaptureButton = null;
			}

			if (CaptureOKButton != null) {
				CaptureOKButton.Dispose ();
				CaptureOKButton = null;
			}

			if (IdentityImageView != null) {
				IdentityImageView.Dispose ();
				IdentityImageView = null;
			}
		}
	}
}
