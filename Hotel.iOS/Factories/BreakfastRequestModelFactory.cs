using System;
using Firebase.Database;
using Foundation;
using Hotel.iOS.Helpers;
using System.Collections.Generic;
using System.Linq;
using Framework.Common;
using Framework.Models;

namespace Hotel.iOS.Factories
{
    public static class BreakfastRequestModelFactory
    {
        public static BreakfastRequest FromStatusAndKey(string status, string key)
        {
            BreakfastRequest breakfastRequest = new BreakfastRequest();
            breakfastRequest.Key = key;
            breakfastRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);

            return breakfastRequest;
        }

        public static BreakfastRequest NewBreakfastRequest(string appcenterInstallationId, string reservationCode, int roomNumber, string userIdentifier, string notes, List<BreakfastMenuItemFlatModel> basketItems)
        {
            BreakfastRequest breakfastRequest = new BreakfastRequest();

            breakfastRequest.Id = Guid.NewGuid().ToString();
            breakfastRequest.InstallationId = appcenterInstallationId;
            breakfastRequest.ReservationCode = reservationCode;
            breakfastRequest.RoomNumber = roomNumber;
            breakfastRequest.UserIdentifier = userIdentifier;
            breakfastRequest.BasketItems = basketItems.Select((val, index) => new { Index = index, Value = val }).ToDictionary(x => "BasketItem_" + x.Index, item => new BreakfastRequestBasketItem
            {
                Id = item.Value.Id,
                Title = item.Value.Title,
                Quantity = item.Value.Quantity
            });
            breakfastRequest.RequestTime = iOSUtils.GetCurrentUnixTimeInMilliseconds();
            breakfastRequest.Notes = notes;

            return breakfastRequest;
        }

