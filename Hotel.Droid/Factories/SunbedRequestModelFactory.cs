using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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

		public static SunbedRequest NewSunbedRequest(string appcenterInstallationId, string reservationCode, int roomNumber, string userIdentifier, string sunbedNumber,Enums.SunbedRequestTimeInterval timeInterval,string day)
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