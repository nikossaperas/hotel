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
	[Register ("TransferRequestPopUpViewController")]
	partial class TransferRequestPopUpViewController
	{
		[Outlet]
		UIKit.UIButton AddLaguageUIButton { get; set; }

		[Outlet]
		UIKit.UIButton AddPassengerUIButton { get; set; }

		[Outlet]
		UIKit.UILabel LaguageCountUILabel { get; set; }

		[Outlet]
		UIKit.UILabel PassengersCountUILabel { get; set; }

		[Outlet]
		UIKit.UIButton RemoveLaguageUIButton { get; set; }

		[Outlet]
		UIKit.UIButton RemovePassengerUIButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (AddPassengerUIButton != null) {
				AddPassengerUIButton.Dispose ();
				AddPassengerUIButton = null;
			}

			if (RemovePassengerUIButton != null) {
				RemovePassengerUIButton.Dispose ();
				RemovePassengerUIButton = null;
			}

			if (PassengersCountUILabel != null) {
				PassengersCountUILabel.Dispose ();
				PassengersCountUILabel = null;
			}

			if (AddLaguageUIButton != null) {
				AddLaguageUIButton.Dispose ();
				AddLaguageUIButton = null;
			}

			if (RemoveLaguageUIButton != null) {
				RemoveLaguageUIButton.Dispose ();
				RemoveLaguageUIButton = null;
			}

			if (LaguageCountUILabel != null) {
				LaguageCountUILabel.Dispose ();
				LaguageCountUILabel = null;
			}
		}
	}
}
