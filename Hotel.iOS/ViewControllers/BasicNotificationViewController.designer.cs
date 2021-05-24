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
	[Register ("BasicNotificationViewController")]
	partial class BasicNotificationViewController
	{
		[Outlet]
		UIKit.UILabel BasicNotificationUILabel { get; set; }

		[Outlet]
		UIKit.UIView BasicNotificationWrapperView { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BasicNotificationWrapperView != null) {
				BasicNotificationWrapperView.Dispose ();
				BasicNotificationWrapperView = null;
			}

			if (BasicNotificationUILabel != null) {
				BasicNotificationUILabel.Dispose ();
				BasicNotificationUILabel = null;
			}
		}
	}
}
