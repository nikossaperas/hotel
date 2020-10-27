using Framework.Common;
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

		public static MealRequest FromFirebaseObject(string status, string key, string total = null, string payment3DSecureRedirectUrl = "")
		{
			var newMealRequestModel = new MealRequest
			{
				Key = key,
				Status = (Enums.MealRequestStatus)int.Parse(status),
				Total = total,
				Payment3DSecureRedirectUrl = payment3DSecureRedirectUrl
			};
			return newMealRequestModel;
		}

	}
}