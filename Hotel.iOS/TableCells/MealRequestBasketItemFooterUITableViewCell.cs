using Foundation;
using Hotel.iOS.Helpers;
using System;
using UIKit;

namespace Hotel.iOS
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