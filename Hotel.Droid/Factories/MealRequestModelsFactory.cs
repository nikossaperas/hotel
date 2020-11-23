using System;
using Framework.Common;
using Framework.Models;
using System.Collections.Generic;
using System.Linq;
using Hotel.Droid.Helpers;
using Java.Util;

namespace Hotel.Droid.Factories
{
	public static class MealRequestModelsFactory
	{
		public static MealMenuItemFlatModel MealRequestBasketItemToMealMenuItemFlatModel(MealRequestBasketItem basketItem)
		{
			MealMenuItemFlatModel mealMenuItemFlatModel = new MealMenuItemFlatModel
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
			MealRequest newMealRequestModel = new MealRequest
			{
				Key = key,
				Status = (Enums.MealRequestStatus)int.Parse(status),
				Total = total,
				Payment3DSecureRedirectUrl = payment3DSecureRedirectUrl
			};
			return newMealRequestModel;
		}
		public static MealRequest NewMealRequest(string appcenterInstallationId, string notes, bool haveOnRoom, List<MealMenuItemFlatModel> basketItems, string total)
		{
			MealRequest newMealRequestModel = new MealRequest
			{
				Id = Guid.NewGuid().ToString(),
				InstallationId = appcenterInstallationId,
				RequestTime = DroidUtils.GetCurrentUnixTimeInMilliseconds(),
				HaveOnRoom = haveOnRoom,
				HaveOnRestaurant = !haveOnRoom,
				Notes = notes,
				BasketItems = basketItems.Select((val, index) => new { Index = index, Value = val }).ToDictionary(x => "BasketItem_" + x.Index, item => new MealRequestBasketItem
				{
					Id = item.Value.Id,
					Title = item.Value.Title,
					Quantity = item.Value.Quantity,
					Price = item.Value.Price,
					Notes = item.Value.Notes
				}),
				Total = total
			};
			return newMealRequestModel;
		}

		public static HashMap MealRequestToHashMap(MealRequest model)
		{
			HashMap haspMapModel = new HashMap();
			haspMapModel.Put("Id", model.Id);
			haspMapModel.Put("InstallationId", model.InstallationId);
			haspMapModel.Put("RequestTime", model.RequestTime);
			haspMapModel.Put("Status", (int)model.Status);
			haspMapModel.Put("HaveOnRestaurant", model.HaveOnRestaurant);
			haspMapModel.Put("HaveOnRoom", model.HaveOnRoom);
			haspMapModel.Put("Total", model.Total);
			haspMapModel.Put("Notes", model.Notes);
			haspMapModel.Put("Payment3DSecureRedirectUrl", model.Payment3DSecureRedirectUrl);
			haspMapModel.Put("UserIdentifier", model.UserIdentifier);
			haspMapModel.Put("RoomNumber", model.RoomNumber);

			int i = 0;
			HashMap basketItemsHashMap = new HashMap();
			foreach (MealRequestBasketItem basketItem in model.BasketItems.Values)
			{
				basketItemsHashMap.Put("BasketItem_" + i, MealRequestBasketItemToHashMap(basketItem));
				i++;
			}
			haspMapModel.Put("BasketItems", basketItemsHashMap);
			haspMapModel.Put("InstallationId_Status", $"{model.InstallationId}_{((int)model.Status).ToString()}");
			return haspMapModel;
		}

		public static HashMap MealRequestBasketItemToHashMap(MealRequestBasketItem basketItem)
		{
			HashMap hashMap = new HashMap();
			hashMap.Put("Id", basketItem.Id);
			hashMap.Put("Title", basketItem.Title);
			hashMap.Put("Price", basketItem.Price);
			hashMap.Put("Quantity", basketItem.Quantity);
			hashMap.Put("Notes", basketItem.Notes);
			return hashMap;
		}
	}
}