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
using Microsoft.AppCenter.Crashes;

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
        }

        private void SetResizeDimensions()
        {
            var displayMetrics = new DisplayMetrics();
            this.WindowManager.DefaultDisplay.GetMetrics(displayMetrics);
            int width = displayMetrics.WidthPixels;

            UIHelper.SetLandscapeResizeDimensions(width, (int)((2.0 / 3.0) * width));
            UIHelper.SetPortraitResizeDimensions((int)((2.0 / 3.0) * width), width);
        }

        protected override void OnPostCreate(Bundle savedInstanceState)
        {
            base.OnPostCreate(savedInstanceState);
            this.progressBar = FindViewById<ProgressBar>(Resource.Id.splash_progressbar_loading);
            this.txtMessage = FindViewById<TextView>(Resource.Id.splash_txt_message);

            this.getHousesModelsTask = new GetHousesModelsTask(this);
            this.getHousesModelsTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
        }

        public void HandleModel(string housesModelJson, string Message)
        {
            if (!string.IsNullOrEmpty(housesModelJson))
            {
                try
                {
                    this.housesModelJson = housesModelJson;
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
            else if (!string.IsNullOrEmpty(Message))
            {
                this.progressBar.Visibility = ViewStates.Gone;
                this.txtMessage.Visibility = ViewStates.Visible;
                this.txtMessage.Text = Message;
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
            var mainActivityIntent = new Intent(Application.Context, typeof(MainActivity));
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
    }

    public class GetHousesModelsTask : AsyncTask
    {
        private WeakReference<SplashActivity> splashActivity;
        private string HousesModelJson;
        private string Message;

        public GetHousesModelsTask(SplashActivity activity)
        {
            this.splashActivity = new WeakReference<SplashActivity>(activity);
        }

        protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
        {
            var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
            Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync("http://ilianthoshouses.com/literals/en?type=json");

            Func<Task> getModels = async () =>
            {
                var resultsresponse = await getModelsTask;
                this.HousesModelJson = resultsresponse.Content.ReadAsStringAsync().Result;
            };

            try
            {
                getModels().Wait();
            }
            catch (Exception ex)
            {
                this.splashActivity.TryGetTarget(out var splashactivity);
                if (splashactivity != null)
                {
                    //No internet connection
                    if (ex.InnerException is Java.Net.UnknownHostException)
                    {
                        this.Message = splashactivity.GetString(Resource.String.no_internet_error);
                    }
                    //Any other error
                    else
                    {
                        this.Message = splashactivity.GetString(Resource.String.general_error);
                    }
                }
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
            this.splashActivity.TryGetTarget(out var activity);
            activity?.HandleModel(this.HousesModelJson, this.Message);
        }
    }
}