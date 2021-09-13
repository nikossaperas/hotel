using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using Framework.Common;
using Framework.Helpers;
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

		public static WineRequest FromFirebaseObject(DataSnapshot snapShot)
		{
			//Multiple Meal Requests snapshot (parsing the first one only)
			if (snapShot.Key == "WineRequests")
			{
				var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

				if (childrenDictionary == null || childrenDictionary.Keys.FirstOrDefault() == null)
					return null;

				Func<NSDictionary, string, string> GetStringValue = (NSDictionary dictionary, string propoertyName) =>
				{
					NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
					if (keyObject == null)
						return null;

					NSObject nsStringObject = null;
					dictionary.TryGetValue(keyObject, out nsStringObject);

					return nsStringObject?.ToString();

				};

				Func<NSDictionary, string, bool> GetBoolValue = (NSDictionary dictionary, string propoertyName) =>
				{
					NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
					if (keyObject == null)
						return false;

					NSObject nsIntObject = null;
					dictionary.TryGetValue(keyObject, out nsIntObject);

					return nsIntObject == null ? false : ((NSNumber)nsIntObject).BoolValue;

				};

				Func<NSDictionary, string, NSDictionary> GetNSDictionaryValue = (NSDictionary dictionary, string propoertyName) =>
				{
					NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
					if (keyObject == null)
						return null;

					NSObject nsObject = null;
					dictionary.TryGetValue(keyObject, out nsObject);

					return nsObject == null ? null : ((NSDictionary)nsObject);

				};

				var wineRequestModel = new WineRequest();

				childrenDictionary.TryGetValue(childrenDictionary.Keys.First(), out NSObject childObject);
				if (childObject is NSDictionary childDictionary)
				{
					wineRequestModel.Key = childrenDictionary.Keys.First().ToString();
					wineRequestModel.Id = GetStringValue(childDictionary, "Id");
					wineRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");					
					wineRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
					wineRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");
					wineRequestModel.PaymentMethod = GetStringValue(childDictionary, "PaymentMethod");

					if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
						wineRequestModel.Status = (Enums.WineRequestStatus)status;

					if (int.TryParse(GetStringValue(childDictionary, "RoomNumber"), out int roomNumber))
						wineRequestModel.RoomNumber = roomNumber;

					if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
						wineRequestModel.RequestTime = requestTime;

					wineRequestModel.Total = GetStringValue(childDictionary, "Total");

					wineRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
					wineRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");

					var basketItemsNSDictionary = GetNSDictionaryValue(childDictionary, "BasketItems");

					var basketItems = new Dictionary<string, WineRequestBasketItem>();

					for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
					{
						var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
						basketItems.Add(nsDictionaryItem.Key.ToString(), WineRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
					}

					wineRequestModel.BasketItems = basketItems;
				}
				else
				{
					return null;
				}

				return wineRequestModel;
			}
			//Single Wine Request snapshot
			else
			{
				var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

				if (childrenDictionary == null)
					return null;

				var wineRequestModel = new WineRequest();

				wineRequestModel.Key = snapShot.Key;
				wineRequestModel.Id = childrenDictionary.ContainsKey(new NSString("Id")) ? childrenDictionary["Id"].ToString() : null;

				wineRequestModel.Payment3DSecureRedirectUrl = childrenDictionary.ContainsKey(new NSString("Payment3DSecureRedirectUrl")) ? childrenDictionary["Payment3DSecureRedirectUrl"].ToString() : null;
				wineRequestModel.InstallationId = childrenDictionary.ContainsKey(new NSString("InstallationId")) ? childrenDictionary["InstallationId"].ToString() : null;
				wineRequestModel.ReservationCode = childrenDictionary.ContainsKey(new NSString("ReservationCode")) ? childrenDictionary["ReservationCode"].ToString() : null;
				wineRequestModel.PaymentMethod = childrenDictionary.ContainsKey(new NSString("PaymentMethod")) ? childrenDictionary["PaymentMethod"].ToString() : null;

				if (childrenDictionary.ContainsKey(new NSString("RequestTime")) && long.TryParse(childrenDictionary["RequestTime"]?.ToString(), out long requestTime))
				{
					wineRequestModel.RequestTime = requestTime;
				}

				if (childrenDictionary.ContainsKey(new NSString("RoomNumber")) && int.TryParse(childrenDictionary["RoomNumber"]?.ToString(), out int roomNumber))
				{
					wineRequestModel.RoomNumber = roomNumber;
				}

				if (childrenDictionary.ContainsKey(new NSString("Status")) && int.TryParse(childrenDictionary["Status"]?.ToString(), out int status))
				{
					wineRequestModel.Status = (Enums.WineRequestStatus)status;
				}

				wineRequestModel.Total = childrenDictionary.ContainsKey(new NSString("Total")) ? childrenDictionary["Total"].ToString() : null;
				wineRequestModel.UserIdentifier = childrenDictionary.ContainsKey(new NSString("UserIdentifier")) ? childrenDictionary["UserIdentifier"].ToString() : null;


				var basketItems = new Dictionary<string, WineRequestBasketItem>();

				if (childrenDictionary.ContainsKey(new NSString("BasketItems")))
				{
					var basketItemsNSDictionary = (NSDictionary)childrenDictionary["BasketItems"];

					for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
					{
						var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
						basketItems.Add(nsDictionaryItem.Key.ToString(), WineRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
					}
				}

				wineRequestModel.BasketItems = basketItems;

				return wineRequestModel;
			}
		}

		public static List<WineRequest> FromFirebaseObjects(DataSnapshot snapShot)
		{
			List<WineRequest> wineRequestModels = new List<WineRequest>();

			//Multiple Wine Requests snapshot
			if (snapShot.Key == "WineRequests")
			{
				var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

				if (childrenDictionary == null || childrenDictionary.Keys.FirstOrDefault() == null)
					return null;

				Func<NSDictionary, string, string> GetStringValue = (NSDictionary dictionary, string propoertyName) =>
				{
					NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
					if (keyObject == null)
						return null;

					NSObject nsStringObject = null;
					dictionary.TryGetValue(keyObject, out nsStringObject);

					return nsStringObject?.ToString();
				};

				Func<NSDictionary, string, bool> GetBoolValue = (NSDictionary dictionary, string propoertyName) =>
				{
					NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
					if (keyObject == null)
						return false;

					NSObject nsIntObject = null;
					dictionary.TryGetValue(keyObject, out nsIntObject);

					return nsIntObject == null ? false : ((NSNumber)nsIntObject).BoolValue;
				};

				Func<NSDictionary, string, NSDictionary> GetNSDictionaryValue = (NSDictionary dictionary, string propoertyName) =>
				{
					NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
					if (keyObject == null)
						return null;

					NSObject nsObject = null;
					dictionary.TryGetValue(keyObject, out nsObject);

					return nsObject == null ? null : ((NSDictionary)nsObject);
				};

				WineRequest wineRequestModel = null;

				foreach (var key in childrenDictionary.Keys)
				{
					childrenDictionary.TryGetValue(key, out NSObject childObject);
					if (childObject is NSDictionary childDictionary)
					{
						wineRequestModel = new WineRequest();

						wineRequestModel.Key = childrenDictionary.Keys.First().ToString();
						wineRequestModel.Id = GetStringValue(childDictionary, "Id");
						wineRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");						 
						wineRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
						wineRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");
						wineRequestModel.PaymentMethod = GetStringValue(childDictionary, "PaymentMethod");

						if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
							wineRequestModel.Status = (Enums.WineRequestStatus)status;

						if (int.TryParse(GetStringValue(childDictionary, "RoomNumber"), out int roomNumber))
							wineRequestModel.RoomNumber = roomNumber;

						if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
							wineRequestModel.RequestTime = requestTime;

						wineRequestModel.Total = GetStringValue(childDictionary, "Total");

						wineRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
						wineRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");

						var basketItemsNSDictionary = GetNSDictionaryValue(childDictionary, "BasketItems");

						var basketItems = new Dictionary<string, WineRequestBasketItem>();

						for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
						{
							var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
							basketItems.Add(nsDictionaryItem.Key.ToString(), WineRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
						}

						wineRequestModel.BasketItems = basketItems;
					}

					if (wineRequestModel != null)
					{
						wineRequestModels.Add(wineRequestModel);
					}
				}
			}

			return wineRequestModels;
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

		public static WineRequestBasketItem FromFirebaseObject(NSObject nsObject)
		{
			var result = new WineRequestBasketItem();

			NSDictionary objectDictionary = (NSDictionary)nsObject;

			Func<NSDictionary, string, string> GetStringValue = (NSDictionary dictionary, string propoertyName) =>
			{
				NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
				if (keyObject == null)
					return null;

				NSObject nsStringObject = null;
				dictionary.TryGetValue(keyObject, out nsStringObject);

				return nsStringObject?.ToString();
			};

			Func<NSDictionary, string, int> GetIntValue = (NSDictionary dictionary, string propoertyName) =>
			{
				NSObject keyObject = dictionary.Keys.FirstOrDefault(k => k.ToString() == propoertyName);
				if (keyObject == null)
					return default(int);

				NSObject nsIntObject = null;
				dictionary.TryGetValue(keyObject, out nsIntObject);

				return nsIntObject == null ? default(int) : (int)((NSNumber)nsIntObject);

			};

			result.Id = GetStringValue(objectDictionary, "Id");
			result.Title = GetStringValue(objectDictionary, "Title");
			result.Price = GetStringValue(objectDictionary, "Price");
			result.Quantity = GetIntValue(objectDictionary, "Quantity");			

			return result;
		}

		public static BarBasketProduct FromWineRequestBasketItemModel(WineRequestBasketItem model)
        {
			return new BarBasketProduct
			{
				 Id = model.Id,
				 Price = model.Price,
				 Title = model.Title,
				 Image = Utils.GetImageFileNameFromTitle(model.Title),
				 Quantity = model.Quantity
			};
        }
	}
}
