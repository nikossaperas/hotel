using Android.Content;
using AndroidX.Work;
using System;
using System.Text;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Helpers;
using Newtonsoft.Json;
using System.Net.Http;
using Xamarin.Essentials;
using Hotel.Droid.Services;
using System.Threading.Tasks;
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

			Task.Run(async () =>
			{
				try
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

						string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();

						var termsOfServicePhotoByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
						string termsOfServicePhotoEncodedString = Convert.ToBase64String(termsOfServicePhotoByteArray);
						ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInSignature");

						var identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];
						string identificationDocumentPhotoEncodedString = Convert.ToBase64String(identificationDocumentByteArray);
						ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInIdentificationDocument");

						string appCenterInstallId = HotelApplication.Instance.InstallationId;

						ECheckInModel eCheckinModel = new ECheckInModel { ReservationCode = reservationCode, InstallationId = appCenterInstallId, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString = termsOfServicePhotoEncodedString };

						string jsonContent = JsonConvert.SerializeObject(eCheckinModel);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						await httpClient.PostAsync(Urls.GetPostECheckInDataUrl(), content);

						success = true;
					}
				}
				catch (Exception ex)
				{		
					Crashes.TrackError(ex);
					success = false;
				}

			}).GetAwaiter().GetResult();

			return success ? Result.InvokeSuccess() : Result.InvokeFailure();
		}
	}
}