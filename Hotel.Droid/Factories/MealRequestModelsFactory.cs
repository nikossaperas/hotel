using Framework.Models;

namespace Hotel.Droid.Factories
{
	public static class MealRequestModelsFactory
	{
		public static MealMenuItemFlatModel MealRequestBasketItemToMealMenuItemFlatModel(MealRequestBasketItem basketItem)
		{
			var mealMenuItemFlatModel = new MealMenuItemFlatModel
			{
				Id = basketItem.Id,
				Notes = basketItem.Notes,
				Price = basketItem.Price,
				Quantity = basketItem.Quantity,
				Title = basketItem.Title
			};
			return mealMenuItemFlatModel;
		}

	}
}