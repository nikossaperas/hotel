using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using Hotel.iOS.Helpers;
using Framework.Common;
using Framework.Models;

namespace Hotel.iOS.Factories
{
    public static class MealRequestModelsFactory
    {
		public static MealRequest FromStatusAndKey(string status, string key, string total = null)
		{
			var newMealRequestModel = new MealRequest
			{
				Key = key,
				Status = (Enums.MealRequestStatus)int.Parse(status),
				Total = total
			};
			return newMealRequestModel;
		}

		public static MealRequest NewMealRequest(string appcenterInstallationId, string reservationCode, string userIdentifier, string notes, bool haveOnRoom,string roomNumber,List<MealMenuItemFlatModel> basketItems, string total)
		{
			var newMealRequestModel = new MealRequest
			{
				Id = Guid.NewGuid().ToString(),
				InstallationId = appcenterInstallationId,
				ReservationCode = reservationCode,
				RequestTime = iOSUtils.GetCurrentUnixTimeInMilliseconds(),
				HaveOnRoom = haveOnRoom,
				HaveOnRestaurant = !haveOnRoom,
				UserIdentifier = userIdentifier,
				Notes = notes,
				Payment3DSecureRedirectUrl = string.Empty,
				BasketItems = basketItems.Select((val, index) => new { Index = index, Value = val }).ToDictionary(x => "BasketItem_" + x.Index, item => new MealRequestBasketItem
				{
					Id = item.Value.Id,
					Title = item.Value.Title,
					Quantity = item.Value.Quantity,
					Price = item.Value.Price,
					Notes = item.Value.Notes
				}),
				Total = total,
				PaymentMethod = string.Empty,
				RoomNumber = int.Parse(roomNumber)
			};
			return newMealRequestModel;
		}

		public static NSMutableDictionary ToMutableDictionary(MealRequest model)
		{
			NSMutableDictionary haspMapModel = new NSMutableDictionary();
			haspMapModel.Add((NSString)"Id", (NSString)model.Id);
			haspMapModel.Add((NSString)"InstallationId", (NSString)model.InstallationId);
			haspMapModel.Add((NSString)"RequestTime", (NSNumber)model.RequestTime);
			haspMapModel.Add((NSString)"Status", (NSNumber)(int)model.Status);
			haspMapModel.Add((NSString)"HaveOnRestaurant", NSObject.FromObject(model.HaveOnRestaurant));
			haspMapModel.Add((NSString)"HaveOnRoom", NSObject.FromObject(model.HaveOnRoom));
			haspMapModel.Add((NSString)"Total", (NSString)model.Total);
			haspMapModel.Add((NSString)"Notes", (NSString)model.Notes);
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
				basketItemsHashMap.Add((NSString)("BasketItem_" + i), MealRequestBasketItemModelsFactory.ToMutableDictionary(basketItem));
				i++;
			}
			haspMapModel.Add((NSString)"BasketItems", basketItemsHashMap);


			return haspMapModel;
		}

