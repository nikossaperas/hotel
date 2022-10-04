using System;
using System.Globalization;
using System.Threading.Tasks;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Xamarin.Essentials;

namespace Hotel.Integrated.Droid.Services
{
	public class Account :IAccount
	{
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
				requestOnFutureDate = greeceTime > checkoutDate.Date.AddHours(12);//Checkout is suppose to happen at 12 noon
			}

			bool requestOnPastDate = false;
			if (DateTime.TryParseExact(checkinDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkinDate))
			{
				DateTime greeceTime = DroidUtils.GetCurrentLocalDateTime();
				requestOnPastDate = greeceTime < checkinDate.Date.AddHours(12);//Checkin is suppose to happen at 12 noon
			}

			bool  isCurrentDateOutsizeReservationDates = requestOnPastDate || requestOnFutureDate;

			return isCurrentDateOutsizeReservationDates;
		}

		public async Task<bool> IsCurrentDateBeforeCheckOutDate()
		{
			string checkoutDateString = await SecureStorage.GetAsync("CheckoutDate");
			if(string.IsNullOrEmpty(checkoutDateString))
				return false;

			bool isCurrentDateBeforeCheckOutDate = false;

			if (DateTime.TryParseExact(checkoutDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkoutDate))
			{
				DateTime greeceTime = DroidUtils.GetCurrentLocalDateTime();
				isCurrentDateBeforeCheckOutDate = greeceTime < checkoutDate.Date.AddHours(12);//Checkout is suppose to happen at 12 noon
			}

			return isCurrentDateBeforeCheckOutDate;

		}
	}
}