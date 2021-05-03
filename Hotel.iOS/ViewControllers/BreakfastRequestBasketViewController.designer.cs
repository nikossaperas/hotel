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
	[Register ("BreakfastRequestBasketViewController")]
	partial class BreakfastRequestBasketViewController
	{
		[Outlet]
		UIKit.UITableView BreakfastRequestBasketTableView { get; set; }

		[Outlet]
		UIKit.UIActivityIndicatorView BreakfastRequestBasketTableViewLoadingActivityIndicator { get; set; }

		[Outlet]
		UIKit.UITextField NotesTextField { get; set; }

		[Outlet]
		UIKit.UIActivityIndicatorView SubmitBreakfastRequestActivityIndicator { get; set; }

		[Outlet]
		UIKit.UIButton SubmitBreakfastRequestButton { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (BreakfastRequestBasketTableView != null) {
				BreakfastRequestBasketTableView.Dispose ();
				BreakfastRequestBasketTableView = null;
			}

			if (NotesTextField != null) {
				NotesTextField.Dispose ();
				NotesTextField = null;
			}

			if (SubmitBreakfastRequestActivityIndicator != null) {
				SubmitBreakfastRequestActivityIndicator.Dispose ();
				SubmitBreakfastRequestActivityIndicator = null;
			}

			if (SubmitBreakfastRequestButton != null) {
				SubmitBreakfastRequestButton.Dispose ();
				SubmitBreakfastRequestButton = null;
			}

			if (BreakfastRequestBasketTableViewLoadingActivityIndicator != null) {
				BreakfastRequestBasketTableViewLoadingActivityIndicator.Dispose ();
				BreakfastRequestBasketTableViewLoadingActivityIndicator = null;
			}
		}
	}
}
