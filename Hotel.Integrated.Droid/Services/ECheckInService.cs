using Framework.Helpers;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace Hotel.Integrated.Droid.Services
{
    public class ECheckInService : IECheckInService
    {
        public async Task<bool> IsECheckinServiceCompleted()
        {
            string isECheckinServiceCompleted = await SecureStorage.GetAsync("ECheckInCopmleted");
            if (string.IsNullOrEmpty(isECheckinServiceCompleted))
                return false;

            return bool.Parse(isECheckinServiceCompleted);
        }

        public async Task ResetECheckIn()
        {
            await SecureStorage.SetAsync("ECheckInCopmleted", bool.FalseString);
        }

        public bool IsECheckinServiceUploadCompleted()
        {
            string isECheckinServiceCompleted = SecureStorage.GetAsync("ECheckInUploadCopmleted").GetAwaiter().GetResult();
            if (string.IsNullOrEmpty(isECheckinServiceCompleted))
                return false;

            return bool.Parse(isECheckinServiceCompleted);
        }

        public async Task CompleteECheckIn()
        {
            await SecureStorage.SetAsync("ECheckInCopmleted", bool.TrueString);
        }

        public void CompleteECheckInUplaod()
        {
            SecureStorage.SetAsync("ECheckInUploadCopmleted", bool.TrueString).GetAwaiter().GetResult();
        }

        public async Task ResetECheckInUplaod()
        {
            await SecureStorage.SetAsync("ECheckInUploadCopmleted", bool.FalseString);
        }

        public async Task<bool> CheckECheckInSubmition()
        {
            HotelHttpClient httpClient = null;
            try
            {
                if (await IsECheckinServiceCompleted())
                    return true;

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                string reservationCode = (await SecureStorage.GetAsync("ReservationCode"))?.ToString();

                if (string.IsNullOrEmpty(serverApiToken) || string.IsNullOrEmpty(reservationCode))
                    return false;

                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetHasCustomerECheckedInUrl(reservationCode));

                if (resultsResponse.IsSuccessStatusCode)
                {
                    string resultString = await resultsResponse.Content.ReadAsStringAsync();
                    if (string.Equals(resultString, Boolean.TrueString, StringComparison.OrdinalIgnoreCase))
                    {
                        await CompleteECheckIn();
                        return true;
                    }
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);                
            }
            finally
            {
                httpClient?.Dispose();
            }

            return false;
        }
    }
}