using Framework.Interfaces;
using System;
using System.Diagnostics;
using System.Globalization;
using Framework.Common;

namespace Framework.Helpers
{
	public static class Utils
	{
		public static int HotelRoomNumbers = 99;
		public static string ApplicationDomainTemp = "saperasnikos-001-site1.atempurl.com"; //TODO: Use the one below!!!!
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
		
		public static string GetFirebaseCollectionPath<T>() where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{FirebaseApplicationName}/{collectionName}.json?access_token=";
		}

		public static string GetFirebaseCollectionItemPath<T>(string requestKey) where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{FirebaseApplicationName}/{collectionName}/{requestKey}.json?access_token=";
		}

		public static string GetFirebaseCollectionItemWithFilterPath<T>(string filterProperty,string filterValue) where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{FirebaseApplicationName}/{collectionName}.json?orderBy=\"{filterProperty}\"&equalTo={filterValue}&access_token=";

		}

		public static string ToPlural(string baseString)
		{
			return baseString + "s";
		}
		public static string GetFirebaseMealMenuVersionCollectionPath()
		{
			return $"https://{FirebaseApplicationName}/MealMenu.json?access_token=";
		}
		public static string GetFirebaseCollectionName<T>() where T : IRequestModel
		{
			return typeof(T).Name.Replace("Model", "").Trim() + "s";
		}

		public static string GetUserIdentifier(string roomNumber, string email)
		{
			string userIdentifier = !string.IsNullOrEmpty(roomNumber)
				? $"Room Number:{roomNumber} {(string.IsNullOrEmpty(email) ? "" : $" ({email})")}"
				: $"Email: {email}";

			return userIdentifier;
		}

		public static string GetCollectionName(Enums.RoomServices roomService)
		{
			return $"{roomService}Requests";
		}

		public static string GetCollectionName(Enums.HotelServices hotelService)
		{
			return $"{hotelService}Requests";
		}

		public static string GetCollectionName(string serviceName)
		{
			return $"{serviceName}Requests";
		}

		public static string GetServiceNameFromCollectionName(string collectionName)
		{
			return collectionName.Replace("Requests", "");
		} 

		public static string MoneyToString(string money)
		{
			return (decimal.Parse(money, new NumberFormatInfo() { NumberDecimalSeparator = ".", NumberDecimalDigits = 2 })).ToString("N", CultureInfo.InvariantCulture);
		}
		public static string MoneyDecimalToString(decimal money)
		{
			return money.ToString("N", CultureInfo.InvariantCulture);
		}

		public static decimal MoneyStringToDecimal(string money)
		{
			return (decimal.Parse(money, new NumberFormatInfo() {NumberDecimalSeparator = ".", NumberDecimalDigits = 2}));
		}

		public static Enums.PaymentNetwork? GetPaymentNetwork(string creditCardNumber)
		{
			if (string.IsNullOrEmpty(creditCardNumber))
			{
				return null;
			}

			if (creditCardNumber.StartsWith("4"))
			{
				return Enums.PaymentNetwork.Visa;
			}
			else if (creditCardNumber.StartsWith("5"))
			{
				return Enums.PaymentNetwork.Mastercard;
			}
			else if (creditCardNumber.StartsWith("3"))
			{
				return Enums.PaymentNetwork.Amex;
			}
			else
			{
				return null;
			}
		}

		public static bool IsRoomService(string service)
		{
			return Enum.TryParse(service, out Enums.RoomServices _);
		}

		public static bool IsHotelService(string service)
		{
			return Enum.TryParse(service, out Enums.HotelServices _);
		}
	}
}
