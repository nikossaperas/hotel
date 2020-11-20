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
    [Register ("MealRequestBasketItemsUITableViewCell")]
    partial class MealRequestBasketItemsUITableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MealRequestBasketItemPriceUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MealRequestBasketItemQuantityUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton MealRequestBasketItemRemoveButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MealRequestBasketItemTitleUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIStackView MealRequestBasketNotesUIStackView { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (MealRequestBasketItemPriceUILabel != null) {
                MealRequestBasketItemPriceUILabel.Dispose ();
                MealRequestBasketItemPriceUILabel = null;
            }

            if (MealRequestBasketItemQuantityUILabel != null) {
                MealRequestBasketItemQuantityUILabel.Dispose ();
                MealRequestBasketItemQuantityUILabel = null;
            }

            if (MealRequestBasketItemRemoveButton != null) {
                MealRequestBasketItemRemoveButton.Dispose ();
                MealRequestBasketItemRemoveButton = null;
            }

            if (MealRequestBasketItemTitleUILabel != null) {
                MealRequestBasketItemTitleUILabel.Dispose ();
                MealRequestBasketItemTitleUILabel = null;
            }

            if (MealRequestBasketNotesUIStackView != null) {
                MealRequestBasketNotesUIStackView.Dispose ();
                MealRequestBasketNotesUIStackView = null;
            }
        }
    }
}