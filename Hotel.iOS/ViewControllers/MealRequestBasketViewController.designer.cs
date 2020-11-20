// WARNING
//
// This file has been generated automatically by Visual Studio from the outlets and
// actions declared in your storyboard file.
// Manual changes to this file will not be maintained.
//
using Foundation;
using System;
using System.CodeDom.Compiler;
using UIKit;

namespace IlianthosHouses
{
    [Register ("MealRequestBasketViewController")]
    partial class MealRequestBasketViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.NSLayoutConstraint MealRequestBasketItemsTableHeigthConstraint { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView MealRequestBasketItemsUITableView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextField MealRequestBasketNotesUITextField { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton MealRequestBasketUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.NSLayoutConstraint SendMealRequestButtonBottomConstraint { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView SubmitMealRequestUIActivityIndicator { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (MealRequestBasketItemsTableHeigthConstraint != null) {
                MealRequestBasketItemsTableHeigthConstraint.Dispose ();
                MealRequestBasketItemsTableHeigthConstraint = null;
            }

            if (MealRequestBasketItemsUITableView != null) {
                MealRequestBasketItemsUITableView.Dispose ();
                MealRequestBasketItemsUITableView = null;
            }

            if (MealRequestBasketNotesUITextField != null) {
                MealRequestBasketNotesUITextField.Dispose ();
                MealRequestBasketNotesUITextField = null;
            }

            if (MealRequestBasketUIButton != null) {
                MealRequestBasketUIButton.Dispose ();
                MealRequestBasketUIButton = null;
            }

            if (SendMealRequestButtonBottomConstraint != null) {
                SendMealRequestButtonBottomConstraint.Dispose ();
                SendMealRequestButtonBottomConstraint = null;
            }

            if (SubmitMealRequestUIActivityIndicator != null) {
                SubmitMealRequestUIActivityIndicator.Dispose ();
                SubmitMealRequestUIActivityIndicator = null;
            }
        }
    }
}