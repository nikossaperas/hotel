using System;
using System.Collections.Generic;
using Framework.Models;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IBreakfastRequestBasket
	{
		void SetMenuModel(List<BreakfastMenuItemFlatModel> menu, string version);
		int GetBasketCount();
		void SetItemToBasket(BreakfastMenuItemFlatModel model);
		IObservable<bool> Notifications { get; }
		void RemoveItemFromBasket(string modelId);
		void ClearBasket();
		List<BreakfastMenuItemFlatModel> GetBasketItems();
		void BasketChanged();	
		bool IsValidMenu(string version);
		List<BreakfastMenuItemFlatModel> GetBreakfastMenu();
		string GetBreakfastMenuVersion();
		void UpdateBasketItemsFromLatestMenu();
		void CompleteBreakfastRequest();
		bool IsBreakfastRequestCompleted { get; set; }
	}
}