using Framework.Helpers;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace Hotel.Droid.Services
{
	public class ECheckInService : IECheckInService
	{
		public bool IsECheckinServiceCompleted()
		{
			string isECheckinServiceCompleted = SecureStorage.GetAsync("ECheckInCopmleted").GetAwaiter().GetResult();
			if (string.IsNullOrEmpty(isECheckinServiceCompleted))
				return false;

			return bool.Parse(isECheckinServiceCompleted);
		}

		//TODO:Call this method on Log out!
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

		public void CompleteECheckIn()
		{
			SecureStorage.SetAsync("ECheckInCopmleted", bool.TrueString).GetAwaiter().GetResult();
		}

		public void CompleteECheckInUplaod()
		{
			SecureStorage.SetAsync("ECheckInUploadCopmleted", bool.TrueString).GetAwaiter().GetResult();
		}

		public void ResetECheckInUplaod()
		{
			SecureStorage.SetAsync("ECheckInUploadCopmleted", bool.FalseString).GetAwaiter().GetResult();
		}

		public void CheckECheckInSubmition()
		{
			_ = Task.Run(async () =>
			{
				HotelHttpClient httpClient = null;
				try
				{
					if (IsECheckinServiceCompleted())
						return;

					string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
					string reservationCode = (await SecureStorage.GetAsync("ReservationCode"))?.ToString();

					if (string.IsNullOrEmpty(serverApiToken) || string.IsNullOrEmpty(reservationCode))
						return;

					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

					HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetHasCustomerECheckedInUrl(reservationCode));

					if (resultsResponse.IsSuccessStatusCode)
					{
						string resultString = await resultsResponse.Content.ReadAsStringAsync();
						if (string.Equals(resultString, Boolean.TrueString, StringComparison.OrdinalIgnoreCase))
						{
							CompleteECheckIn();
						}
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
			});
		}
	}
}