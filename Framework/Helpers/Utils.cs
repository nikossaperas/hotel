using Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Framework.Common;
using System.Reflection;
using System.IO;
using Framework.Models;
using Newtonsoft.Json;

namespace Framework.Helpers
{
	public static class Utils
	{
        public static string DateFormatString = "dd/MM/yyyy";
		public static string[] SunbedNumbers = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

		public static List<List<T>> SplitListIntoSubListsOfNSize<T>(IList<T> source, int nSize)
		{
			return source
				.Select((x, i) => new { Index = i, Value = x })
				.GroupBy(x => x.Index / nSize)
				.Select(x => x.Select(v => v.Value).ToList())
				.ToList();
		}

		public static string GetPlatformSelectorPath(IConstants constants, string reservationId)
		{
			return $"https://{constants.ApplicationDomain}/PlatformSelector?uniqueId={reservationId}";
		}

		public static DateTime GetCurrentLocalDateTime()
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

		public static string GetSunbedNumber(int index)
		{	
			return SunbedNumbers[index];
		}

		public static int GetSunbexIndex(string sunbedNumber)
		{	
			return SunbedNumbers.ToList().IndexOf(sunbedNumber);
		}

		public static string GetMealMenuVersionUrl(IConstants constants)
		{
			return $"https://{constants.FirebaseApplicationName}/MealMenu/Version";
		}

		public static string GetBreakfastMenuVersionUrl(IConstants constants)
		{
			return $"https://{constants.FirebaseApplicationName}/BreakfastMenu/Version";
		}

		public static string GetServiceRequestUrl(IConstants constants, string serviceRequest)
		{
			return $"https://{constants.FirebaseApplicationName}/" + serviceRequest;
		}

		public static string GetServiceRequestUrl<T>(IConstants constants) where T : IRequestModel
		{
			return $"https://{constants.FirebaseApplicationName}/" + GetFirebaseCollectionName<T>();
		}

		public static string GetFirebaseCollectionPath<T>(IConstants constants) where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{constants.FirebaseApplicationName}/{collectionName}.json?access_token=";
		}

		public static string GetFirebaseCollectionItemPath<T>(IConstants constants, string requestKey) where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{constants.FirebaseApplicationName}/{collectionName}/{requestKey}.json?access_token=";
		}

		public static string GetFirebaseCollectionItemWithFilterPath<T>(IConstants constants, string filterProperty, string filterValue) where T : IRequestModel
		{
			string collectionName = ToPlural(typeof(T).Name);

			return $"https://{constants.FirebaseApplicationName}/{collectionName}.json?orderBy=\"{filterProperty}\"&equalTo={filterValue}&access_token=";

		}
	
		public static string ToPlural(string baseString)
		{
			return baseString + "s";
		}

		public static string GetFirebaseMealMenuVersionCollectionPath(IConstants constants)
		{
			return $"https://{constants.FirebaseApplicationName}/MealMenu.json?access_token=";
		}

		public static string GetFirebaseBreakfastMenuVersionCollectionPath(IConstants constants)
		{
			return $"https://{constants.FirebaseApplicationName}/BreakfastMenu.json?access_token=";
		}

		public static string GetFirebaseBreakfastMenuCategoriesVersionCollectionPath(IConstants constants, string categoryId)
		{
			return $"https://{constants.FirebaseApplicationName}/BreakfastMenuCategories/{categoryId}.json?access_token=";
		}

		public static string GetFirebaseCollectionName<T>() where T : IRequestModel
		{
			return typeof(T).Name.Replace("Model", "").Trim() + "s";
		}

		public static string GetUserIdentifier(string roomNumber)
		{
			return $"Room Number:{roomNumber}";
		}

		public static string GetCollectionName(Enums.RoomServices roomService)
		{
			return $"{roomService}Requests";
		}

		public static string GetServiceType(string serviceName)
		{
			return serviceName.TrimEnd('s');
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
			return (decimal.Parse(money, new NumberFormatInfo() { NumberDecimalSeparator = ".", NumberDecimalDigits = 2 }));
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

		public static async Task<bool> Get(string url, Dictionary<string, string> headers = null, int minutesTimeout = 5)
		{
			try
			{
				bool success;

				using (HttpClient client = new HttpClient())
				{
					client.Timeout = TimeSpan.FromMinutes(minutesTimeout);

					if (headers != null && headers.Any())
					{
						foreach (KeyValuePair<string, string> header in headers)
						{
							client.DefaultRequestHeaders.Add(header.Key, header.Value);
						}
					}

					using (HttpResponseMessage response = await client.GetAsync(url, CancellationToken.None))
					{
						success = response.StatusCode == HttpStatusCode.OK;
					}
				}

				return success;
			}
			catch (Exception ex) when (ex is OperationCanceledException)
			{

			}
			catch (Exception ex) when (ex is WebException exception && exception.Status == WebExceptionStatus.RequestCanceled)
			{

			}
			catch (Exception ex)
			{
				throw ex;
			}
			return default;
		}

		public static bool IsValidEmail(string email)
		{
			try
			{
				var addr = new System.Net.Mail.MailAddress(email);
				return addr.Address == email;
			}
			catch
			{
				return false;
			}
		}

		public static string GetImageFileNameFromTitle(string title)
		{
			//Remove all spaces then all invalid chars
			 var filename = title.Replace(" ","").Trim();			
			 return string.Concat(filename.Split(Path.GetInvalidFileNameChars()));
		}

		public static bool CanStringBeDeserializedToObject<T>(string jsonstring)
		{
			try
			{
				T deserializedObject = JsonConvert.DeserializeObject<T>(jsonstring);
				return true;
			}
			catch(Exception)
			{
				return false;
			}
		}
	}

	#region Enum Helpers
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class EnumAttribute : Attribute
	{
		public EnumAttribute()
		{
		}
	}

	public class DisplayText : EnumAttribute
	{
		public string Value { get; set; }
	}

	public static class EnumExtension
	{
		public static string GetDisplayText(this Enum @enum)
		{
			Type type = @enum.GetType();
			FieldInfo fieldInfo = type.GetField(@enum.ToString());
			EnumAttribute[] atts = (EnumAttribute[])fieldInfo.GetCustomAttributes(typeof(EnumAttribute), false);

			var mathingAttribute = atts.Length > 0 ? atts.FirstOrDefault(a => (a as DisplayText) != null) as DisplayText : null;
			if (mathingAttribute != null)
			{
				return mathingAttribute.Value;
			}
			else
			{
				return @enum.ToString();
			}
		}

		public static EnumAttribute GetAttribute<T>(this Enum @enum) where T : EnumAttribute
		{
			Type type = @enum.GetType();
			FieldInfo fieldInfo = type.GetField(@enum.ToString());
			EnumAttribute[] atts = (EnumAttribute[])fieldInfo.GetCustomAttributes(typeof(EnumAttribute), false);

			var mathingAttribute = atts.Length > 0 ? atts.FirstOrDefault(a => a.GetType() == typeof(T)) : null;
			return mathingAttribute;
		}
	}
	#endregion
}
