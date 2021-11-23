using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using Framework.Models;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS.Services
{
    public class MealRequestBasket : IMealRequestBasket
    {
        private List<MealMenuItemFlatModel> MealMenu { get; set; }

        private string MenuVersion { get; set; }

        private Dictionary<string, MealMenuItemFlatModel> Basket { get; set; }

        private Subject<bool> NotificationsSubject;

        public IObservable<bool> Notifications { get; }

        public bool IsMealRequestCompleted { get; set; }

        public MealRequestBasket()
        {
            this.Basket = new Dictionary<string, MealMenuItemFlatModel>();
            this.NotificationsSubject = new Subject<bool>();
            this.Notifications = this.NotificationsSubject
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .AsObservable();

            this.MenuVersion = "InitNoVersion";
        }

        public void SetMenuModel(List<MealMenuItemFlatModel> menu, string version)
        {
            this.MealMenu = menu;
            this.MenuVersion = version;
        }

        public List<MealMenuItemFlatModel> GetMenuModel()
        {
            return this.MealMenu;
        }

        public string GetMenuVersion()
        {
            return this.MenuVersion;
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
            this.NotificationsSubject.OnNext(true);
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
            this.IsMealRequestCompleted = false;
        }

        public void ResetMealMenu()
        {
            this.MealMenu = null;
            this.MenuVersion = "InitNoVersion";
        }

        public void CompleteMealRequest()
        {
            this.IsMealRequestCompleted = true;
        }
    }
}
