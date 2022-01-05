using Android.App;
using Android.Content;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace Hotel.Droid.Services
{
	[Service]
	public class SubmitECheckInDocumentsIntentService : IntentService
	{
		public SubmitECheckInDocumentsIntentService() : base(nameof(SubmitECheckInDocumentsIntentService))
		{

		}

		protected override void OnHandleIntent(Intent intent)
		{
			_ = Task.Run(async () =>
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

						ECheckInModel eCheckinModel = new ECheckInModel { ReservationCode = reservationCode, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString = termsOfServicePhotoEncodedString };

						string jsonContent = JsonConvert.SerializeObject(eCheckinModel);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						await httpClient.PostAsync(Urls.GetPostECheckInDataUrl(), content);

							//HttpResponseMessage result =
							//try
							//{
							//	if (result.IsSuccessStatusCode)
							//		ServicesProvider.ECheckInService.CompleteECheckIn();
							//}
							//catch (Exception)
							//{
							//	//Crashes.TrackError(ex);
							//}											 
						}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}
	}
}