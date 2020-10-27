using System;
using System.Globalization;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace Hotel.Droid.Helpers
{
	public static class Account
	{
		public static async Task<bool> ValidReservation()
		{
			var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
			var firebaseUserEmail = await SecureStorage.GetAsync("FirebaseUserEmail");
			var firebaseUserPassword = await SecureStorage.GetAsync("FirebaseUserPassword");
			var stripePublicToken = await SecureStorage.GetAsync("StripePublicToken");
			var checkinDate = await SecureStorage.GetAsync("CheckinDate");
			var checkoutDate = await SecureStorage.GetAsync("CheckoutDate");
			var reservationCode = await SecureStorage.GetAsync("ReservationCode");

			if (!string.IsNullOrWhiteSpace(serverAPIToken) &&
			    !string.IsNullOrWhiteSpace(firebaseUserEmail) &&
			    !string.IsNullOrWhiteSpace(firebaseUserPassword) &&
			    !string.IsNullOrWhiteSpace(stripePublicToken) &&
			    !string.IsNullOrWhiteSpace(checkinDate) &&
			    !string.IsNullOrWhiteSpace(checkoutDate) &&
			    !string.IsNullOrWhiteSpace(reservationCode))
			{
				return true;
			}

			return false;
		}

		public static async Task Logout()
		{
			await SecureStorage.SetAsync("ServerAPIToken", string.Empty);
			await SecureStorage.SetAsync("FirebaseUserEmail", string.Empty);
			await SecureStorage.SetAsync("FirebaseUserPassword", string.Empty);
			await SecureStorage.SetAsync("StripePublicToken", string.Empty);
			await SecureStorage.SetAsync("CheckinDate", string.Empty);
			await SecureStorage.SetAsync("CheckoutDate", string.Empty);
			await SecureStorage.SetAsync("ReservationCode", string.Empty);
		}

		public static async Task<bool> HasReservationExpired()
		{
			var checkoutDateString = await SecureStorage.GetAsync("CheckoutDate");
			var checkinDateString = await SecureStorage.GetAsync("CheckinDate");
			if (string.IsNullOrWhiteSpace(checkinDateString) || string.IsNullOrWhiteSpace(checkoutDateString))
				return true;

			var requestOnFutureDate = false;
			if (DateTime.TryParseExact(checkoutDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkoutDate))
			{
				var greeceTime = DroidUtils.GetCurrentLocalDateTime();
				requestOnFutureDate = greeceTime > checkoutDate.Date.AddHours(12);//Checkout is suppose to happen at 12 noon
			}

			var requestOnPastDate = false;
			if (DateTime.TryParseExact(checkinDateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkinDate))
			{
				var greeceTime = DroidUtils.GetCurrentLocalDateTime();
				requestOnPastDate = greeceTime < checkinDate.Date.AddHours(12);//Checkin is suppose to happen at 12 noon
			}

			var deniedRequest = requestOnPastDate || requestOnFutureDate;

			return deniedRequest;
		}
	}
}