using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;

namespace Hotel.Integrated.Droid.Services
{
	public class BreakfastRequestBasket : IBreakfastRequestBasket
	{
		private List<BreakfastMenuItemFlatModel> BreakfastMenu { get; set; }

		private string MenuVersion { get; set; }

		private Dictionary<string, BreakfastMenuItemFlatModel> Basket { get; set; }

		private Subject<bool> NotificationsSubject;		
		public IObservable<bool> Notifications { get; }

		public bool IsBreakfastRequestCompleted { get; set; }

		public BreakfastRequestBasket()
		{
			this.Basket = new Dictionary<string, BreakfastMenuItemFlatModel>();
			this.NotificationsSubject = new Subject<bool>();
			this.Notifications = this.NotificationsSubject
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.AsObservable();
		}

		public void SetMenuModel(List<BreakfastMenuItemFlatModel> menu, string version)
		{
			this.BreakfastMenu = menu;
			this.MenuVersion = version;
		}

		public bool IsValidMenu(string version)
		{
			return this.BreakfastMenu != null && this.MenuVersion == version;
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
			this.NotificationsSubject.OnNext(true);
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
				BasketChanged();
			}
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