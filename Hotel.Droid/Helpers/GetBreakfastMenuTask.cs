using Android.App;
using Android.OS;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Interfaces;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Hotel.Droid.Helpers
{
	public class GetBreakfastMenuTask : AsyncTask
		{
			private WeakReference<IBreakfastMenuVersionListener> weakActivity;
			private BreakfastMenu breakfastMenuModel;
			private string message;

			public GetBreakfastMenuTask(IBreakfastMenuVersionListener activity)
			{
				this.weakActivity = new WeakReference<IBreakfastMenuVersionListener>(activity);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetMealMenuModel = async () =>
					{
						HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBreakfastMenuUrl());
						this.breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
					};

					GetMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakActivity.TryGetTarget(out IBreakfastMenuVersionListener activity);
					if (activity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = (activity as Activity)?.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = (activity as Activity)?.GetString(Resource.String.general_error);
						}
					}
				}
				finally
				{
					httpClient?.Dispose();
				}

				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakActivity.TryGetTarget(out IBreakfastMenuVersionListener activity);
				activity?.HandleBreakfstMenuModel(this.breakfastMenuModel, this.message);
			}
		}
}