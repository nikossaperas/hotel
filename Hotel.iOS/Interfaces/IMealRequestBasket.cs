using System;
using System.Collections.Generic;
using Framework.Models;

namespace Hotel.iOS.Interfaces
{
    public interface IMealRequestBasket
    {
        void SetMenuModel(List<MealMenuItemFlatModel> menu, string version);
        List<MealMenuItemFlatModel> GetMenuModel();
        string GetMenuVersion();
        int GetBasketCount();
        void AddItemToBasket(MealMenuItemFlatModel model);
        void RemoveItemFromBasket(string modelId);
        void ClearBasket();
        string GetBasketTotal();
        List<MealMenuItemFlatModel> GetBasketItems();
        void BasketChanged();
        IObservable<bool> Notifications { get; }
        void UpdateBasketItemsFromLatestMenu();
        int GetBasketUniqueCount();
        void ResetMealMenu();
        bool IsMealRequestCompleted { get; set; }
        void CompleteMealRequest();
    }
}
