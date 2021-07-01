using Firebase.Database;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;
using System;

namespace Hotel.Droid.Factories
{
	public static class SunbedRequestModelFactory
	{
		public static SunbedRequest FromStatusAndKey(string status, string key)
		{
			SunbedRequest breakfastRequest = new SunbedRequest();
			breakfastRequest.Key = key;
			breakfastRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);

			return breakfastRequest;
		}

		public static SunbedRequest FromSnapshot(DataSnapshot snapshot)
		{
			string id = snapshot.Child("Id").Value.ToString();
			string status = snapshot.Child("Status").Value.ToString();
			string day = snapshot.Child("Day").Value.ToString();
			string requestTime = snapshot.Child("RequestTime").Value.ToString();
			string roomNumber = snapshot.Child("RoomNumber").Value.ToString();
			string sunbedNumber = snapshot.Child("SunbedNumber").Value.ToString();
			int timeInterval = int.Parse(snapshot.Child("TimeInterval").Value.ToString());

			SunbedRequest sunbedRequest = new SunbedRequest();
			sunbedRequest.Id = id; 
			sunbedRequest.Key = snapshot.Key;
			sunbedRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);
			sunbedRequest.Day = day;
			sunbedRequest.RequestTime = long.Parse(requestTime);
			sunbedRequest.RoomNumber = int.Parse(roomNumber);
			sunbedRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);
			sunbedRequest.SunbedNumber = sunbedNumber;
			sunbedRequest.TimeInterval = (Enums.SunbedRequestTimeInterval)timeInterval;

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
			sunbedRequest.RequestTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();

			return sunbedRequest;
		}
	}
}