using System;
using System.Globalization;
using System.Threading.Tasks;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Xamarin.Essentials;
using Framework.Common;
using Framework.Helpers;
using System.Net.Http;
using Microsoft.AppCenter.Crashes;
using Android.Drm;

namespace Hotel.Droid.Services
{
    public class Account : IAccount
    {
        public async Task<bool> ValidCheckedInReservation()
        {
            string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
            string firebaseUserEmail = await SecureStorage.GetAsync("FirebaseUserEmail");
            string firebaseUserPassword = await SecureStorage.GetAsync("FirebaseUserPassword");
            string stripePublicToken = await SecureStorage.GetAsync("StripePublicToken");
            string checkinDate = await SecureStorage.GetAsync("CheckinDate");
            string checkoutDate = await SecureStorage.GetAsync("CheckoutDate");
            string reservationCode = await SecureStorage.GetAsync("ReservationCode");
            string roomNumber = await SecureStorage.GetAsync("RoomNumber");

            if (!string.IsNullOrWhiteSpace(serverAPIToken) &&
                !string.IsNullOrWhiteSpace(firebaseUserEmail) &&
                !string.IsNullOrWhiteSpace(firebaseUserPassword) &&
                !string.IsNullOrWhiteSpace(stripePublicToken) &&
                !string.IsNullOrWhiteSpace(checkinDate) &&
                !string.IsNullOrWhiteSpace(checkoutDate) &&
                !string.IsNullOrWhiteSpace(reservationCode) &&
                !string.IsNullOrWhiteSpace(roomNumber))
            {
                if (!roomNumber.Equals(Constants.NonCheckedInRoomNumber, StringComparison.InvariantCultureIgnoreCase))
                    return true;
                else
                {
                    var checkedInRoomNumber = await GetRoomNumberForReservationCode(reservationCode);

                    if(!checkedInRoomNumber.Equals(Constants.NonCheckedInRoomNumber))
                    {
                        await SecureStorage.SetAsync("RoomNumber",checkedInRoomNumber);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return false;
        }

        public async Task<bool> ValidReservation()
        {
            string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
            string firebaseUserEmail = await SecureStorage.GetAsync("FirebaseUserEmail");
            string firebaseUserPassword = await SecureStorage.GetAsync("FirebaseUserPassword");
            string stripePublicToken = await SecureStorage.GetAsync("StripePublicToken");
            string checkinDate = await SecureStorage.GetAsync("CheckinDate");
            string checkoutDate = await SecureStorage.GetAsync("CheckoutDate");
            string reservationCode = await SecureStorage.GetAsync("ReservationCode");
            string roomNumber = await SecureStorage.GetAsync("RoomNumber");

            if (!string.IsNullOrWhiteSpace(serverAPIToken) &&
                !string.IsNullOrWhiteSpace(firebaseUserEmail) &&
                !string.IsNullOrWhiteSpace(firebaseUserPassword) &&
                !string.IsNullOrWhiteSpace(stripePublicToken) &&
                !string.IsNullOrWhiteSpace(checkinDate) &&
                !string.IsNullOrWhiteSpace(checkoutDate) &&
                !string.IsNullOrWhiteSpace(reservationCode) &&
                !string.IsNullOrWhiteSpace(roomNumber))
            {
                return true;
            }

            return false;
        }

        public async Task Logout()
        {
            await SecureStorage.SetAsync("ServerAPIToken", string.Empty);
            await SecureStorage.SetAsync("FirebaseUserEmail", string.Empty);
            await SecureStorage.SetAsync("FirebaseUserPassword", string.Empty);
            await SecureStorage.SetAsync("StripePublicToken", string.Empty);
            await SecureStorage.SetAsync("CheckinDate", string.Empty);
            await SecureStorage.SetAsync("CheckoutDate", string.Empty);
            await SecureStorage.SetAsync("ReservationCode", string.Empty);
            await SecureStorage.SetAsync("isPartner", string.Empty);
            await SecureStorage.SetAsync("Role", string.Empty);
            await SecureStorage.SetAsync("PartnerToken", string.Empty);
        }

        public async Task<bool> IsCurrentDateOutsideReservationDates()
        {
            string checkoutDateString = await SecureStorage.GetAsync("CheckoutDate");
            string checkinDateString = await SecureStorage.GetAsync("CheckinDate");
            if (string.IsNullOrWhiteSpace(checkinDateString) || string.IsNullOrWhiteSpace(checkoutDateString))
                return true;

            bool requestOnFutureDate = false;
            if (DateTime.TryParseExact(checkoutDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkoutDate))
            {
                DateTime greeceTime = DroidUtils.GetCurrentLocalDateTime();
                requestOnFutureDate = greeceTime > checkoutDate.Date.AddHours(Constants.CheckOutTime);//Checkout is suppose to happen at XX noon
            }

            bool requestOnPastDate = false;
            if (DateTime.TryParseExact(checkinDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkinDate))
            {
                DateTime greeceTime = DroidUtils.GetCurrentLocalDateTime();
                requestOnPastDate = greeceTime < checkinDate.Date.AddHours(Constants.CheckInTime);//Checkin is suppose to happen at XX morning
            }

            bool isCurrentDateOutsizeReservationDates = requestOnPastDate || requestOnFutureDate;

            return isCurrentDateOutsizeReservationDates;
        }

        public async Task<bool> IsCurrentDateBeforeCheckOutDate()
        {
            string checkoutDateString = await SecureStorage.GetAsync("CheckoutDate");
            if (string.IsNullOrEmpty(checkoutDateString))
                return false;

            bool isCurrentDateBeforeCheckOutDate = false;

            if (DateTime.TryParseExact(checkoutDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkoutDate))
            {
                DateTime greeceTime = DroidUtils.GetCurrentLocalDateTime();
                isCurrentDateBeforeCheckOutDate = greeceTime < checkoutDate.Date.AddHours(Constants.CheckOutTime);//Checkout is suppose to happen at XX noon
            }

            return isCurrentDateBeforeCheckOutDate;

        }

        public async Task<bool> IsServiceEnabledForCustomer(string serviceName)
        {
            //TODO: On VerifyReservation, store in SecureStorage all properties returned representing the enabled services for the customer
            //sth like isWineRequestEnabledForCustomer/IsBreakfastRequestEnabledForCustomer etc
            return await Task.FromResult(false);
        }

        private async Task<string> GetRoomNumberForReservationCode(string reservationCode)
        {
            string roomNumber = Constants.NonCheckedInRoomNumber;
            HotelHttpClient httpClient = null;

            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                HttpResponseMessage getRoomNumberResultResponse = await httpClient.GetAsync(Urls.GetRoomNumberForReservationUrl(reservationCode));

                if (getRoomNumberResultResponse.IsSuccessStatusCode)
                {
                     string roomNumberResponseString = await getRoomNumberResultResponse.Content.ReadAsStringAsync();   
                     if (!string.IsNullOrEmpty(roomNumberResponseString))
                           roomNumber = roomNumberResponseString;
                }                    
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                httpClient?.Dispose();
            }

            return roomNumber;
        }
    }
}