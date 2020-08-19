using Framework.Interfaces;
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
		
		public static string GetFirebaseCollectionPath<T>(string accessToken) where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{FirebaseApplicationName}/{collectionName}.json?access_token={accessToken}";
		}

		public static string GetFirebaseCollectionItemPath<T>(string requestKey,string accessToken = null) where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{FirebaseApplicationName}/{collectionName}/{requestKey}.json?access_token={accessToken??string.Empty}";
		}

		public static string GetFirebaseCollectionItemPath<T>(T requestModel, string accessToken) where T : IRequestModel
		{
			string collectionName = Utils.ToPlural(typeof(T).Name);

			return $"https://{FirebaseApplicationName}/{collectionName}/{requestModel.Key}.json?access_token={accessToken}";
		}

		public static string ToPlural(string baseString)
		{
			return baseString + "s";
		}
		public static string GetFirebaseMealMenuVersionCollectionPath()
		{
			return $"https://{FirebaseApplicationName}/MealMenu.json?access_token=";
		}

		public static string GetFirebaseCollectionItemPathWithAuthToken(string requestType, string requestKey, string authToken)
		{
			return $"https://{FirebaseApplicationName}/{requestType}/{requestKey}.json?access_token={authToken}";
		}
	}
}
