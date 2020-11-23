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
    [Register ("MealRequestDetailsViewController")]
    partial class MealRequestDetailsViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton CloseUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView MealRequestDetailsBasketItemsUITableView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (CloseUIButton != null) {
                CloseUIButton.Dispose ();
                CloseUIButton = null;
            }

            if (MealRequestDetailsBasketItemsUITableView != null) {
                MealRequestDetailsBasketItemsUITableView.Dispose ();
                MealRequestDetailsBasketItemsUITableView = null;
            }
        }
    }
}