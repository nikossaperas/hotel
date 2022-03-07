using Android.App;
using Android.OS;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Hotel.Droid.Helpers
{
	public class GetBreakfastMenuTask : AsyncTask
	{
		private WeakReference<IBreakfastHandler> weakBreakfastHandler;
		private BreakfastMenu breakfastMenuModel;
		private string message;

		public GetBreakfastMenuTask(IBreakfastHandler breakfastHandler)
		{
			this.weakBreakfastHandler = new WeakReference<IBreakfastHandler>(breakfastHandler);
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

					string menuJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

					ServicesProvider.Cache.Set(Enums.CacheItem.BreakfastMenu.ToString(), menuJsonString, TimeSpan.FromDays(360));

					this.breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(menuJsonString);
				};

				GetMealMenuModel().Wait();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);

				//No internet connection
				if (ex.InnerException is Java.Net.UnknownHostException)
				{
					this.message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.no_internet_error);
				}
				//Any other error
				else
				{
					this.message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.general_error);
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
			this.weakBreakfastHandler.TryGetTarget(out IBreakfastHandler breakfastHandler);
			breakfastHandler?.HandleBreakfastMenuModel(this.breakfastMenuModel, this.message);
		}
	}
}