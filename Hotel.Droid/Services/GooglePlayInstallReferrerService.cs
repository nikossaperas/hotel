using Android.Content;
using System;
using System.Net.Http;
using Com.Android.Installreferrer.Api;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using System.Threading.Tasks;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Analytics;

namespace Hotel.Droid.Services
{
	public class GooglePlayInstallReferrerService : IGooglePlayInstallReferrerService
	{
		private InstallReferrerClient ReferrerClient { get; set; }
		public GooglePlayInstallReferrerService(Context context)
		{
			try
			{
				this.ReferrerClient = InstallReferrerClient.NewBuilder(context).Build();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void VerifyReservationFromInstallReferrerParameter()
		{
			try
			{
				Analytics.TrackEvent("VerifyReservationFromInstallReferrerParameter...");
				
				Task.Run(async () =>
				{
					bool validReservation = await ServicesProvider.Account.ValidReservation();
					if (!validReservation)
					{
						Analytics.TrackEvent("VerifyReservationFromInstallReferrerParameter StartConnection...");

						ReferrerClient?.StartConnection(new ReferrerListener(this.ReferrerClient));
					}
				});
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void EndConnection()
		{
			try
			{
				this.ReferrerClient?.EndConnection();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private class ReferrerListener : Java.Lang.Object, IInstallReferrerStateListener
		{
			private WeakReference<InstallReferrerClient> WeakReferrerClient { get; set; }

			public ReferrerListener(InstallReferrerClient referrerClient)
			{
				this.WeakReferrerClient = new WeakReference<InstallReferrerClient>(referrerClient);
			}

			public void OnInstallReferrerServiceDisconnected()
			{

			}

			public void OnInstallReferrerSetupFinished(int responseCode)
			{
				switch (responseCode)
				{
					case InstallReferrerClient.InstallReferrerResponse.Ok:
						// Connection established.
						Analytics.TrackEvent("VerifyReservationFromInstallReferrerParameter Connection Established...");
						GetReferrerAndApply();
						break;
					case InstallReferrerClient.InstallReferrerResponse.FeatureNotSupported:
						// API not available on the current Play Store app.
						break;
					case InstallReferrerClient.InstallReferrerResponse.ServiceUnavailable:
						// Connection couldn't be established.
						break;
				}
			}

			private void GetReferrerAndApply()
			{
				try
				{
					if (this.WeakReferrerClient.TryGetTarget(out InstallReferrerClient referrerClient))
					{
						ReferrerDetails response = referrerClient.InstallReferrer;
						string referrerUrl = response.InstallReferrer;
						if (!string.IsNullOrEmpty(referrerUrl))
						{
							Analytics.TrackEvent("VerifyReservationFromInstallReferrerParameter GetReferrerAndApply...Referrer Url:"+referrerUrl);

							string reservationCode = null;
							DroidUtils.GetQueryStringDictionaryFromURL(referrerUrl)?.TryGetValue("uniqueId", out reservationCode);
							if (!string.IsNullOrEmpty(reservationCode))
							{
								VerifyReservationFromInstallReferrer(reservationCode);
							}
						}
					}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
				finally
				{
					ServicesProvider.GooglePlayInstallReferrerService.EndConnection();
				}
			}

			private void VerifyReservationFromInstallReferrer(string reservationCode)
			{
				try
				{
					Task.Run(() =>
					{
						Func<Task> ValidReservationCode = async () =>
						{

							HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
							Task<HttpResponseMessage> getValidReservationCode = httpClient.GetAsync(Urls.GetVerifyReservationUrl(reservationCode, HotelApplication.Instance.InstallationId));

							HttpResponseMessage resultsResponse = await getValidReservationCode;
							
							if(!resultsResponse.IsSuccessStatusCode)
								return;

							string jsonResponse = await resultsResponse.Content.ReadAsStringAsync();
							if (!string.IsNullOrEmpty(jsonResponse))
							{
								Authorization authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonResponse);
								await SecureStorage.SetAsync("ServerAPIToken", authorizationModel.ServerAPIToken);
								await SecureStorage.SetAsync("FirebaseUserEmail", authorizationModel.FirebaseUserEmail);
								await SecureStorage.SetAsync("FirebaseUserPassword", authorizationModel.FirebaseUserPassword);
								await SecureStorage.SetAsync("StripePublicToken", authorizationModel.StripePublicToken);
								await SecureStorage.SetAsync("CheckinDate", authorizationModel.CheckinDate);
								await SecureStorage.SetAsync("CheckoutDate", authorizationModel.CheckoutDate);
								await SecureStorage.SetAsync("ReservationCode", reservationCode);
								await SecureStorage.SetAsync("Email", authorizationModel.Email);
								await SecureStorage.SetAsync("RoomNumber", authorizationModel.RoomNumber);

								await ServicesProvider.FirebaseClient.Authorize();

								await SecureStorage.SetAsync("Role", string.Empty);
								await SecureStorage.SetAsync("isPartner", false.ToString());
							}
						};

						ValidReservationCode().Wait();

					});
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			}
		}
	}
}