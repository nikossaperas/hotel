using System;
using Framework.Common;
using Framework.Models;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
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
		
		public static MealRequest FromFirebaseObject(string status, string key)
		{
			MealRequest newMealRequestModel = new MealRequest
			{
				Key = key,
				Status = (Enums.MealRequestStatus)int.Parse(status)
			};
			return newMealRequestModel;
		}

		public static MealRequest FromSnapshot(DataSnapshot snapshot)
		{
			long requestTime = long.Parse(snapshot.Child("RequestTime").Value.ToString());
			string status = int.Parse(snapshot.Child("Status").Value.ToString()).ToString();
			bool haveOnRestaurant = bool.Parse(snapshot.Child("HaveOnRestaurant").Value.ToString());
			bool haveOnRoom = bool.Parse(snapshot.Child("HaveOnRoom").Value.ToString());
			string id = snapshot.Child("Id").Value.ToString();
			string installationId = snapshot.Child("InstallationId").Value.ToString();
			string notes = snapshot.Child("Notes").Value.ToString();
			string userIdentifier = snapshot.Child("UserIdentifier").Value.ToString();
			string total = snapshot.Child("Total").Value.ToString();
			string paymentMethod = snapshot.Child("PaymentMethod").Value.ToString();
			string payment3DSecureRedirectUrl = snapshot.Child("Payment3DSecureRedirectUrl").Value.ToString();
			string roomNumber =  snapshot.Child("RoomNumber").Value.ToString();
			string reservationCode = snapshot.Child("ReservationCode").Value.ToString();
		    
			MealRequest mealRequestModel = new MealRequest
			{
				RequestTime = requestTime,
				Status = (Enums.MealRequestStatus)int.Parse(status),
				HaveOnRestaurant = haveOnRestaurant,
				HaveOnRoom = haveOnRoom,
				Id = id,
				InstallationId = installationId,
				Notes = notes,
				UserIdentifier = userIdentifier,
				Payment3DSecureRedirectUrl = payment3DSecureRedirectUrl,
				PaymentMethod = paymentMethod,
				Total = total,
				RoomNumber = int.Parse(roomNumber),
				ReservationCode = reservationCode
			};

			mealRequestModel.Key = snapshot.Key;

			return mealRequestModel;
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
				Total = total,
				Payment3DSecureRedirectUrl = string.Empty,
				PaymentMethod = string.Empty,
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
			haspMapModel.Put("PaymentMethod", model.PaymentMethod);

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