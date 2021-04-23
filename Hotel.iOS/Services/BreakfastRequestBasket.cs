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
        void SetItemToBasket(BreakfastMenuItemFlatModel model);
        void RemoveItemFromBasket(string modelId);
        void ClearBasket();        
        List<BreakfastMenuItemFlatModel> GetBasketItems();
        void BasketChanged();
        IObservable<bool> GetObservable();
        void UpdateBasketItemsFromLatestMenu();       
        bool IsValidMenu(string version);
        List<BreakfastMenuItemFlatModel> GetBreakfastMenu();
        string GetBreakfastMenuVersion();
        void CompleteBreakfastRequest();
        bool IsBreakfastRequestCompleted { get; set; }
    }

    public class BreakfastRequestBasket : IBreakfastRequestBasket
    {
        private List<BreakfastMenuItemFlatModel> BreakfastMenu { get; set; }

        private string MenuVersion { get; set; }

        private Dictionary<string, BreakfastMenuItemFlatModel> Basket { get; set; }

        private Subject<bool> basketSubject;

        private IObservable<bool> basketObservable;

        public bool IsBreakfastRequestCompleted { get; set; }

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
            }
        }

        public int GetBasketCount()
        {
            return this.Basket.Values.Where(basketItem => basketItem.IsAvailable).Sum(basketItem => basketItem.Quantity);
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

        public void SetItemToBasket(BreakfastMenuItemFlatModel model)
        {
            if (this.Basket.ContainsKey(model.Id))
            {
                this.Basket[model.Id].Quantity = model.Quantity;               
            }
            else
            {
                this.Basket.Add(model.Id, model);
            }

            BasketChanged();
        }

        public void RemoveItemFromBasket(string modelId)
        {
            if (this.Basket.ContainsKey(modelId))
            {
                this.Basket.Remove(modelId);
            }

            BasketChanged();
        }

        public void ClearBasket()
        {
            this.Basket.Clear();
            this.IsBreakfastRequestCompleted = false;
        }

        public void CompleteBreakfastRequest()
        {
            this.IsBreakfastRequestCompleted = true;
        }

        public string GetBreakfastMenuVersion()
        {
            return this.MenuVersion;
        }
    }
}
