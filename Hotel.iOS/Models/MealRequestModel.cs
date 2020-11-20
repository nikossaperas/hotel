using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using IlianthosHouses.Helpers;
using static IlianthosHouses.Helpers.Enums;

namespace IlianthosHouses.Models
{
    public class MealRequestModel : IRequestModel
	{
		public string Key { get; set; }
		public string Id { get; set; }
		public string InstallationId { get; set; }
		public long RequestTime { get; set; }
		public bool HaveOnRoom { get; set; }
		public bool HaveOnRestaurant { get; set; }
		public Dictionary<string, MealRequestBasketItem> BasketItems { get; set; }
		public MealRequestStatus Status { get; set; }
		public string Total { get; set; }
		public string ReservationCode { get; set; }
		public string Notes { get; set; }
		public string Payment3DSecureRedirectUrl { get; set; }
		public string UserIdentifier { get; set; }

		public static class Factory
		{
			public static MealRequestModel FromStatusAndKey(string status, string key, string total = null)
			{
				var newMealRequestModel = new MealRequestModel
				{
					Key = key,
					Status = (MealRequestStatus)int.Parse(status),
					Total = total
				};
				return newMealRequestModel;
			}

			public static MealRequestModel NewMealRequest(string appcenterInstallationId,string reservationCode,string userIdentifier, string notes, bool haveOnRoom, List<MealMenuItemFlatModel> basketItems, string total)
			{
				var newMealRequestModel = new MealRequestModel
				{
					Id = Guid.NewGuid().ToString(),
					InstallationId = appcenterInstallationId,
					ReservationCode = reservationCode,
					RequestTime = Utils.GetCurrentUnixTimeInMilliseconds(),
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
					Total = total
				};
				return newMealRequestModel;
			}

			public static NSMutableDictionary ToMutableDictionary(MealRequestModel model)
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

				var i = 0;
				var basketItemsHashMap = new NSMutableDictionary();
				foreach (var basketItem in model.BasketItems.Values)
				{
					basketItemsHashMap.Add((NSString)("BasketItem_" + i), MealRequestBasketItem.ToMutableDictionary(basketItem));
					i++;
				}
				haspMapModel.Add((NSString)"BasketItems", basketItemsHashMap);


				return haspMapModel;
			}

			public static MealRequestModel FromFirebaseObject(DataSnapshot snapShot)
			{
				//Multiple Transfer Requests snapshot (parsing the first one only)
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

					var mealRequestModel = new MealRequestModel();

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

						if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
							mealRequestModel.Status = (Enums.MealRequestStatus)status;						

						if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
							mealRequestModel.RequestTime = requestTime;

						mealRequestModel.Total = GetStringValue(childDictionary, "Total");
						
						mealRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
						mealRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");

						var basketItemsNSDictionary = GetNSDictionaryValue(childDictionary, "BasketItems");

						var basketItems = new Dictionary<string,MealRequestBasketItem>();

                        for (int i =0;i<basketItemsNSDictionary.Count();i++)
                        {
							var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
							basketItems.Add(nsDictionaryItem.Key.ToString(), MealRequestBasketItem.FromFirebaseObject(nsDictionaryItem.Value));
						}

						mealRequestModel.BasketItems = basketItems;
					}
					else
					{
						return null;
					}

