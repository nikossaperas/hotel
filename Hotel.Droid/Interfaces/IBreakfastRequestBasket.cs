using System;
using System.Collections.Generic;
using Framework.Models;

namespace Hotel.Droid.Interfaces
{
	public interface IBreakfastRequestBasket
	{
		void SetMenuModel(List<BreakfastMenuItemFlatModel> menu, string version);
		int GetBasketCount();
		void AddItemToBasket(BreakfastMenuItemFlatModel model);
		void RemoveItemFromBasket(string modelId);
		void ClearBasket();
		List<BreakfastMenuItemFlatModel> GetBasketItems();
		void BasketChanged();
		IObservable<bool> GetObservable();
		void UpdateBasketItemsFromLatestMenu();
		bool IsValidMenu(string version);
		List<BreakfastMenuItemFlatModel> GetBreakfastMenu();
		string GetBreakfastMenuVersion();
	}
}