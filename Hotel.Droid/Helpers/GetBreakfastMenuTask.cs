using Android.App;
using Android.OS;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Services;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Hotel.Droid.Helpers
{
	public class GetBreakfastMenuTask : AsyncTask
		{
			private WeakReference<IBreakfastActivity> weakActivity;
			private BreakfastMenu breakfastMenuModel;
			private string message;

			public GetBreakfastMenuTask(IBreakfastActivity activity)
			{
				this.weakActivity = new WeakReference<IBreakfastActivity>(activity);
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

						ServicesProvider.Cache.Set(Enums.CacheItem.BreakfastMenu.ToString(),menuJsonString,TimeSpan.MaxValue);

						this.breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(menuJsonString);
					};

					GetMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakActivity.TryGetTarget(out IBreakfastActivity activity);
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
				this.weakActivity.TryGetTarget(out IBreakfastActivity activity);
				activity?.HandleBreakfstMenuModel(this.breakfastMenuModel, this.message);
			}
		}
}