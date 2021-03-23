using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using Framework.Models;

namespace Hotel.iOS.Services
{
   public interface IBreakfastRequestBasket
   {
        void SetMenuModel(List<BreakfastMenuItemFlatModel> menu, string version);
        int GetBasketCount();
        void AddItemToBasket(BreakfastMenuItemFlatModel model);
        void RemoveItemFromBasket(string modelId);
        void ClearBasket();        
        List<BreakfastMenuItemFlatModel> GetBasketItems();
        void BasketChanged();
        IObservable<bool> GetObservable();
        void UpdateBasketItemsFromLatestMenu();
        int GetBasketUniqueCount();
        bool IsValidMenu(string version);
        List<BreakfastMenuItemFlatModel> GetBreakfastMenu();
        string GetBreakfastMenuVersion();
    }

    public class BreakfastRequestBasket : IBreakfastRequestBasket
    {
        private List<BreakfastMenuItemFlatModel> BreakfastMenu { get; set; }

        private string MenuVersion { get; set; }

        private Dictionary<string, BreakfastMenuItemFlatModel> Basket { get; set; }

        private Subject<bool> basketSubject;

        private IObservable<bool> basketObservable;

        public BreakfastRequestBasket()
        {
            this.Basket = new Dictionary<string, BreakfastMenuItemFlatModel>();
            this.basketSubject = new Subject<bool>();
            this.basketObservable = this.basketSubject.AsObservable();
        }

        public bool IsValidMenu(string version)
        {
            return this.BreakfastMenu != null && this.MenuVersion == version;
        }

        public List<BreakfastMenuItemFlatModel> GetBreakfastMenu()
        {
            return this.BreakfastMenu;
        }

        public void SetMenuModel(List<BreakfastMenuItemFlatModel> menu, string version)
        {
            this.BreakfastMenu = menu;
            this.MenuVersion = version;
        }

        public void UpdateBasketItemsFromLatestMenu()
        {
            foreach (var basketItem in this.Basket.Values)
            {
                var latestBreakfastMenuItem = this.BreakfastMenu.FirstOrDefault(menuItem => menuItem.Id == basketItem.Id);
                basketItem.IsAvailable = latestBreakfastMenuItem != null && latestBreakfastMenuItem.IsAvailable;
                if (latestBreakfastMenuItem != null)
                {
                    basketItem.Price = latestBreakfastMenuItem.Price;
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

        public List<BreakfastMenuItemFlatModel> GetBasketItems()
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

        public void AddItemToBasket(BreakfastMenuItemFlatModel model)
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

        public string GetBreakfastMenuVersion()
        {
            return this.MenuVersion;
        }
    }
}
