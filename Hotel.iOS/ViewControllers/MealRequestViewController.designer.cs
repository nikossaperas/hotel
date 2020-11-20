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
    [Register ("MealRequestViewController")]
    partial class MealRequestViewController
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.NSLayoutConstraint ActivityIndicatorContraint { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UITableView MealMenuUITableView { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIButton MealRequestBasketButton { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UIActivityIndicatorView MealRequestUIActivityIndicator { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MealRequestUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (ActivityIndicatorContraint != null) {
                ActivityIndicatorContraint.Dispose ();
                ActivityIndicatorContraint = null;
            }

            if (MealMenuUITableView != null) {
                MealMenuUITableView.Dispose ();
                MealMenuUITableView = null;
            }

            if (MealRequestBasketButton != null) {
                MealRequestBasketButton.Dispose ();
                MealRequestBasketButton = null;
            }

            if (MealRequestUIActivityIndicator != null) {
                MealRequestUIActivityIndicator.Dispose ();
                MealRequestUIActivityIndicator = null;
            }

            if (MealRequestUILabel != null) {
                MealRequestUILabel.Dispose ();
                MealRequestUILabel = null;
            }
        }
    }
}