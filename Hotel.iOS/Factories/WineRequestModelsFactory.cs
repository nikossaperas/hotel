using System;
using System.Collections.Generic;
using System.Linq;
using Foundation;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Helpers;

namespace Hotel.iOS.Factories
{
    public static class WineRequestModelsFactory
    {
		public static WineRequest FromStatusAndKey(string status, string key, string total = null)
		{
			var newWineRequestModel = new WineRequest
			{
				Key = key,
				Status = (Enums.WineRequestStatus)int.Parse(status),
				Total = total
			};
			return newWineRequestModel;
		}

		public static WineRequest NewWineRequest(string appcenterInstallationId, string reservationCode, string userIdentifier, string roomNumber, List<BarBasketProduct> basketItems, string total)
		{
			var newMealRequestModel = new WineRequest
			{
				Id = Guid.NewGuid().ToString(),
				InstallationId = appcenterInstallationId,
				ReservationCode = reservationCode,
				RequestTime = iOSUtils.GetCurrentUnixTimeInMilliseconds(),				 
				UserIdentifier = userIdentifier,				 
				Payment3DSecureRedirectUrl = string.Empty,
				BasketItems = basketItems.Select((val, index) => new { Index = index, Value = val }).ToDictionary(x => "BasketItem_" + x.Index, item => new WineRequestBasketItem
				{
					Id = item.Value.Id,
					Title = item.Value.Title,
					Quantity = item.Value.Quantity,
					Price = item.Value.Price,					 
				}),
				Total = total,
				PaymentMethod = string.Empty,
				RoomNumber = int.Parse(roomNumber)
			};
			return newMealRequestModel;
		}


		public static NSMutableDictionary ToMutableDictionary(WineRequest model)
		{
			NSMutableDictionary haspMapModel = new NSMutableDictionary();
			haspMapModel.Add((NSString)"Id", (NSString)model.Id);
			haspMapModel.Add((NSString)"InstallationId", (NSString)model.InstallationId);
			haspMapModel.Add((NSString)"RequestTime", (NSNumber)model.RequestTime);
			haspMapModel.Add((NSString)"Status", (NSNumber)(int)model.Status);			
			haspMapModel.Add((NSString)"Total", (NSString)model.Total);			
			haspMapModel.Add((NSString)"ReservationCode", (NSString)model.ReservationCode);
			haspMapModel.Add((NSString)"InstallationId_Status", (NSString)$"{model.InstallationId}_{((int)model.Status).ToString()}");
			haspMapModel.Add((NSString)"Payment3DSecureRedirectUrl", (NSString)model.Payment3DSecureRedirectUrl);
			haspMapModel.Add((NSString)"UserIdentifier", (NSString)model.UserIdentifier);
			haspMapModel.Add((NSString)"RoomNumber", (NSNumber)model.RoomNumber);
			haspMapModel.Add((NSString)"PaymentMethod", (NSString)model.PaymentMethod);

			var i = 0;
			var basketItemsHashMap = new NSMutableDictionary();
			foreach (var basketItem in model.BasketItems.Values)
			{
				basketItemsHashMap.Add((NSString)("BasketItem_" + i), WineRequestBasketItemModelsFactory.ToMutableDictionary(basketItem));
				i++;
			}
			haspMapModel.Add((NSString)"BasketItems", basketItemsHashMap);

			return haspMapModel;
		}

	}

	public static class WineRequestBasketItemModelsFactory
    {
		public static NSMutableDictionary ToMutableDictionary(WineRequestBasketItem basketItem)
		{
			NSMutableDictionary haspMapModel = new NSMutableDictionary();

			haspMapModel.Add((NSString)"Id", (NSString)basketItem.Id);
			haspMapModel.Add((NSString)"Title", (NSString)basketItem.Title);
			haspMapModel.Add((NSString)"Price", (NSString)basketItem.Price);
			haspMapModel.Add((NSString)"Quantity", (NSNumber)(int)basketItem.Quantity);

			return haspMapModel;
		}
	}
}
