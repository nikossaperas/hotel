using Framework.Interfaces;
using Framework.Models;
using System;

namespace Framework.Helpers
{
	public static class Utils
	{
		public static string ApplicationDomain = "www.ilianthoshouses.com";
		public static string ApplicationMailerFrom = "ilianthoshouses@gmail.com";

		public static string FirebaseApplicationName = "ilianthos-houses.firebaseio.com";

		public static string DateFormatString = "dd/MM/yyyy";

		public static string GetPlatformSelectorPath(string reservationId)
		{
			return $"https://{ApplicationDomain}/PlatformSelector?uniqueId={reservationId}";
		}

		public static DateTime GetGreeceLocalDateTime()
		{
			TimeZoneInfo tzi = GetGreeceTimeZoneInfo();
			DateTime greeceTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tzi); // convert from utc to local

			return greeceTime;
		}
		public static DateTime GetDateFromUnixTimeMilliseconds(long requestTimeinUnixMilliseconds)
		{
			DateTime unlocalizedDateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(requestTimeinUnixMilliseconds);
			DateTime utcUnlocalizedDateTime = TimeZoneInfo.ConvertTimeToUtc(unlocalizedDateTime);

			TimeZoneInfo tzi = GetGreeceTimeZoneInfo();
			DateTime localizedDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcUnlocalizedDateTime, tzi); // convert from utc to local

			return localizedDateTime;
		}
		public static TimeZoneInfo GetGreeceTimeZoneInfo()
		{
			return TimeZoneInfo.FindSystemTimeZoneById("GTB Standard Time");
		}
		//TODO:Add the rest
		public static string GetFirebaseCollectionPath<T>(string accessToken) where T : IRequestModel
		{
			if (typeof(T) == typeof(TransferRequest))
			{
				return $"https://{FirebaseApplicationName}/TransferRequests.json?access_token={accessToken}";
			}
			else if (typeof(T) == typeof(DoNotDisturbRequest))
			{
				return $"https://{FirebaseApplicationName}/DoNotDisturbRequests.json?access_token={accessToken}";
			}
			return null;
		}
		//TODO:Add the rest
		public static string GetFirebaseCollectionItemPath<T>(T requestmodel, string accessToken) where T : IRequestModel
		{
			switch (requestmodel)
			{
				case TransferRequest transferRequest:
					{
						return $"https://{FirebaseApplicationName}/TransferRequests/{requestmodel.Key}.json?access_token={accessToken}";
					}
				case DoNotDisturbRequest doNotDisturbRequest:
					{
						return $"https://{FirebaseApplicationName}/DoNotDisturbRequests/{requestmodel.Key}.json?access_token={accessToken}";
					}
				default:
					return null;
			}
		}

		public static string GetFirebaseMealMenuVersionCollectionPath()
		{
			return $"https://{FirebaseApplicationName}/MealMenu.json?access_token=";
		}

		public static string GetFirebaseCollectionItemPathWithAuthToken(string requestType, string requestKey, string authtoken)
		{
			return $"https://{FirebaseApplicationName}/{requestType}/{requestKey}.json?access_token={authtoken}";
		}
	}
}
