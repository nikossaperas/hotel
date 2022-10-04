using Framework.Models;
using System;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IHotelShopBasket
	{
		void AddItemToBasket(HotelShopProduct hotelShopProdut);
		void RemoveItemFromBasket(string modelId);
		IObservable<HotelShopProduct> Notifications { get; }
		void SetItemToBasket(HotelShopProduct hotelShopProdut, int quantity);
		void ClearBasket();
	}
}