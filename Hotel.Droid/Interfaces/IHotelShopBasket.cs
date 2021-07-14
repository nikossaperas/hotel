using Framework.Models;

namespace Hotel.Droid.Interfaces
{
	public interface IHotelShopBasket
	{
		void AddItemToBasket(HotelShopProduct hotelShopProdut);
		void RemoveItemFromBasket(string modelId);
		void SetItemToBasket(HotelShopProduct hotelShopProdut, int quantity);
		void ClearBasket();
	}
}