		public static BreakfastRequest FromFirebaseObject(DataSnapshot snapShot)
		{
			//Multiple Breakfast Requests snapshot (parsing the first one only)
			if (snapShot.Key == "BreakfastRequests")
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

				var BreakfastRequestModel = new BreakfastRequest();

				childrenDictionary.TryGetValue(childrenDictionary.Keys.First(), out NSObject childObject);
				if (childObject is NSDictionary childDictionary)
				{
					BreakfastRequestModel.Key = childrenDictionary.Keys.First().ToString();
					BreakfastRequestModel.Id = GetStringValue(childDictionary, "Id");
					BreakfastRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");
					BreakfastRequestModel.Notes = GetStringValue(childDictionary, "Notes");				
					BreakfastRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");
					

					if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
						BreakfastRequestModel.Status = (Enums.BasicServiceRequestsStatus)status;

					if (int.TryParse(GetStringValue(childDictionary, "RoomNumber"), out int roomNumber))
						BreakfastRequestModel.RoomNumber = roomNumber;

					if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
						BreakfastRequestModel.RequestTime = requestTime;
										
					BreakfastRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");

					var basketItemsNSDictionary = GetNSDictionaryValue(childDictionary, "BasketItems");

					var basketItems = new Dictionary<string, BreakfastRequestBasketItem>();

					for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
					{
						var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
						basketItems.Add(nsDictionaryItem.Key.ToString(), BreakfastRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
					}

					BreakfastRequestModel.BasketItems = basketItems;
				}
				else
				{
					return null;
				}

				return BreakfastRequestModel;
			}
			//Single Breakfast Request snapshot
			else
			{
				var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

				if (childrenDictionary == null)
					return null;

				var BreakfastRequestModel = new BreakfastRequest();

				BreakfastRequestModel.Key = snapShot.Key;
				BreakfastRequestModel.Id = childrenDictionary.ContainsKey(new NSString("Id")) ? childrenDictionary["Id"].ToString() : null;

				BreakfastRequestModel.Notes = childrenDictionary.ContainsKey(new NSString("Notes")) ? childrenDictionary["Notes"].ToString() : null;
				BreakfastRequestModel.InstallationId = childrenDictionary.ContainsKey(new NSString("InstallationId")) ? childrenDictionary["InstallationId"].ToString() : null;
				BreakfastRequestModel.ReservationCode = childrenDictionary.ContainsKey(new NSString("ReservationCode")) ? childrenDictionary["ReservationCode"].ToString() : null;
				
				if (childrenDictionary.ContainsKey(new NSString("RequestTime")) && long.TryParse(childrenDictionary["RequestTime"]?.ToString(), out long requestTime))
				{
					BreakfastRequestModel.RequestTime = requestTime;
				}

				if (childrenDictionary.ContainsKey(new NSString("RoomNumber")) && int.TryParse(childrenDictionary["RoomNumber"]?.ToString(), out int roomNumber))
				{
					BreakfastRequestModel.RoomNumber = roomNumber;
				}

				if (childrenDictionary.ContainsKey(new NSString("Status")) && int.TryParse(childrenDictionary["Status"]?.ToString(), out int status))
				{
					BreakfastRequestModel.Status = (Enums.BasicServiceRequestsStatus)status;
				}

				BreakfastRequestModel.UserIdentifier = childrenDictionary.ContainsKey(new NSString("UserIdentifier")) ? childrenDictionary["UserIdentifier"].ToString() : null;


				var basketItems = new Dictionary<string, BreakfastRequestBasketItem>();

				if (childrenDictionary.ContainsKey(new NSString("BasketItems")))
				{
					var basketItemsNSDictionary = (NSDictionary)childrenDictionary["BasketItems"];

					for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
					{
						var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
						basketItems.Add(nsDictionaryItem.Key.ToString(), BreakfastRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
					}
				}

				BreakfastRequestModel.BasketItems = basketItems;

				return BreakfastRequestModel;
			}
		}

		public static List<BreakfastRequest> FromFirebaseObjects(DataSnapshot snapShot)
		{
			List<BreakfastRequest> BreakfastRequestModels = new List<BreakfastRequest>();

			//Multiple Breakfast Requests snapshot
			if (snapShot.Key == "BreakfastRequests")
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

				BreakfastRequest breakfastRequestModel = null;

				foreach (var key in childrenDictionary.Keys)
				{
					childrenDictionary.TryGetValue(key, out NSObject childObject);
					if (childObject is NSDictionary childDictionary)
					{
						breakfastRequestModel = new BreakfastRequest();

						breakfastRequestModel.Key = childrenDictionary.Keys.First().ToString();
						breakfastRequestModel.Id = GetStringValue(childDictionary, "Id");
						breakfastRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");					
						breakfastRequestModel.Notes = GetStringValue(childDictionary, "Notes");						
						breakfastRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");						

						if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
							breakfastRequestModel.Status = (Enums.BasicServiceRequestsStatus)status;

						if (int.TryParse(GetStringValue(childDictionary, "RoomNumber"), out int roomNumber))
							breakfastRequestModel.RoomNumber = roomNumber;

						if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
							breakfastRequestModel.RequestTime = requestTime;


						breakfastRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");

						var basketItemsNSDictionary = GetNSDictionaryValue(childDictionary, "BasketItems");

						var basketItems = new Dictionary<string, BreakfastRequestBasketItem>();

						for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
						{
							var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
							basketItems.Add(nsDictionaryItem.Key.ToString(), BreakfastRequestBasketItemModelsFactory.FromFirebaseObject(nsDictionaryItem.Value));
						}

						breakfastRequestModel.BasketItems = basketItems;
					}

					if (breakfastRequestModel != null)
					{
						BreakfastRequestModels.Add(breakfastRequestModel);
					}
				}
			}

			return BreakfastRequestModels;
		}
	}

	public static class BreakfastRequestBasketItemModelsFactory
	{
		public static NSMutableDictionary ToMutableDictionary(BreakfastRequestBasketItem basketItem)
		{
			NSMutableDictionary haspMapModel = new NSMutableDictionary();

			haspMapModel.Add((NSString)"Id", (NSString)basketItem.Id);
			haspMapModel.Add((NSString)"Title", (NSString)basketItem.Title);			
			haspMapModel.Add((NSString)"Quantity", (NSNumber)(int)basketItem.Quantity);

			return haspMapModel;
		}

		public static BreakfastRequestBasketItem FromFirebaseObject(NSObject nsObject)
		{
			var result = new BreakfastRequestBasketItem();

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
			result.Quantity = GetIntValue(objectDictionary, "Quantity");			

			return result;

		}

		public static BreakfastMenuItemFlatModel ToBreakfastMenuItemFlatModel(BreakfastRequestBasketItem basketItem)
		{
			var BreakfastMenuItemFlatModel = new BreakfastMenuItemFlatModel
			{
				Id = basketItem.Id,				
				Quantity = basketItem.Quantity,
				Title = basketItem.Title
			};
			return BreakfastMenuItemFlatModel;
		}
	}
}