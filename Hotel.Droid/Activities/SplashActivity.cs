using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Android.Views;
using Hotel.Droid.Helpers;
using Framework.Helpers;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Framework.Common;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
    [Activity(MainLauncher = true, Theme = "@style/MyTheme.Splash", NoHistory = true, ScreenOrientation = ScreenOrientation.Portrait)]
    public class SplashActivity : AbstractActivity
    {
        private TextView txtMessage;
        private ProgressBar progressBar;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_splash);
            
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

        protected override void OnPostCreate(Bundle savedInstanceState)
        {
            base.OnPostCreate(savedInstanceState);
            this.progressBar = FindViewById<ProgressBar>(Resource.Id.splash_progressbar_loading);
            this.txtMessage = FindViewById<TextView>(Resource.Id.splash_txt_message);

            InitFlow();
        }

        public override void RegainedInternetAccessAction()
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            this.txtMessage.Text = string.Empty;
            this.progressBar.Visibility = ViewStates.Visible;

            InitFlow();
        }

        public void HandleModel(string jsonModel, string message, bool isPartner)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if (!string.IsNullOrEmpty(jsonModel))
            {
                try
                {
                    GoToMainActivity(isPartner);
                }
                catch (Exception ex)
                {
                    this.progressBar.Visibility = ViewStates.Gone;
                    this.txtMessage.Visibility = ViewStates.Visible;
                    this.txtMessage.Text = GetString(Resource.String.general_error_message);

                    Crashes.TrackError(ex, new Dictionary<string, string>
                    { { "Hotel Confgiuration Json Parse Error", "Json parser error" } });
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

        public void GoToMainActivity(bool isPartner)
        {
            Intent mainActivityIntent = new Intent(Application.Context, typeof(MainActivity));
            mainActivityIntent.PutExtra("isPartner", isPartner);
            StartActivity(mainActivityIntent);
            Finish();
        }

        protected override void OnStop()
        {
            base.OnStop();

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

        private void InitFlow()
        {
            Task.Run(async () =>
            {
                string hotelConfigurationModelJson = null;
                string message = null;
                bool isPartner = false;
                HotelHttpClient httpClient = null;

                try
                {
                    httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
                    HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetHotelConfiguration());
                    hotelConfigurationModelJson = resultsResponse.Content.ReadAsStringAsync().Result;

                    if (!string.IsNullOrEmpty(hotelConfigurationModelJson))
                        ServicesProvider.Cache.Set(Enums.CacheItem.HotelConfiguration.ToString(), hotelConfigurationModelJson, TimeSpan.FromDays(365));

                    string isPartnerString = await SecureStorage.GetAsync("isPartner");

                    if (!string.IsNullOrEmpty(isPartnerString) && bool.Parse(isPartnerString))
                        isPartner = true;
                    else
                    {
                        isPartner = false;
                        await CheckECheckInSubmition();
                    }
                }
                catch (Exception ex)
                {
                    //No internet connection
                    if (ex.InnerException is Java.Net.UnknownHostException)
                    {
                        message = this.GetString(Resource.String.no_internet_error);
                    }
                    //Any other error
                    else
                    {
                        message = this.GetString(Resource.String.general_error);
                    }
                }
                finally
                {
                    httpClient?.Dispose();
                }

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    HandleModel(hotelConfigurationModelJson, message, isPartner);
                });
            });
        }

        private async Task CheckECheckInSubmition()
        {
            try
            {
                await ServicesProvider.ECheckInService.CheckECheckInSubmition();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}