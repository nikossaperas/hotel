using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using Framework.Common;
using Framework.Models;
using Hotel.iOS.Helpers;

namespace Hotel.iOS.Factories
{
    public static class SunbedRequestModelsFactory
    {
        public static SunbedRequest FromStatusAndKey(string status, string key)
        {
            SunbedRequest sunbedRequest = new SunbedRequest();
            sunbedRequest.Key = key;
            sunbedRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);

            return sunbedRequest;
        }

		public static SunbedRequest NewSunbedRequest(string appcenterInstallationId, string reservationCode, int roomNumber, string userIdentifier, string sunbedNumber, Enums.SunbedRequestTimeInterval timeInterval, string day)
		{
			SunbedRequest sunbedRequest = new SunbedRequest();

			sunbedRequest.SunbedNumber = sunbedNumber;
			sunbedRequest.Day = day;
			sunbedRequest.TimeInterval = timeInterval;

			sunbedRequest.Id = Guid.NewGuid().ToString();
			sunbedRequest.InstallationId = appcenterInstallationId;
			sunbedRequest.ReservationCode = reservationCode;
			sunbedRequest.RoomNumber = roomNumber;
			sunbedRequest.UserIdentifier = userIdentifier;
			sunbedRequest.RequestTime = iOSUtils.GetCurrentUnixTimeInMilliseconds();

			return sunbedRequest;
		}

		public static SunbedRequest FromSnapshot(DataSnapshot snapShot)
		{
			var childrenDictionary = snapShot.ValueInExportFormat as NSDictionary;

			if (childrenDictionary == null)
				return null;

			var SunbedRequestModel = new SunbedRequest();

			SunbedRequestModel.Key = snapShot.Key;
			SunbedRequestModel.Id = childrenDictionary.ContainsKey(new NSString("Id")) ? childrenDictionary["Id"].ToString() : null;
						
			SunbedRequestModel.InstallationId = childrenDictionary.ContainsKey(new NSString("InstallationId")) ? childrenDictionary["InstallationId"].ToString() : null;
			SunbedRequestModel.ReservationCode = childrenDictionary.ContainsKey(new NSString("ReservationCode")) ? childrenDictionary["ReservationCode"].ToString() : null;

			if (childrenDictionary.ContainsKey(new NSString("RequestTime")) && long.TryParse(childrenDictionary["RequestTime"]?.ToString(), out long requestTime))
			{
				SunbedRequestModel.RequestTime = requestTime;
			}

			if (childrenDictionary.ContainsKey(new NSString("RoomNumber")) && int.TryParse(childrenDictionary["RoomNumber"]?.ToString(), out int roomNumber))
			{
				SunbedRequestModel.RoomNumber = roomNumber;
			}

			if (childrenDictionary.ContainsKey(new NSString("Status")) && int.TryParse(childrenDictionary["Status"]?.ToString(), out int status))
			{
				SunbedRequestModel.Status = (Enums.BasicServiceRequestsStatus)status;
			}

			SunbedRequestModel.UserIdentifier = childrenDictionary.ContainsKey(new NSString("UserIdentifier")) ? childrenDictionary["UserIdentifier"].ToString() : null;

			SunbedRequestModel.Day = childrenDictionary.ContainsKey(new NSString("Day")) ? childrenDictionary["Day"].ToString() : null;
			SunbedRequestModel.SunbedNumber = childrenDictionary.ContainsKey(new NSString("SunbedNumber")) ? childrenDictionary["SunbedNumber"].ToString() : null;

			if (childrenDictionary.ContainsKey(new NSString("TimeInterval")) && int.TryParse(childrenDictionary["TimeInterval"]?.ToString(), out int timeInterval))
				SunbedRequestModel.TimeInterval = (Enums.SunbedRequestTimeInterval)timeInterval;						

			return SunbedRequestModel;
		}

		public static List<SunbedRequest> FromFirebaseObjects(DataSnapshot snapShot)
		{
			List<SunbedRequest> BreakfastRequestModels = new List<SunbedRequest>();

			//Multiple Sunbed Requests snapshot
			if (snapShot.Key == "SunbedRequests")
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

				SunbedRequest sunbedRequestModel = null;

				foreach (var key in childrenDictionary.Keys)
				{
					childrenDictionary.TryGetValue(key, out NSObject childObject);
					if (childObject is NSDictionary childDictionary)
					{
						sunbedRequestModel = new SunbedRequest();
						sunbedRequestModel.Key = childrenDictionary.Keys.First().ToString();
						sunbedRequestModel.Id = GetStringValue(childDictionary, "Id");
						sunbedRequestModel.InstallationId = GetStringValue(childDictionary, "InstallationId");						
						sunbedRequestModel.ReservationCode = GetStringValue(childDictionary, "ReservationCode");

						if (int.TryParse(GetStringValue(childDictionary, "Status"), out int status))
							sunbedRequestModel.Status = (Enums.BasicServiceRequestsStatus)status;

						if (int.TryParse(GetStringValue(childDictionary, "RoomNumber"), out int roomNumber))
							sunbedRequestModel.RoomNumber = roomNumber;

						if (long.TryParse(GetStringValue(childDictionary, "RequestTime"), out long requestTime))
							sunbedRequestModel.RequestTime = requestTime;

						sunbedRequestModel.Day = GetStringValue(childDictionary, "Day");
						sunbedRequestModel.SunbedNumber = GetStringValue(childDictionary, "SunbedNumber");

						if (int.TryParse(GetStringValue(childDictionary, "TimeInterval"), out int timeInterval))
							sunbedRequestModel.TimeInterval = (Enums.SunbedRequestTimeInterval)timeInterval;

						sunbedRequestModel.UserIdentifier = GetStringValue(childDictionary, "UserIdentifier");
					}

					if (sunbedRequestModel != null)
					{
						BreakfastRequestModels.Add(sunbedRequestModel);
					}
				}
			}

			return BreakfastRequestModels;
		}
	}
}
