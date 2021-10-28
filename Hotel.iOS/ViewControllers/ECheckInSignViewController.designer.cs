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
	[Register ("ECheckInSignViewController")]
	partial class ECheckInSignViewController
	{
		[Outlet]
		Hotel.iOS.CustomViews.SignaturePad.SignaturePadView ECheckInSignaturePadView { get; set; }

		[Outlet]
		UIKit.UIButton SignatureOKButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (ECheckInSignaturePadView != null) {
				ECheckInSignaturePadView.Dispose ();
				ECheckInSignaturePadView = null;
			}

			if (SignatureOKButton != null) {
				SignatureOKButton.Dispose ();
				SignatureOKButton = null;
			}
		}
	}
}
