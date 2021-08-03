 using Framework.Models;
using System;

namespace Hotel.iOS.Interfaces
{
	public interface IWineRequestBasket
	{
		BarProducts GetMenuModel();
		void SetMenuModel(BarProducts barProductsMenu);
		int GetBasketCount();
		void ClearBasket();
		void AddItemToBasket(BarBasketProduct model);
		void RemoveItemFromBasket(string modelId);
		int GetBasketItemQuantity(string modelId);
		decimal GetBasketTotal();
		IObservable<bool> Notifications { get; }
	}
}
