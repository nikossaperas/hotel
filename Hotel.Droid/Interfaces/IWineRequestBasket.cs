using Framework.Models;

namespace Hotel.Droid.Interfaces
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
	}
}