					return mealRequestModel;
				}
				//Single Transfer Request snapshot
				else
				{
					var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

					if (childrenDictionary == null)
						return null;

					var mealRequestModel = new MealRequestModel();

					mealRequestModel.Key = snapShot.Key;
					mealRequestModel.Id = childrenDictionary.ContainsKey(new NSString("Id")) ? childrenDictionary["Id"].ToString() : null;

					mealRequestModel.HaveOnRestaurant = childrenDictionary.ContainsKey(new NSString("HaveOnRestaurant")) ? ((NSNumber)childrenDictionary["HaveOnRestaurant"]).BoolValue : default(bool);
					mealRequestModel.HaveOnRoom = childrenDictionary.ContainsKey(new NSString("HaveOnRoom")) ? ((NSNumber)childrenDictionary["HaveOnRoom"]).BoolValue : default(bool);
					mealRequestModel.Notes = childrenDictionary.ContainsKey(new NSString("Notes")) ? childrenDictionary["Notes"].ToString() : null;
					mealRequestModel.Payment3DSecureRedirectUrl = childrenDictionary.ContainsKey(new NSString("Payment3DSecureRedirectUrl")) ? childrenDictionary["Payment3DSecureRedirectUrl"].ToString() : null;
					
					mealRequestModel.InstallationId = childrenDictionary.ContainsKey(new NSString("InstallationId")) ? childrenDictionary["InstallationId"].ToString() : null;
					mealRequestModel.ReservationCode = childrenDictionary.ContainsKey(new NSString("ReservationCode")) ? childrenDictionary["ReservationCode"].ToString() : null;

					if (childrenDictionary.ContainsKey(new NSString("RequestTime")) && long.TryParse(childrenDictionary["RequestTime"]?.ToString(), out long requestTime))
					{
						mealRequestModel.RequestTime = requestTime;
					}

					if (childrenDictionary.ContainsKey(new NSString("Status")) && int.TryParse(childrenDictionary["Status"]?.ToString(), out int status))
					{
						mealRequestModel.Status = (Enums.MealRequestStatus)status;
					}

					mealRequestModel.Total = childrenDictionary.ContainsKey(new NSString("Total")) ? childrenDictionary["Total"].ToString() : null;
					mealRequestModel.UserIdentifier = childrenDictionary.ContainsKey(new NSString("UserIdentifier")) ? childrenDictionary["UserIdentifier"].ToString() : null;


					var basketItems = new Dictionary<string, MealRequestBasketItem>();

					if(childrenDictionary.ContainsKey(new NSString("BasketItems")))
                    {
						var basketItemsNSDictionary = (NSDictionary)childrenDictionary["BasketItems"];

						for (int i = 0; i < basketItemsNSDictionary.Count(); i++)
						{
							var nsDictionaryItem = basketItemsNSDictionary.ElementAt(i);
							basketItems.Add(nsDictionaryItem.Key.ToString(), MealRequestBasketItem.FromFirebaseObject(nsDictionaryItem.Value));
						}
					}

					mealRequestModel.BasketItems = basketItems;

					return mealRequestModel;
				}
			}

			public static List<MealRequestModel> FromFirebaseObjects(DataSnapshot snapShot)
			{
				List<MealRequestModel> mealRequestModels = new List<MealRequestModel>();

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

					MealRequestModel mealRequestModel = null;

					foreach(var key in childrenDictionary.Keys)
                    {
						childrenDictionary.TryGetValue(key, out NSObject childObject);
						if (childObject is NSDictionary childDictionary)
						{
							mealRequestModel = new MealRequestModel();

							mealRequestModel.Key = childrenDictionary.Keys.First().ToString();
							mealRequestModel.Id = GetStringValue(childDictionary, "Id");
							mealRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");
							mealRequestModel.HaveOnRestaurant = GetBoolValue(childDictionary, "HaveOnRestaurant");
							mealRequestModel.HaveOnRoom = GetBoolValue(childDictionary, "HaveOnRoom");
							mealRequestModel.Notes = GetStringValue(childDictionary, "Notes");
							mealRequestModel.Payment3DSecureRedirectUrl = GetStringValue(childDictionary, "Payment3DSecureRedirectUrl");
							mealRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");

							if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
								mealRequestModel.Status = (Enums.MealRequestStatus)status;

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
								basketItems.Add(nsDictionaryItem.Key.ToString(), MealRequestBasketItem.FromFirebaseObject(nsDictionaryItem.Value));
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
	}

	public class MealRequestBasketItem 
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public string Price { get; set; }
		public int Quantity { get; set; }
		public string Notes { get; set; }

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
