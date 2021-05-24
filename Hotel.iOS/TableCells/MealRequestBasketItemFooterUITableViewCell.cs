using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using System;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class MealRequestBasketItemFooterUITableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
        public MealRequestBasketItemFooterUITableViewCell(IntPtr handle) : base(handle)
        {
        }

        public void UpdateContent(bool viewmode = false, string total = "")
        {
            if (viewmode)
            {
                this.MealRequestBasketTotalUILabel.Text = $"Total {total} €";
            }
            else
            {
                this.MealRequestBasketTotalUILabel.Text = $"Total {ServicesProvider.MealRequestBasket.GetBasketTotal()} €";
            }
        }

        public void SpecialDispose()
        {
            MealRequestBasketTotalUILabel?.Dispose();
            MealRequestBasketTotalUILabel = null;
        }
    }
}