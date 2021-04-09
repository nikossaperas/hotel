using Framework.Models;
using Hotel.Droid.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Hotel.Droid.Services
{
	public class BreakfastRequestBasket : IBreakfastRequestBasket
    {
        private List<BreakfastMenuItemFlatModel> BreakfastMenu { get; set; }

        private string MenuVersion { get; set; }

        private Dictionary<string, BreakfastMenuItemFlatModel> Basket { get; set; }

        private string FistItemMenuVersion{get;set;}

        private Subject<bool> basketSubject;
        
        private IObservable<bool> basketObservable;

        public BreakfastRequestBasket()
        {
            this.Basket = new Dictionary<string, BreakfastMenuItemFlatModel>();
            this.basketSubject = new Subject<bool>();
            this.basketObservable = this.basketSubject.AsObservable();
        }

        public void SetMenuModel(List<BreakfastMenuItemFlatModel> menu, string version)
        {
            this.BreakfastMenu = menu;
            this.MenuVersion = version;
        }

        public bool IsValidMenu(string version)
		{
			return this.BreakfastMenu!=null && this.MenuVersion == version;
		}

        public List<BreakfastMenuItemFlatModel> GetBreakfastMenu()
		{
            return this.BreakfastMenu;
		}

        public int GetBasketCount()
        {
            return this.Basket.Values.Sum(basketItem => basketItem.Quantity);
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
				if (this.GetBasketCount() == 0)
				{
                    this.FistItemMenuVersion = string.Copy(this.MenuVersion);
				}

                this.Basket.Add(model.Id, model);
            }            

            BasketChanged();
        }

        public void RemoveItemFromBasket(string modelId)
        {
            if (this.Basket.ContainsKey(modelId))
            {
                this.Basket.Remove(modelId);
                 BasketChanged();
            }
        }

        public void ClearBasket()
        {
            this.Basket.Clear();
            this.FistItemMenuVersion = null;
        }

		public string GetBreakfastMenuVersion()
		{
			return this.MenuVersion;
		}

        public void UpdateBasketItemsFromLatestMenu()
        {
            foreach (BreakfastMenuItemFlatModel basketItem in this.Basket.Values)
            {
                BreakfastMenuItemFlatModel latestMealMenuItem = this.BreakfastMenu.FirstOrDefault(menuItem => menuItem.Id == basketItem.Id);
                basketItem.IsAvailable = latestMealMenuItem != null && latestMealMenuItem.IsAvailable;               
            }
        }
	}
}