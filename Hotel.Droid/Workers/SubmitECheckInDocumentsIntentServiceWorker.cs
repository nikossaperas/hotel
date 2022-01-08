using Android.Content;
using AndroidX.Work;
using System;
using System.Text;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Helpers;
using Newtonsoft.Json;
using System.Net.Http;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Workers
{
	public class SubmitECheckInDocumentsIntentServiceWorker : Worker
	{
		public SubmitECheckInDocumentsIntentServiceWorker(Context context, WorkerParameters workerParameters) : base(context, workerParameters)
		{

		}

		public override Result DoWork()
		{
			bool success = false;
			try
			{
				FileCache fileCache = new FileCache();
				string termsOfServicePhotoEncodedString = fileCache.Get("ECheckInSignature");
				string identificationDocumentPhotoEncodedString = fileCache.Get("ECheckInIdentificationDocument");
				string serverAPIToken = fileCache.Get("ServerAPIToken");
				string firebaseUserToken = fileCache.Get("FirebaseUserToken");
				string reservationCode = fileCache.Get("ReservationCode");
				string appCenterInstallId = fileCache.Get("InstallationId");

				//Clear the Cache
				fileCache.Clear("ECheckInSignature");
				fileCache.Clear("ECheckInIdentificationDocument");
				fileCache.Clear("ServerAPIToken");
				fileCache.Clear("FirebaseUserToken");
				fileCache.Clear("ReservationCode");
				fileCache.Clear("InstallationId");

				using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
				{
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);
					ECheckInModel eCheckinModel = new ECheckInModel { ReservationCode = reservationCode, InstallationId = appCenterInstallId, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString = termsOfServicePhotoEncodedString };
					string jsonContent = JsonConvert.SerializeObject(eCheckinModel);
					StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

					HttpResponseMessage resposne = httpClient.PostAsync(Urls.GetPostECheckInDataUrl(), content).GetAwaiter().GetResult();

					success = resposne.IsSuccessStatusCode;
				}
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
				success = false;
			}			

			return success ? Result.InvokeSuccess() : Result.InvokeFailure();
		}
	}
}