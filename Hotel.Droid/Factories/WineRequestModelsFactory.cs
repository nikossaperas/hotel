using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;
using Java.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotel.Droid.Factories
{
	public static class WineRequestModelsFactory
	{
		public static WineRequest NewWineRequest(string appcenterInstallationId, List<BarBasketProduct> basketItems, string total)
		{
			WineRequest newMealRequestModel = new WineRequest
			{
				Id = Guid.NewGuid().ToString(),
				InstallationId = appcenterInstallationId,
				RequestTime = DroidUtils.GetCurrentUnixTimeInMilliseconds(),			  
				BasketItems = basketItems.Select((val, index) => new { Index = index, Value = val }).ToDictionary(x => "BasketItem_" + x.Index, item => new WineRequestBasketItem
				{
					Id = item.Value.Id,
					Title = item.Value.Title,
					Quantity = item.Value.Quantity,
					Price = item.Value.Price					 
				}),
				Total = total,
				Payment3DSecureRedirectUrl = string.Empty,
				PaymentMethod = string.Empty,
			};
			return newMealRequestModel;
		}

		public static HashMap WineRequestToHashMap(WineRequest model)
		{
			HashMap haspMapModel = new HashMap();
			haspMapModel.Put("Id", model.Id);
			haspMapModel.Put("InstallationId", model.InstallationId);
			haspMapModel.Put("RequestTime", model.RequestTime);
			haspMapModel.Put("Status", (int)model.Status);			
			haspMapModel.Put("Total", model.Total);			
			haspMapModel.Put("Payment3DSecureRedirectUrl", model.Payment3DSecureRedirectUrl);
			haspMapModel.Put("UserIdentifier", model.UserIdentifier);
			haspMapModel.Put("RoomNumber", model.RoomNumber);
			haspMapModel.Put("PaymentMethod", model.PaymentMethod);

			int i = 0;
			HashMap basketItemsHashMap = new HashMap();
			foreach (WineRequestBasketItem basketItem in model.BasketItems.Values)
			{
				basketItemsHashMap.Put("BasketItem_" + i, WineRequestBasketItemToHashMap(basketItem));
				i++;
			}
			haspMapModel.Put("BasketItems", basketItemsHashMap);
			haspMapModel.Put("InstallationId_Status", $"{model.InstallationId}_{((int)model.Status).ToString()}");
			return haspMapModel;
		}

		public static HashMap WineRequestBasketItemToHashMap(WineRequestBasketItem basketItem)
		{
			HashMap hashMap = new HashMap();
			hashMap.Put("Id", basketItem.Id);
			hashMap.Put("Title", basketItem.Title);
			hashMap.Put("Price", basketItem.Price);
			hashMap.Put("Quantity", basketItem.Quantity);			
			return hashMap;
		}

		public static WineRequest FromFirebaseObject(string status, string key)
		{
			WineRequest newWineRequestModel = new WineRequest
			{
				Key = key,
				Status = (Enums.WineRequestStatus)int.Parse(status)
			};
			return newWineRequestModel;
		}
	}
}