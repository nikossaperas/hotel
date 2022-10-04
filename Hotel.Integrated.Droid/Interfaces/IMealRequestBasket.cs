using System;
using System.Collections.Generic;
using Framework.Models;

namespace Hotel.Integrated.Droid.Interfaces
{
    public interface IMealRequestBasket
    {
        void SetMenuModel(List<MealMenuItemFlatModel> menu, string version);
        int GetBasketCount();
        void AddItemToBasket(MealMenuItemFlatModel model);
        void RemoveItemFromBasket(string modelId);
        void ClearBasket();
        string GetBasketTotal();
        List<MealMenuItemFlatModel> GetBasketItems();
        void BasketChanged();
        IObservable<bool> Notifications { get; }
        void UpdateBasketItemsFromLatestMenu();
        bool IsMealRequestCompleted { get; set; }
        public void CompleteMealRequest();
        public string GetMenuVersion();
        public void ResetMealMenu();
    }
}