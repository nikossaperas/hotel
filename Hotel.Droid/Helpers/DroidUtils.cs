using System;
using System.Collections.Generic;
using System.Linq;
using Android.OS;
using Android.Text;
using Android.Content;
using Microsoft.AppCenter.Crashes;
using Framework.Common;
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
                        return $"{DroidPages.Anthos} House";
                    }
                case DroidPages.Faethon:
                    {
                        return $"{DroidPages.Faethon} House";
                    }
                case DroidPages.Helios:
                    {
                        return $"{DroidPages.Helios} Villa";
                    }
                case DroidPages.ThingsToDo:
                    {
                        return "Things to do";
                    }
                case DroidPages.Home:
                    {
                        return Constants.HotelName;
                    }
                case DroidPages.Events:
                    {
                        return "Events";
                    }
                case DroidPages.ThingsToMap:
                    {
                        return DroidPages.ThingsToMap.ToString();
                    }
                case DroidPages.Info:
                    {
                        return "Information";
                    }
                case DroidPages.Services:
                    {
                        return "Services";
                    }
                case DroidPages.Account:
                    {
                        return "Account";
                    }
                default:
                    {
                        return Constants.HotelName;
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
                case RoomServices.Breakfast:
                    {
                        return "Breakfast In Bed Requests Monitor";
                    }
                case RoomServices.Meal:
                    {
                        return "Meal Requests Monitor";
                    }
                case RoomServices.Wine:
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
                case HotelServices.Transfer:
                    {
                        return "Transfer Requests Monitor";
                    }
                default:
                    return string.Empty;
            }
        }

        public static DateTime GetCurrentLocalDateTime()
        {
            DateTime greeceTime;
            try
            {
                TimeZoneInfo tzi = GetGreeceTimeZoneInfo();
                greeceTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tzi); // convert from utc to local

                return greeceTime;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);

                DateTime gmtTime = ((new DateTimeOffset(DateTime.UtcNow)).ToUniversalTime().DateTime);
                greeceTime = gmtTime.AddHours(3);
            }

            return greeceTime;
        }

        public static TimeZoneInfo GetGreeceTimeZoneInfo()
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens");
        }

        public static long GetCurrentUnixTimeInMilliseconds()
        {
            return new DateTimeOffset(GetCurrentLocalDateTime()).ToUnixTimeMilliseconds();
        }

        public static long GetTodayUnixTimeMilliseconds()
        {
            return new DateTimeOffset(GetCurrentLocalDateTime().Date).ToUnixTimeMilliseconds();
        }

        public static long GetTomorrowUnixTimeMilliseconds()
        {
            return new DateTimeOffset(GetCurrentLocalDateTime().Date.AddDays(1)).ToUnixTimeMilliseconds();
        }

        public static string GetDateStringFromUnixTimeMilliseconds(long requestTimeinUnixMilliseconds)
        {
            return GetDateFromUnixTimeMilliseconds(requestTimeinUnixMilliseconds).ToString("dd/MM/yyyy HH:mm:ss");
        }

        public static DateTime GetDateFromUnixTimeMilliseconds(long requestTimeinUnixMilliseconds)
        {
            DateTime dateInUTC = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(requestTimeinUnixMilliseconds).ToUniversalTime();
            DateTime localTime;
            try
            {
                TimeZoneInfo tzi = GetGreeceTimeZoneInfo();
                localTime = TimeZoneInfo.ConvertTimeFromUtc(dateInUTC, tzi); // convert from utc to local

                return localTime;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return dateInUTC.AddHours(3);
            }
        }

        public static Dictionary<string, string> GetQueryStringDictionaryFromURL(string url)
        {
            Uri uri = new Uri(url);
            string query = uri.Query.Substring(uri.Query.IndexOf('?') + 1); // +1 for skipping '?'
            string[] pairs = query.Split('&');
            return pairs
                .Select(o => o.Split('='))
                .Where(items => items.Count() == 2)
                .ToDictionary(pair => Uri.UnescapeDataString(pair[0]),
                    pair => Uri.UnescapeDataString(pair[1]));
        }

        public static TimeSpan GetTimespanUntilStaticContentExpiration()
        {
            DateTime currentDateTime = GetCurrentLocalDateTime();
            DateTime nextExpirationDateTime = currentDateTime.AddDays(1).Date.Add(Constants.StaticContentExpirationTime);
            TimeSpan remainingTimeSpan = TimeSpan.FromTicks((nextExpirationDateTime - currentDateTime).Ticks);
            return remainingTimeSpan;
        }

        public static SpannableString GetNoUnderlinedLinkFromString(string htmlUrl)
        {
            ISpanned UrlText = DroidUtils.FromHtml(htmlUrl);
            SpannableString spannableText = new SpannableString(UrlText);
            spannableText.SetSpan(new URLSpanNoUnderline(UrlText.ToString()), 0, UrlText.ToString().Length, 0);
            return spannableText;
        }
    }
}