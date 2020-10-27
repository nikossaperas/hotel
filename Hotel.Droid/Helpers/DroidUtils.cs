using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Android.Gms.Maps.Model;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Text;
using Android.Text.Style;
using Android.Content;
using Microsoft.AppCenter.Crashes;
using static Framework.Common.Enums;

namespace Hotel.Droid.Helpers
{
	public static class DroidUtils
	{
#pragma warning disable CS0618 // Type or member is obsolete
		public static ISpanned FromHtml(String html)
		{
			if (string.IsNullOrEmpty(html))
			{
				html = "";
			}

			if (Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.N)
			{
				return Html.FromHtml(html, Android.Text.FromHtmlOptions.ModeLegacy);
			}
			else
			{

				return Html.FromHtml(html);

			}
		}
#pragma warning restore CS0618 // Type or member is obsolete

		public static async Task<string> GetJson(string url, CancellationToken cancellationToken, Dictionary<string, string> headers = null, int minutesTimeout = 5)
		{
			try
			{
				string jsonStringResult;

				using (var client = new HttpClient())
				{
					client.Timeout = TimeSpan.FromMinutes(minutesTimeout);

					if (headers != null && headers.Any())
					{
						foreach (var header in headers)
						{
							client.DefaultRequestHeaders.Add(header.Key, header.Value);
						}
					}

					cancellationToken.ThrowIfCancellationRequested();

					using (var response = await client.GetAsync(url, cancellationToken))
					{
						jsonStringResult = await response.Content.ReadAsStringAsync().WithCancellation(cancellationToken);
					}
				}

				return jsonStringResult;
			}
			catch (Exception ex) when (ex is System.OperationCanceledException)
			{

			}
			catch (Exception ex) when (ex is WebException exception && exception.Status == WebExceptionStatus.RequestCanceled)
			{

			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
			return default;
		}

		public static Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken)
		{
			return task.IsCompleted
				? task : task.ContinueWith(completedTask => completedTask.GetAwaiter().GetResult(), cancellationToken, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}

		public static string GetHouseName(string pagename)
		{
			Enum.TryParse(pagename, out DroidPages page);
			return GetPageTitle(page);
		}

		public static int GetPixelsFromDP(Context context, int dp)
		{
			return (int)(dp * context.Resources.DisplayMetrics.Density);
		}

		public static int GetTabLayoutDefaultHeightPixels(Context context)
		{
			//https://stackoverflow.com/questions/33670481/what-is-the-default-height-on-androids-tablayout
			return GetPixelsFromDP(context, 48);
		}

		public static string GetPageTitle(DroidPages page)
		{
			switch (page)
			{
				case DroidPages.Anthos:
					{
						return String.Format("{0} House", DroidPages.Anthos.ToString());
					}
				case DroidPages.Faethon:
					{
						return String.Format("{0} House", DroidPages.Faethon.ToString());
					}
				case DroidPages.Helios:
					{
						return String.Format("{0} Villa", DroidPages.Helios.ToString());
					}
				case DroidPages.ThingsToDo:
					{
						return "Things to do";
					}
				case DroidPages.IlianthosHouses:
					{
						return "Ilianthos Houses";
					}
				case DroidPages.Notifications:
					{
						return "Events";
					}
				case DroidPages.VerifyReservation:
					{
						return "Verify Reservation";
					}
				case DroidPages.RequestedServices:
					{
						return "Requested Services";
					}
				case DroidPages.Map:
					{
						return DroidPages.Map.ToString();
					}
				case DroidPages.Info:
					{
						return "Information";
					}
				case DroidPages.RoomServices:
					{
						return "Room Services";
					}
				case DroidPages.HotelServices:
					{
						return "Hotel Services";
					}
				case DroidPages.VerifyPartner:
					{
						return DroidPages.VerifyPartner.ToString();
					}
				case DroidPages.Administration:
					{
						return DroidPages.Administration.ToString();
					}
				default:
					{
						return string.Empty;
					}
			}
		}

		public static string GetRoomServicePageTitle(RoomServices roomService)
		{
			switch (roomService)
			{
				case RoomServices.DoNotDisturb:
					{
						return "Do Not Disturb Requests Monitor";
					}
				case RoomServices.ACOnDemand:
					{
						return "Air Condition Requests Monitor";
					}
				case RoomServices.Amenities:
					{
						return "Amenities Requests Monitor";
					}
				case RoomServices.BreakfastInBed:
					{
						return "Breakfast In Bed Requests Monitor";
					}
				case RoomServices.MealRequest:
					{
						return "Meal Requests Monitor";
					}
				case RoomServices.WineConctailRequest:
					{
						return "Wine/Coctail Requests Monitor";
					}

				default:
					return string.Empty;
			}
		}

		public static string GetHotelServicePageTitle(HotelServices hotelService)
		{
			switch (hotelService)
			{
				case HotelServices.Baggage:
					{
						return "Baggage Transfer Requests Monitor";
					}
				case HotelServices.EarlyCheckIn:
					{
						return "Early Check in Requests Monitor";
					}
				case HotelServices.LateCheckOut:
					{
						return "Late Checkout Requests Monitor";
					}
				case HotelServices.HotelShop:
					{
						return "Hotel Shop Requests Monitor";
					}
				case HotelServices.Sunbed:
					{
						return "Sunbed Requests Monitor";
					}
				case HotelServices.TransferRequest:
					{
						return "Transfer Requests Monitor";
					}
				default:
					return string.Empty;
			}
		}

		public static DateTime GetCurrentLocalDateTime()
		{
			var gmtTime = ((new DateTimeOffset(DateTime.UtcNow)).ToUniversalTime().DateTime);
			var greeceTime = gmtTime.AddHours(3);

			return greeceTime;
		}

		public static DateTime UTCDateTimeToLocal(DateTime utcDateTime)
		{
			var greeceTime = utcDateTime.AddHours(3);
			return greeceTime;
		}

		public static long GetCurrentUnixTimeInMilliseconds()
		{
			return new DateTimeOffset(GetCurrentLocalDateTime()).ToUnixTimeMilliseconds();
		}

		public static string GetDateStringFromUnixTimeMilliseconds(long requestTimeinUnixMilliseconds)
		{
			return (new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(requestTimeinUnixMilliseconds).ToUniversalTime().AddHours(3)).ToString("dd/MM/yyyy HH:mm:ss");
		}

		public static DateTime GetDateFromUnixTimeMilliseconds(long requestTimeinUnixMilliseconds)
		{
			return (new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(requestTimeinUnixMilliseconds).ToUniversalTime().AddHours(3));
		}

		public static PaymentNetwork? GetPaymentNetwork(string creditCardNumber)
		{
			if (string.IsNullOrEmpty(creditCardNumber))
			{
				return null;
			}

			if (creditCardNumber.StartsWith("4"))
			{
				return PaymentNetwork.Visa;
			}
			else if (creditCardNumber.StartsWith("5"))
			{
				return PaymentNetwork.Mastercard;
			}
			else if (creditCardNumber.StartsWith("3"))
			{
				return PaymentNetwork.Amex;
			}
			else
			{
				return null;
			}
		}

		public static Dictionary<string, string> GetQueryStringDictionaryFromURL(string url)
		{
			var uri = new Uri(url);
			var query = uri.Query.Substring(uri.Query.IndexOf('?') + 1); // +1 for skipping '?'
			var pairs = query.Split('&');
			return pairs
				.Select(o => o.Split('='))
				.Where(items => items.Count() == 2)
				.ToDictionary(pair => Uri.UnescapeDataString(pair[0]),
					pair => Uri.UnescapeDataString(pair[1]));
		}
	}
}