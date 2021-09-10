using System;
using System.Collections.Generic;
using Framework.Models;

namespace Hotel.iOS.Interfaces
{
    public interface IBreakfastRequestBasket
    {
        void SetMenuModel(List<BreakfastMenuItemFlatModel> menu, string version);
        int GetBasketCount();
        void SetItemToBasket(BreakfastMenuItemFlatModel model);
        void RemoveItemFromBasket(string modelId);
        void ClearBasket();
        List<BreakfastMenuItemFlatModel> GetBasketItems();
        void BasketChanged();
        void UpdateBasketItemsFromLatestMenu();
        bool IsValidMenu(string version);
        List<BreakfastMenuItemFlatModel> GetBreakfastMenu();
        string GetBreakfastMenuVersion();
        void CompleteBreakfastRequest();
        bool IsBreakfastRequestCompleted { get; set; }
        IObservable<bool> Notifications { get; }
    }
}
