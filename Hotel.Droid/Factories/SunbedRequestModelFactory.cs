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
			string status = snapshot.Child("Status").Value.ToString();
			string day = snapshot.Child("Day").Value.ToString();
			string requestTime = snapshot.Child("RequestTime").Value.ToString();
			string roomNumber = snapshot.Child("RoomNumber").Value.ToString();
			string sunbedNumber = snapshot.Child("SunbedNumber").Value.ToString();

			SunbedRequest breakfastRequest = new SunbedRequest();
			breakfastRequest.Key = snapshot.Key;
			breakfastRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);
			breakfastRequest.Day = day;
			breakfastRequest.RequestTime = long.Parse(requestTime);
			breakfastRequest.RoomNumber = int.Parse(roomNumber);
			breakfastRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);
			breakfastRequest.SunbedNumber = sunbedNumber;

			return breakfastRequest;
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