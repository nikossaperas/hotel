using System.Net.Http;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Framework.Helpers;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;
using System;
using Google.Android.Material.Snackbar;
using System.Threading.Tasks;

namespace Hotel.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

    public class ACOnDemandActivity : AbstractActivity
    {
        private ConstraintLayout powerOnConstraint;
        private ConstraintLayout powerOffConstraint;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_ac_on_demand);

            if (this.SupportActionBar == null) return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            Android.Views.View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

            if (titleBarView == null || titleBarTextView == null)
                return;

            titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, "Smart Room Air Condition");
            this.SupportActionBar.CustomView = titleBarView;
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        private void Init()
        {
            this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_ac_ondemand_constraint_layout);
            this.powerOnConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.ac_on_demand_poweron_constraint);
            this.powerOffConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.ac_on_demand_poweroff_constraint);

            if (this.ParentView == null || powerOnConstraint == null || powerOffConstraint == null)
                return;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {

        }

        private void BindSubscriptions()
        {
            powerOnConstraint.Click += PowerOnConstraint_Click;
            powerOffConstraint.Click += PowerOffConstraint_Click;
        }

        private async void PowerOffConstraint_Click(object sender, System.EventArgs e)
        {
            await Task.Run(action: async () => {

                HotelHttpClient httpClient = null;
                try
                {
                    httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                    httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                    HttpResponseMessage turinACOff = await httpClient.GetAsync(Urls.GetSmartRoomTurnACOffUrl("23"));

                    if (turinACOff.IsSuccessStatusCode)
                    {
                        await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            var messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Powered Off", Snackbar.LengthShort);
                            messageSnackBar.Show();
                        });
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
                finally
                {
                    httpClient?.Dispose();
                }
            });
        }

        private async void PowerOnConstraint_Click(object sender, System.EventArgs e)
        {
            await Task.Run(action: async () => {

                HotelHttpClient httpClient = null;
                try
                {
                    httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                    string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                    httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                    HttpResponseMessage turinACOn = await httpClient.GetAsync(Urls.GetSmartRoomTurnACOnUrl("23", "23", "low"));

                    if (turinACOn.IsSuccessStatusCode)
                    {
                        await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            var messageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Powered On", Snackbar.LengthShort);
                            messageSnackBar.Show();
                        });
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
                finally
                {
                    httpClient?.Dispose();
                }

            });
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private void DisposeSubscriptions()
        {
            powerOnConstraint.Click -= PowerOnConstraint_Click;
            powerOffConstraint.Click -= PowerOffConstraint_Click;
        }
    }
}