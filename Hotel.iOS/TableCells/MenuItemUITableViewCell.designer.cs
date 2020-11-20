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
    [Register ("MenuItemUITableViewCell")]
    partial class MenuItemUITableViewCell
    {
        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MenuItemPriceUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MenuItemShortDescriptionUILabel { get; set; }

        [Outlet]
        [GeneratedCode ("iOS Designer", "1.0")]
        UIKit.UILabel MenuItemTitleUILabel { get; set; }

        void ReleaseDesignerOutlets ()
        {
            if (MenuItemPriceUILabel != null) {
                MenuItemPriceUILabel.Dispose ();
                MenuItemPriceUILabel = null;
            }

            if (MenuItemShortDescriptionUILabel != null) {
                MenuItemShortDescriptionUILabel.Dispose ();
                MenuItemShortDescriptionUILabel = null;
            }

            if (MenuItemTitleUILabel != null) {
                MenuItemTitleUILabel.Dispose ();
                MenuItemTitleUILabel = null;
            }
        }
    }
}