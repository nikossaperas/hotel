using Foundation;
using IlianthosHouses.Helpers;
using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class MealRequestBasketItemFooterUITableViewCell : UITableViewCell
    {
        public MealRequestBasketItemFooterUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void UpdateContent(bool viewmode = false,string total = "")
        {
            if(viewmode)
            {
                this.MealRequestBasketTotalUILabel.Text = $"Total {total} €";
            }
            else
            {
                this.MealRequestBasketTotalUILabel.Text = $"Total {ServicesProvider.MealRequestBasket.GetBasketTotal()} €";
            }               
        }       
    }
}