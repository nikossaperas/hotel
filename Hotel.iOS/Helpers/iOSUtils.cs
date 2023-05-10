using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Framework.Common;
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.Devices.Sensors;

namespace Hotel.iOS.Helpers
{
    public static class iOSUtils
    {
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
            catch (Exception ex) when (ex is OperationCanceledException)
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

        public static async Task<bool> GetAsync(string url, CancellationToken cancellationToken, Dictionary<string, string> headers = null, int minutesTimeout = 5)
        {
            try
            {
                bool result;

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
                        result = response.IsSuccessStatusCode;
                    }
                }

                return result;
            }
            catch (Exception ex) when (ex is OperationCanceledException)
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

        public static async Task<Tuple<bool, string, HttpStatusCode?>> GetJsonAsync(string url, CancellationToken cancellationToken, Dictionary<string, string> headers = null, int minutesTimeout = 5)
        {
            try
            {
                bool result;
                HttpStatusCode statusCode;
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
                        result = response.IsSuccessStatusCode;
                        statusCode = response.StatusCode;
                        jsonStringResult = await response.Content.ReadAsStringAsync().WithCancellation(cancellationToken);

                    }
                }

                return new Tuple<bool, string, HttpStatusCode?>(result, jsonStringResult, statusCode);
            }
            catch (Exception ex) when (ex is OperationCanceledException)
            {

            }
            catch (Exception ex) when (ex is WebException exception && exception.Status == WebExceptionStatus.RequestCanceled)
            {

            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            return new Tuple<bool, string, HttpStatusCode?>(false, null, null);
        }

        public static async Task<string> PostJson(string url, string jsonString, CancellationToken cancellationToken, Dictionary<string, string> headers = null, int minutesTimeout = 5)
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

                    using (var response = await client.PostAsync(url, new StringContent(jsonString, Encoding.UTF8, "application/json"), cancellationToken))
                    {
                        jsonStringResult = await response.Content.ReadAsStringAsync().WithCancellation(cancellationToken);
                    }
                }

                return jsonStringResult;
            }
            catch (Exception ex) when (ex is OperationCanceledException)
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

        public static async Task<bool> PostJsonAsync(string url, string jsonString, CancellationToken cancellationToken, Dictionary<string, string> headers = null, int minutesTimeout = 5)
        {
            try
            {
                bool result;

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

                    using (var response = await client.PostAsync(url, new StringContent(jsonString, Encoding.UTF8, "application/json"), cancellationToken))
                    {
                        result = response.IsSuccessStatusCode;
                    }
                }

                return result;
            }
            catch (Exception ex) when (ex is OperationCanceledException)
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

        public static DateTime UTCDateTimeToLocal(DateTime utcDateTime)
        {
            DateTime greeceTime;
            try
            {
                TimeZoneInfo tzi = GetGreeceTimeZoneInfo();
                greeceTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, tzi); // convert from utc to local

                return greeceTime;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);

                DateTime gmtTime = ((new DateTimeOffset(utcDateTime)).ToUniversalTime().DateTime);
                greeceTime = gmtTime.AddHours(3);
            }

            return greeceTime;
        }

        public static long GetCurrentUnixTimeInMilliseconds()
        {
            return new DateTimeOffset(GetCurrentLocalDateTime()).ToUnixTimeMilliseconds();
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

                DateTime gmtTime = ((new DateTimeOffset(dateInUTC)).ToUniversalTime().DateTime);
                return gmtTime.AddHours(3);
            }
        }

        public static string RemoveSpecialCharactersFromString(string input)
        {
            return string.Concat(input.Where(x => char.IsDigit(x) && !char.IsSymbol(x)));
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

        public static TimeSpan GetTimespanUntilStaticContentExpiration()
        {
            DateTime currentDateTime = GetCurrentLocalDateTime();
            DateTime nextExpirationDateTime = currentDateTime.AddDays(1).Date.Add(Constants.StaticContentExpirationTime);
            TimeSpan remainingTimeSpan = TimeSpan.FromTicks((nextExpirationDateTime - currentDateTime).Ticks);
            return remainingTimeSpan;
        }

        public static long GetTodayUnixTimeMilliseconds()
        {
            return new DateTimeOffset(GetCurrentLocalDateTime().Date).ToUnixTimeMilliseconds();
        }

        public static long GetTomorrowUnixTimeMilliseconds()
        {
            return new DateTimeOffset(GetCurrentLocalDateTime().Date.AddDays(1)).ToUnixTimeMilliseconds();
        }

        public static string ToHexString(NSData data)
        {
            var bytes = data.ToArray();

            if (bytes == null)
                return null;

            StringBuilder sb = new StringBuilder(bytes.Length * 2);

            foreach (byte b in bytes)
                sb.AppendFormat("{0:x2}", b);

            return sb.ToString().ToUpperInvariant();
        }
    }

    public static class PolylineDecoder
    {
        public static List<Location> DecodePolylinePoints(string encodedPoints)
        {
            if (encodedPoints == null || encodedPoints == "") return null;
            List<Location> poly = new List<Location>();
            char[] polylinechars = encodedPoints.ToCharArray();
            int index = 0;
            int currentLat = 0;
            int currentLng = 0;
            int next5bits;
            int sum;
            int shifter;
            try
            {
                while (index < polylinechars.Length)
                {
                    // calculate next latitude
                    sum = 0;
                    shifter = 0;
                    do
                    {
                        next5bits = (int)polylinechars[index++] - 63;
                        sum |= (next5bits & 31) << shifter;
                        shifter += 5;
                    } while (next5bits >= 32 && index < polylinechars.Length);
                    if (index >= polylinechars.Length)
                        break;
                    currentLat += (sum & 1) == 1 ? ~(sum >> 1) : (sum >> 1);
                    //calculate next longitude
                    sum = 0;
                    shifter = 0;
                    do
                    {
                        next5bits = (int)polylinechars[index++] - 63;
                        sum |= (next5bits & 31) << shifter;
                        shifter += 5;
                    } while (next5bits >= 32 && index < polylinechars.Length);
                    if (index >= polylinechars.Length && next5bits >= 32)
                        break;
                    currentLng += (sum & 1) == 1 ? ~(sum >> 1) : (sum >> 1);
                    Location p = new Location(Convert.ToDouble(currentLat) / 100000.0,
                        Convert.ToDouble(currentLng) / 100000.0);
                    poly.Add(p);
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            return poly;
        }
    }

    public static class NSDateExtensions
    {
        static DateTime reference = new DateTime(2001, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

        public static DateTime ToDateTime(this NSDate date)
        {
            var utcDateTime = reference.AddSeconds(date.SecondsSinceReferenceDate);
            var dateTime = utcDateTime.ToLocalTime();
            return dateTime;
        }

        public static NSDate ToNSDate(this DateTime datetime)
        {
            var utcDateTime = datetime.ToUniversalTime();
            var date = NSDate.FromTimeIntervalSinceReferenceDate((utcDateTime - reference).TotalSeconds);
            return date;
        }
    }

}