		public static MealRequest FromFirebaseObject(DataSnapshot snapShot)
		{
			//Multiple Meal Requests snapshot (parsing the first one only)
			if (snapShot.Key == "MealRequests")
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

				var mealRequestModel = new MealRequest();

				childrenDictionary.TryGetValue(childrenDictionary.Keys.First(), out NSObject childObject);
				if (childObject is NSDictionary childDictionary)
				{
					mealRequestModel.Key = childrenDictionary.Keys.First().ToString();
					mealRequestModel.Id = GetStringValue(childDictionary, "Id");
					mealRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");
					mealRequestModel.HaveOnRestaurant = GetBoolValue(childDictionary, "HaveOnRestaurant");
					mealRequestModel.HaveOnRoom = GetBoolValue(childDictionary, "HaveOnRoom");
					mealRequestModel.Notes = GetStringValue(childDictionary, "Notes");
					mealRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
					mealRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");
					mealRequestModel.PaymentMethod = GetStringValue(childDictionary, "PaymentMethod");
					
					if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
						mealRequestModel.Status = (Enums.MealRequestStatus)status;

					if (int.TryParse(GetStringValue(childDictionary, "RoomNumber"), out int roomNumber))
						mealRequestModel.RoomNumber = roomNumber;

					if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
						mealRequestModel.RequestTime = requestTime;

					mealRequestModel.Total = GetStringValue(childDictionary, "Total");

					mealRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
					mealRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");

					var basketItemsNSDictionary = GetNSDictionaryValue(childDictionary, "BasketItems");

					var basketItems = new Dictionary<string, MealRequestBasketItem>();

					for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
					{
						var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
						basketItems.Add(nsDictionaryItem.Key.ToString(), MealRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
					}

					mealRequestModel.BasketItems = basketItems;
				}
				else
				{
					return null;
				}

				return mealRequestModel;
			}
			//Single Meal Request snapshot
			else
			{
				var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

				if (childrenDictionary == null)
					return null;

				var mealRequestModel = new MealRequest();

				mealRequestModel.Key = snapShot.Key;
				mealRequestModel.Id = childrenDictionary.ContainsKey(new NSString("Id")) ? childrenDictionary["Id"].ToString() : null;

				mealRequestModel.HaveOnRestaurant = childrenDictionary.ContainsKey(new NSString("HaveOnRestaurant")) ? ((NSNumber)childrenDictionary["HaveOnRestaurant"]).BoolValue : default(bool);
				mealRequestModel.HaveOnRoom = childrenDictionary.ContainsKey(new NSString("HaveOnRoom")) ? ((NSNumber)childrenDictionary["HaveOnRoom"]).BoolValue : default(bool);
				mealRequestModel.Notes = childrenDictionary.ContainsKey(new NSString("Notes")) ? childrenDictionary["Notes"].ToString() : null;
				mealRequestModel.Payment3DSecureRedirectUrl = childrenDictionary.ContainsKey(new NSString("Payment3DSecureRedirectUrl")) ? childrenDictionary["Payment3DSecureRedirectUrl"].ToString() : null;
				mealRequestModel.InstallationId = childrenDictionary.ContainsKey(new NSString("InstallationId")) ? childrenDictionary["InstallationId"].ToString() : null;
				mealRequestModel.ReservationCode = childrenDictionary.ContainsKey(new NSString("ReservationCode")) ? childrenDictionary["ReservationCode"].ToString() : null;
				mealRequestModel.PaymentMethod = childrenDictionary.ContainsKey(new NSString("PaymentMethod")) ? childrenDictionary["PaymentMethod"].ToString() : null;

				if (childrenDictionary.ContainsKey(new NSString("RequestTime")) && long.TryParse(childrenDictionary["RequestTime"]?.ToString(), out long requestTime))
				{
					mealRequestModel.RequestTime = requestTime;
				}

				if (childrenDictionary.ContainsKey(new NSString("RoomNumber")) && int.TryParse(childrenDictionary["RoomNumber"]?.ToString(), out int roomNumber))
				{
					mealRequestModel.RoomNumber = roomNumber;
				}

				if (childrenDictionary.ContainsKey(new NSString("Status")) && int.TryParse(childrenDictionary["Status"]?.ToString(), out int status))
				{
					mealRequestModel.Status = (Enums.MealRequestStatus)status;
				}

				mealRequestModel.Total = childrenDictionary.ContainsKey(new NSString("Total")) ? childrenDictionary["Total"].ToString() : null;
				mealRequestModel.UserIdentifier = childrenDictionary.ContainsKey(new NSString("UserIdentifier")) ? childrenDictionary["UserIdentifier"].ToString() : null;


				var basketItems = new Dictionary<string, MealRequestBasketItem>();

				if (childrenDictionary.ContainsKey(new NSString("BasketItems")))
				{
					var basketItemsNSDictionary = (NSDictionary)childrenDictionary["BasketItems"];

					for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
					{
						var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
						basketItems.Add(nsDictionaryItem.Key.ToString(), MealRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
					}
				}

				mealRequestModel.BasketItems = basketItems;

				return mealRequestModel;
			}
		}

		public static List<MealRequest> FromFirebaseObjects(DataSnapshot snapShot)
		{
			List<MealRequest> mealRequestModels = new List<MealRequest>();

			//Multiple Meal Requests snapshot
			if (snapShot.Key == "MealRequests")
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

				MealRequest mealRequestModel = null;

				foreach (var key in childrenDictionary.Keys)
				{
					childrenDictionary.TryGetValue(key, out NSObject childObject);
					if (childObject is NSDictionary childDictionary)
					{
						mealRequestModel = new MealRequest();

						mealRequestModel.Key = childrenDictionary.Keys.First().ToString();
						mealRequestModel.Id = GetStringValue(childDictionary, "Id");
						mealRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");
						mealRequestModel.HaveOnRestaurant = GetBoolValue(childDictionary, "HaveOnRestaurant");
						mealRequestModel.HaveOnRoom = GetBoolValue(childDictionary, "HaveOnRoom");
						mealRequestModel.Notes = GetStringValue(childDictionary, "Notes");
						mealRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
						mealRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");
						mealRequestModel.PaymentMethod = GetStringValue(childDictionary, "PaymentMethod");

						if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
							mealRequestModel.Status = (Enums.MealRequestStatus)status;

						if (int.TryParse(GetStringValue(childDictionary, "RoomNumber"), out int roomNumber))
							mealRequestModel.RoomNumber = roomNumber;

						if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
							mealRequestModel.RequestTime = requestTime;

						mealRequestModel.Total = GetStringValue(childDictionary, "Total");

						mealRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
						mealRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");

						var basketItemsNSDictionary = GetNSDictionaryValue(childDictionary, "BasketItems");

						var basketItems = new Dictionary<string, MealRequestBasketItem>();

						for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
						{
							var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
							basketItems.Add(nsDictionaryItem.Key.ToString(), MealRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
						}

						mealRequestModel.BasketItems = basketItems;
					}

					if (mealRequestModel != null)
					{
						mealRequestModels.Add(mealRequestModel);
					}
				}
			}

			return mealRequestModels;
		}
	}

	public static class MealRequestBasketItemModelsFactory
    {
		public static NSMutableDictionary ToMutableDictionary(MealRequestBasketItem basketItem)
		{
			NSMutableDictionary haspMapModel = new NSMutableDictionary();

			haspMapModel.Add((NSString)"Id", (NSString)basketItem.Id);
			haspMapModel.Add((NSString)"Title", (NSString)basketItem.Title);
			haspMapModel.Add((NSString)"Price", (NSString)basketItem.Price);
			haspMapModel.Add((NSString)"Quantity", (NSNumber)(int)basketItem.Quantity);

			return haspMapModel;
		}

		public static MealRequestBasketItem FromFirebaseObject(NSObject nsObject)
		{
			var result = new MealRequestBasketItem();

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
			result.Notes = GetStringValue(objectDictionary, "Notes");

			return result;

		}

		public static MealMenuItemFlatModel ToMealMenuItemFlatModel(MealRequestBasketItem basketItem)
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
