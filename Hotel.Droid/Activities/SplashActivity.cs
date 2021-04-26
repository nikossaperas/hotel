using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Android.Util;
using Android.Views;
using Framework.Models;
using Hotel.Droid.Helpers;
using Framework.Helpers;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Framework.Common;

namespace Hotel.Droid.Activities
{
	[Activity(MainLauncher = true, Theme = "@style/MyTheme.Splash", NoHistory = true, ScreenOrientation = ScreenOrientation.Portrait)]
	public class SplashActivity : AbstractActivity
	{
		private GetHousesModelsTask getHousesModelsTask;
		private TextView txtMessage;
		private ProgressBar progressBar;
		private string housesModelJson;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			Xamarin.Essentials.Platform.Init(this, savedInstanceState);

			SetContentView(Resource.Layout.activity_splash);
			SetResizeDimensions();
			VerifyReservationFromInstallReferer();
		}

		private void VerifyReservationFromInstallReferer()
		{
			try
			{
				ServicesProvider.GooglePlayInstallReferrerService.VerifyReservationFromInstallReferrer();
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private void SetResizeDimensions()
		{
			DisplayMetrics displayMetrics = new DisplayMetrics();

			if (this.WindowManager?.DefaultDisplay != null)
			{
				this.WindowManager.DefaultDisplay.GetMetrics(displayMetrics);
				int width = displayMetrics.WidthPixels;

				UIHelper.SetLandscapeResizeDimensions(width, (int)((2.0 / 3.0) * width));
				UIHelper.SetPortraitResizeDimensions((int)((2.0 / 3.0) * width), width);
			}
			else
			{
				Crashes.TrackError(new InvalidOperationException(nameof(SplashActivity) + "Dimensions set up error"));
			}
		}

		protected override void OnPostCreate(Bundle savedInstanceState)
		{
			base.OnPostCreate(savedInstanceState);
			this.progressBar = FindViewById<ProgressBar>(Resource.Id.splash_progressbar_loading);
			this.txtMessage = FindViewById<TextView>(Resource.Id.splash_txt_message);

			this.getHousesModelsTask = new GetHousesModelsTask(this);
			this.getHousesModelsTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleModel(string jsonModel, string message)
		{
			if (!string.IsNullOrEmpty(jsonModel))
			{
				try
				{
					this.housesModelJson = jsonModel;
					Newtonsoft.Json.JsonConvert.DeserializeObject<List<House>>(this.housesModelJson);
					GoToMainActivity();
				}
				catch (Exception ex)
				{
					this.progressBar.Visibility = ViewStates.Gone;
					this.txtMessage.Visibility = ViewStates.Visible;
					this.txtMessage.Text = GetString(Resource.String.general_error_message);

					Crashes.TrackError(ex, new Dictionary<string, string>
					{ { "Houses Model Json Parse Error", "Json parser error" } });
				}
			}
			else if (!string.IsNullOrEmpty(message))
			{
				this.progressBar.Visibility = ViewStates.Gone;
				this.txtMessage.Visibility = ViewStates.Visible;
				this.txtMessage.Text = message;
			}
			else
			{
				this.progressBar.Visibility = ViewStates.Gone;
				this.txtMessage.Visibility = ViewStates.Visible;
				this.txtMessage.Text = GetString(Resource.String.general_error);
			}
		}

		public void GoToMainActivity()
		{
			Intent mainActivityIntent = new Intent(Application.Context, typeof(MainActivity));
			mainActivityIntent.PutExtra("housesModel", this.housesModelJson);
			StartActivity(mainActivityIntent);
			Finish();
		}

		protected override void OnStop()
		{
			base.OnStop();
			this.getHousesModelsTask?.Cancel(true);

			if (this.progressBar != null)
			{
				this.progressBar.Visibility = ViewStates.Gone;
			}
			if (this.txtMessage != null)
			{
				this.txtMessage.Visibility = ViewStates.Gone;
				this.txtMessage.Text = null;
			}
		}

		private class GetHousesModelsTask : AsyncTask
		{
			private WeakReference<SplashActivity> weakSplashActivity;
			private string housesModelJson;
			private string message;

			public GetHousesModelsTask(SplashActivity activity)
			{
				this.weakSplashActivity = new WeakReference<SplashActivity>(activity);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				this.housesModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.RoomsModel.ToString());
				if (!string.IsNullOrEmpty(this.housesModelJson))
				{
					return null;
				}					

				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetModels = async () =>
					{
						HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetLiteralsUrl());
						this.housesModelJson = resultsResponse.Content.ReadAsStringAsync().Result;

						if (!string.IsNullOrEmpty(this.housesModelJson))
							ServicesProvider.Cache.Set(Enums.CacheItem.RoomsModel.ToString(), this.housesModelJson, DroidUtils.GetTimespanUntilStaticContentExpiration());
					};

					GetModels().Wait();
				}
				catch (Exception ex)
				{
					this.weakSplashActivity.TryGetTarget(out SplashActivity splashActivity);
					if (splashActivity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = splashActivity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = splashActivity.GetString(Resource.String.general_error);
						}
					}
				}
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}

			protected override void OnCancelled()
			{
				base.OnCancelled();
				ExecutionCompleted();
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				ExecutionCompleted();
			}

			private void ExecutionCompleted()
			{
				this.weakSplashActivity.TryGetTarget(out SplashActivity activity);
				activity?.HandleModel(this.housesModelJson, this.message);
			}
		}
	}
}