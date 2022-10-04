using Framework.Models;
using System;
using System.Collections.Generic;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IWineRequestBasket
	{
		public BarProducts GetMenuModel();
		public void SetMenuModel(BarProducts barProductsMenu);
		public int GetBasketCount();
		public void ClearBasket();
		void AddItemToBasket(BarBasketProduct model);
		void RemoveItemFromBasket(string modelId);
		int GetBasketItemQuantity(string modelId);
		bool IsWineRequestCompleted { get; set; }
		decimal GetBasketTotal();
		IObservable<bool> Notifications { get; }
		List<BarBasketProduct> GetBasketItems();
		void UpdateBasketItemsFromLatestMenu();
		void CompleteWineRequest();
	}
}