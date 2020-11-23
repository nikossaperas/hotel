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
    [Register ("MealRequestItemViewController")]
    partial class MealRequestItemViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton AddQuantityUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton MealMenuItemAddToBasketUIButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITextField MealMenuItemNotesUITextFiled { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.NSLayoutConstraint MenuItemAddToBasketBottomConstraint { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MenuItemDescriptionUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MenuItemSubtotalUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MenuItemTitleUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MenuItemTotalUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIImageView MenuItemUIImageView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton RemoveQuantityUIButton { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (AddQuantityUIButton != null) {
                AddQuantityUIButton.Dispose ();
                AddQuantityUIButton = null;
            }

            if (MealMenuItemAddToBasketUIButton != null) {
                MealMenuItemAddToBasketUIButton.Dispose ();
                MealMenuItemAddToBasketUIButton = null;
            }

            if (MealMenuItemNotesUITextFiled != null) {
                MealMenuItemNotesUITextFiled.Dispose ();
                MealMenuItemNotesUITextFiled = null;
            }

            if (MenuItemAddToBasketBottomConstraint != null) {
                MenuItemAddToBasketBottomConstraint.Dispose ();
                MenuItemAddToBasketBottomConstraint = null;
            }

            if (MenuItemDescriptionUILabel != null) {
                MenuItemDescriptionUILabel.Dispose ();
                MenuItemDescriptionUILabel = null;
            }

            if (MenuItemSubtotalUILabel != null) {
                MenuItemSubtotalUILabel.Dispose ();
                MenuItemSubtotalUILabel = null;
            }

            if (MenuItemTitleUILabel != null) {
                MenuItemTitleUILabel.Dispose ();
                MenuItemTitleUILabel = null;
            }

            if (MenuItemTotalUILabel != null) {
                MenuItemTotalUILabel.Dispose ();
                MenuItemTotalUILabel = null;
            }

            if (MenuItemUIImageView != null) {
                MenuItemUIImageView.Dispose ();
                MenuItemUIImageView = null;
            }

            if (RemoveQuantityUIButton != null) {
                RemoveQuantityUIButton.Dispose ();
                RemoveQuantityUIButton = null;
            }
        }
    }
}