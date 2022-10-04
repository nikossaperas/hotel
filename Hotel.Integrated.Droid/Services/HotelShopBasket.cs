using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using System;
using System.Collections.Generic;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;

namespace Hotel.Integrated.Droid.Services
{
	public class HotelShopBasket : IHotelShopBasket
	{
		private Dictionary<string, HotelShopBasketProduct> Basket { get; set; }
		private Subject<HotelShopProduct> NotificationsSubject { get; set; }
		public IObservable<HotelShopProduct> Notifications { get; }

		public HotelShopBasket()
		{
			this.Basket = new Dictionary<string, HotelShopBasketProduct>();
			this.NotificationsSubject = new Subject<HotelShopProduct>();
			this.Notifications = NotificationsSubject
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.AsObservable();
		}

		public void AddItemToBasket(HotelShopProduct hotelShopProdut)
		{
			if (this.Basket.ContainsKey(hotelShopProdut.Id))
			{
				Basket[hotelShopProdut.Id].Quantity = Basket[hotelShopProdut.Id].Quantity + 1;
			}
			else
			{
				this.Basket.Add(hotelShopProdut.Id, new HotelShopBasketProduct(hotelShopProdut));
			}

			this.NotificationsSubject.OnNext(hotelShopProdut);
		}

		public void RemoveItemFromBasket(string modelId)
		{
			if (this.Basket.ContainsKey(modelId))
			{
				int newQuantity = this.Basket[modelId].Quantity - 1;

				if (newQuantity <= 0)
				{
					this.Basket.Remove(modelId);
					this.NotificationsSubject.OnNext(this.Basket[modelId]);
				}
				else
				{
					this.Basket[modelId].Quantity = newQuantity;
					this.NotificationsSubject.OnNext(this.Basket[modelId]);
				}
			}
		}

		public void SetItemToBasket(HotelShopProduct hotelShopProdut, int quantity)
		{
			if (this.Basket.ContainsKey(hotelShopProdut.Id))
				this.Basket.Remove(hotelShopProdut.Id);

			this.Basket.Add(hotelShopProdut.Id,new HotelShopBasketProduct(hotelShopProdut){ Quantity = quantity });
		}

		public void ClearBasket()
		{
			this.Basket.Clear();
		}
	}
}