using IlianthosHouses.Helpers;
using IlianthosHouses.Models;
using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class MenuItemUITableViewCell : UITableViewCell
    {
        public MenuItemUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void UpdateContent(MealMenuItemModel mealMenuItemModel)
        {
            this.MenuItemTitleUILabel.Text = mealMenuItemModel.Title;
            this.MenuItemShortDescriptionUILabel.Text = mealMenuItemModel.ShortDescription;
            this.MenuItemPriceUILabel.Text = $"{UIHelpers.GetDecimalStringFormatted(mealMenuItemModel.Price)} €";

            if (!mealMenuItemModel.IsAvailable)
            {
                this.MenuItemPriceUILabel.TextColor = new UIColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
                this.MenuItemShortDescriptionUILabel.TextColor = new UIColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
                this.MenuItemTitleUILabel.TextColor = new UIColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));
            }
            else
            {
                this.MenuItemPriceUILabel.TextColor = new UIColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
                this.MenuItemShortDescriptionUILabel.TextColor = new UIColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
                this.MenuItemTitleUILabel.TextColor = new UIColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));
            }
        }
    }
}