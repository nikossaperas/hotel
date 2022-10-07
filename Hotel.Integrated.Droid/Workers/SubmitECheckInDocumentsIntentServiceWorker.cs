using Android.Content;
using AndroidX.Work;
using System.Text;
using Framework.Helpers; 
using Hotel.Integrated.Droid.Helpers;
using Newtonsoft.Json; 
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.Storage;

namespace Hotel.Integrated.Droid.Workers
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
				string localpath = Path.Combine(FileSystem.CacheDirectory, "tempfile.txt");
				var jsonECheckInSubmitString = File.ReadAllText(localpath);

				ECheckInSubmitModel eCheckInSubmitModel = JsonConvert.DeserializeObject<ECheckInSubmitModel>(jsonECheckInSubmitString);

				using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidMessageHandler()))
				{
					httpClient.DefaultRequestHeaders.Add("ServerAPIToken", eCheckInSubmitModel.ServerAPIToken);
					httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", eCheckInSubmitModel.FirebaseUserToken);					 
					
					string jsonContent = JsonConvert.SerializeObject(eCheckInSubmitModel);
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
			finally
			{
				string localpath = Path.Combine(FileSystem.CacheDirectory, "tempfile.txt");
				File.WriteAllText(localpath,String.Empty);
			}

			return success ? Result.InvokeSuccess() : Result.InvokeFailure();
		}
	}
}