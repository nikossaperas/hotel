using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using IlianthosHouses.Models;

namespace IlianthosHouses.Helpers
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
        IObservable<bool> GetObservable();
        void UpdateBasketItemsFromLatestMenu();
        int GetBasketUniqueCount();
    }

    public class MealRequestBasket : IMealRequestBasket
    {
        private List<MealMenuItemFlatModel> MealMenu { get; set; }

        private string MenuVersion { get; set; }

        private Dictionary<string, MealMenuItemFlatModel> Basket { get; set; }

        private Subject<bool> basketSubject;

        private IObservable<bool> basketObservable;

        public MealRequestBasket()
        {
            this.Basket = new Dictionary<string, MealMenuItemFlatModel>();
            this.basketSubject = new Subject<bool>();
            this.basketObservable = this.basketSubject.AsObservable();
        }

        public void SetMenuModel(List<MealMenuItemFlatModel> menu, string version)
        {
            this.MealMenu = menu;
            this.MenuVersion = version;
        }

        public void UpdateBasketItemsFromLatestMenu()
        {
            foreach (var basketItem in this.Basket.Values)
            {
                var latestMealMenuItem = this.MealMenu.FirstOrDefault(menuItem => menuItem.Id == basketItem.Id);
                basketItem.IsAvailable = latestMealMenuItem != null && latestMealMenuItem.IsAvailable;
                if (latestMealMenuItem != null)
                {
                    basketItem.Price = latestMealMenuItem.Price;
                }
            }
        }

        public int GetBasketCount()
        {
            return this.Basket.Values.Where(basketItem => basketItem.IsAvailable).Sum(basketItem => basketItem.Quantity);
        }

        public int GetBasketUniqueCount()
        {
            return this.Basket.Values.Where(basketItem => basketItem.IsAvailable).Select(i => i.Id).Distinct().Count();
        }

        public string GetBasketTotal()
        {
            var total = default(decimal);
            foreach (var mealMenuItemFlatModel in this.Basket.Values.Where(basketItem => basketItem.IsAvailable))
            {
                total += decimal.Parse(mealMenuItemFlatModel.Price, new NumberFormatInfo() { NumberDecimalSeparator = ".", NumberDecimalDigits = 2 }) * mealMenuItemFlatModel.Quantity;
            }

            return total.ToString(new NumberFormatInfo() { NumberDecimalSeparator = ".", NumberDecimalDigits = 2 });
        }

        public List<MealMenuItemFlatModel> GetBasketItems()
        {
            return this.Basket.Values.ToList();
        }

        public void BasketChanged()
        {
            this.basketSubject.OnNext(true);
        }

        public IObservable<bool> GetObservable()
        {
            return this.basketObservable;
        }

        public void AddItemToBasket(MealMenuItemFlatModel model)
        {
            if (this.Basket.ContainsKey(model.Id))
            {
                this.Basket[model.Id].Quantity += model.Quantity;
                if (!string.IsNullOrEmpty(model.Notes))
                {
                    this.Basket[model.Id].Notes += "#" + model.Notes;
                }
            }
            else
            {
                this.Basket.Add(model.Id, model);
            }
        }

        public void RemoveItemFromBasket(string modelId)
        {
            if (this.Basket.ContainsKey(modelId))
            {
                this.Basket.Remove(modelId);
            }
        }

        public void ClearBasket()
        {
            this.Basket.Clear();
        }
    }
}
