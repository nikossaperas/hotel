using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Framework.Helpers;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;

namespace Hotel.iOS.Services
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

        public async Task CompleteECheckIn()
        {
            await SecureStorage.SetAsync("ECheckInCopmleted", bool.TrueString);
        }

        public void ResetECheckIn()
        {
            SecureStorage.SetAsync("ECheckInCopmleted", bool.FalseString).GetAwaiter().GetResult();
        }

        public bool IsECheckinServiceUploadCompleted()
        {
            string isECheckinServiceCompleted = SecureStorage.GetAsync("ECheckInUploadCopmleted").GetAwaiter().GetResult();
            if (string.IsNullOrEmpty(isECheckinServiceCompleted))
                return false;

            return bool.Parse(isECheckinServiceCompleted);
        }

        public void CompleteECheckInUplaod()
        {
            SecureStorage.SetAsync("ECheckInUploadCopmleted", bool.TrueString).GetAwaiter().GetResult();
        }

        public void ResetECheckInUplaod()
        {
            SecureStorage.SetAsync("ECheckInUploadCopmleted", bool.FalseString).GetAwaiter().GetResult();
        }

        public async Task CheckECheckInSubmition()
        {
            try
            {
                if (await IsECheckinServiceCompleted())
                    return;

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                string reservationCode = (await SecureStorage.GetAsync("ReservationCode"))?.ToString();

                if (string.IsNullOrEmpty(serverApiToken) || string.IsNullOrEmpty(reservationCode))
                    return;

                var headers = new Dictionary<string, string>();
                headers.Add("ServerAPIToken", serverApiToken);

                string resultString = await iOSUtils.GetJson(Urls.GetHasCustomerECheckedInUrl(reservationCode), CancellationToken.None, headers);

                if (!string.IsNullOrEmpty(resultString))
                {
                    if (string.Equals(resultString, Boolean.TrueString, StringComparison.OrdinalIgnoreCase))
                    {
                        await CompleteECheckIn();
                    }
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}
