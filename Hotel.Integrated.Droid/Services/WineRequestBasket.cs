using Framework.Helpers;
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
	public class WineRequestBasket : IWineRequestBasket
	{
		private BarProducts BarProductsMenu { get; set; }

		private Dictionary<string, BarBasketProduct> Basket { get; set; }

		private Subject<bool> NotificationsSubject;
		public bool IsWineRequestCompleted { get; set; }
		public IObservable<bool> Notifications { get; }

		public WineRequestBasket()
		{
			this.Basket = new Dictionary<string, BarBasketProduct>();
			this.NotificationsSubject = new Subject<bool>();
			this.Notifications = this.NotificationsSubject
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.AsObservable();
		}

		public void SetMenuModel(BarProducts barProductsMenu)
		{
			this.BarProductsMenu = barProductsMenu;
		}

		public BarProducts GetMenuModel()
		{
			return this.BarProductsMenu;
		}

		public int GetBasketCount()
		{
			return this.Basket.Values.Sum(basketItem => basketItem.Quantity);
		}

		public void ClearBasket()
		{
			this.Basket.Clear();
			this.BarProductsMenu = null;
			this.IsWineRequestCompleted = false;
		}

		public void AddItemToBasket(BarBasketProduct model)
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
				if (this.Basket[modelId].Quantity == 1)
					this.Basket.Remove(modelId);
				else
					this.Basket[modelId].Quantity = this.Basket[modelId].Quantity - 1;

				BasketChanged();
			}
		}

		public int GetBasketItemQuantity(string modelId)
		{
			if (this.Basket.ContainsKey(modelId))
			{
				return this.Basket[modelId].Quantity;
			}
			return default;
		}

		public decimal GetBasketTotal()
		{
			decimal total = default(decimal);

			foreach (string basketItemKey in this.Basket.Keys)
			{
				BarBasketProduct basketItem = this.Basket[basketItemKey];
				if (basketItem.IsAvailable)
				{
					var itemtotal = basketItem.Quantity * Utils.MoneyStringToDecimal(basketItem.Price);
					total = total + itemtotal;
				}
			}

			return total;
		}

		private void BasketChanged()
		{
			this.NotificationsSubject.OnNext(true);
		}

		public void UpdateBasketItemsFromLatestMenu()
		{
			foreach (BarBasketProduct basketItem in this.Basket.Values)
			{
				BarProduct latestBarProductItem = this.BarProductsMenu.ProductCategories.SelectMany(c => c.Products).FirstOrDefault(menuItem => menuItem.Id == basketItem.Id);
				basketItem.IsAvailable = latestBarProductItem != null && latestBarProductItem.IsAvailable;
				if (latestBarProductItem != null)
				{
					basketItem.Price = latestBarProductItem.Price;
				}
			}
		}

		public List<BarBasketProduct> GetBasketItems()
		{
			return this.Basket.Values.ToList();
		}

		public void CompleteWineRequest()
		{
			this.IsWineRequestCompleted = true;
		}
	}
}