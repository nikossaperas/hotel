using Framework.Models;
using Hotel.Droid.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects; 
using System.Threading;

namespace Hotel.Droid.Services
{
	public class WineRequestBasket : IWineRequestBasket
	{
		private BarProducts BarProductsMenu{get;set;}
		
		private Dictionary<string, BarBasketProduct> Basket { get; set; }

		private Subject<bool> NotificationsSubject;		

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
		}
	}
}