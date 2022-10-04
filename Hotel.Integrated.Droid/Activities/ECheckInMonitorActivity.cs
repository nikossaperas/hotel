using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.ConstraintLayout.Widget;
using Framework.Helpers;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;
using System.Threading;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class ECheckInMonitorActivity : AbstractActivity
    {
        private AppCompatEditText RoomNumberEditText;
        private Button CheckButton;
        private ProgressBar CheckReservationsProgressBar;
        private ClickRegulator CheckClickRegulator;
        private RadioGroup MatchingReservationsRadioGroup;
        private ProgressBar CheckECheckInDocumentsForReservationExistProgressBar;
        private CancellationTokenSource CheckECheckinDocumentsForReservationExistCTS;
        private CancellationTokenSource CheckReservationsForRoomNumberCTS;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_echekcin_monitor);

            if (this.SupportActionBar == null)
                return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            this.SupportActionBar.SetDisplayShowCustomEnabled(true);
            this.SupportActionBar.SetDisplayShowTitleEnabled(false);

            View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

            if (titleBarView == null || titleBarTextView == null)
                return;

            titleBarTextView.Text = "ECheckIn Monitor";
            this.SupportActionBar.CustomView = titleBarView;
        }

        public void Init()
        {
            this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_echeckin_monitor_constraint_layout);
            this.RoomNumberEditText = this.FindViewById<AppCompatEditText>(Resource.Id.edit_text_echeckin_monitor_room_number);
            this.CheckButton = this.FindViewById<Button>(Resource.Id.btn_echeckin_monitor_check_reservations);
            this.CheckReservationsProgressBar = this.FindViewById<ProgressBar>(Resource.Id.echeckin_monitor_check_reservations_progress);
            this.MatchingReservationsRadioGroup = this.FindViewById<RadioGroup>(Resource.Id.echeckin_monitor_matching_reservations_radio_group);
            this.CheckECheckInDocumentsForReservationExistProgressBar = this.FindViewById<ProgressBar>(Resource.Id.echeckin_monitor_check_echekin_documents_exist_progress);

            if (this.ParentView == null || this.RoomNumberEditText == null
                || this.CheckButton == null || this.CheckReservationsProgressBar == null
                || this.MatchingReservationsRadioGroup == null || this.CheckECheckInDocumentsForReservationExistProgressBar == null)
                return;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            this.RoomNumberEditText.Text = String.Empty;
            ResetServicesResults();
        }

        private void BindSubscriptions()
        {
            this.CheckClickRegulator = new ClickRegulator();
            this.CheckButton.Click += CheckButton_Click;

            this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(null);
            this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(new MatchingReservationCheckChangedListener(this));
        }

        private async void CheckButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.RoomNumberEditText.Text))
                return;

            if (this.CheckClickRegulator.GetAndSet(nameof(CheckButton_Click)))
                return;

            ResetServicesResults();

            this.CheckReservationsProgressBar.Visibility = ViewStates.Visible;

            await Task.Run(async () =>
            {
                this.CheckReservationsForRoomNumberCTS = new CancellationTokenSource();
                Tuple<List<Reservation>, string> result = await CheckAllReservationsForRoomNumber(this.RoomNumberEditText.Text, this.CheckReservationsForRoomNumberCTS);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleCheckAllReservationsForRoomNumber(result.Item1, result.Item2);
                });
            });
        }

        private void ResetServicesResults()
        {
            ResetCheckOperations();
            ResetCheckECheckinDocumentsExistOperations();
        }

        private void ResetCheckECheckinDocumentsExistOperations()
        {
            this.CheckECheckinDocumentsForReservationExistCTS?.Cancel();
        }

        private void ResetCheckOperations()
        {
            //Cancel any Check Operation
            this.CheckReservationsForRoomNumberCTS?.Cancel();
            this.CheckReservationsProgressBar.Visibility = ViewStates.Gone;

            //Empty the RadioGroup
            this.MatchingReservationsRadioGroup.RemoveAllViews();
        }

        public void DisposeSubscriptions()
        {
            this.CheckClickRegulator?.Dispose();
            this.CheckClickRegulator = null;
            this.MatchingReservationsRadioGroup.SetOnCheckedChangeListener(null);

            this.CheckECheckinDocumentsForReservationExistCTS = null;
            this.CheckReservationsForRoomNumberCTS = null;

            this.CheckButton.Click -= CheckButton_Click;
        }

        public void HandleCheckAllReservationsForRoomNumber(List<Reservation> reservations, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            this.CheckClickRegulator.Reset(nameof(CheckButton_Click));
            this.CheckReservationsProgressBar.Visibility = ViewStates.Gone;

            if (reservations != null && message == null)
            {
                if (reservations.Any())
                {
                    SetMatchingReservations(reservations);

                    UIHelper.ShowSnackBar(this, "Please Select Reservation", Snackbar.LengthShort);
                }
                else
                {
                    UIHelper.ShowSnackBar(this, "No Reservations Found", Snackbar.LengthShort);
                }
            }
            else
            {
                UIHelper.ShowSnackBar(this, GetString(Resource.String.general_error_message), Snackbar.LengthShort);
            }
        }

        private void SetMatchingReservations(List<Reservation> reservations)
        {
            if (reservations.Any())
            {
                //Hide the Keyboard
                this.HideKeyboard();
            }

            //https://stackoverflow.com/questions/19929295/creating-radiogroup-programmatically
            foreach (Reservation reservation in reservations)
            {
                var radioButton = new RadioButton(this.MatchingReservationsRadioGroup.Context);
                radioButton.Text = $"{reservation.EMail ?? reservation.ReservationCode} \n CheckIn:{reservation.CheckInDate.ToString("dd/MM/yyyy")} CheckOut: {reservation.CheckOutDate.ToString("dd/MM/yyyy")}";
                radioButton.Id = View.GenerateViewId();
                radioButton.Tag = reservation.ReservationCode;
                this.MatchingReservationsRadioGroup.AddView(radioButton);
            }
        }

        public void HandleMatchingReservationCheckChanged(int checkedRadioButtonId)
        {
            RadioButton radioBtn = this.FindViewById<RadioButton>(checkedRadioButtonId);
            string reservationCode = radioBtn.Tag.ToString();
            string roomNumber = this.RoomNumberEditText.Text;
            GetEChekinDocumentsForReservation(reservationCode, roomNumber);
        }

        public void HandleCheckECheckinDocumentsExist(string reservationCode, string roomNumber, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            this.CheckECheckInDocumentsForReservationExistProgressBar.Visibility = ViewStates.Gone;

            if (!string.IsNullOrEmpty(message))
            {
                UIHelper.ShowSnackBar(this, message, Snackbar.LengthShort);
            }
            else
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {

                    await RequestPermissions();

                    var storageReadStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
                    var storageWritestatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();

                    if (storageReadStatus != PermissionStatus.Granted || storageWritestatus != PermissionStatus.Granted)
                    {
                        UIHelper.ShowSnackBar(this, "Permissions required to download ECheckIn Documents", Snackbar.LengthShort);
                    }
                    else
                    {
                        UIHelper.ShowSnackBar(this, "Downloading ECheckin Documents..", Snackbar.LengthShort);

                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                //https://doumer.me/xamarin-android-download-manager-advanced-guide/
                                await DownloadECheckInDocuments(reservationCode, roomNumber);
                            }
                            catch (Exception ex)
                            {
                                Crashes.TrackError(ex);
                                MainThread.BeginInvokeOnMainThread(() =>
                                {
                                    UIHelper.ShowSnackBar(this, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
                                });
                            }
                        });
                    }
                });
            }
        }

        private async Task DownloadECheckInDocuments(string reservationCode, string roomNumber)
        {
            string downloadUrl = Urls.GetEcheckInDocumentsUrl(reservationCode);

            var source = Android.Net.Uri.Parse(downloadUrl);
            var manager = DownloadManager.FromContext(Application.Context);
            var request = new DownloadManager.Request(source);

            string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
            request.AddRequestHeader("ServerAPIToken", serverApiToken);

            string partnerToken = await SecureStorage.GetAsync("PartnerToken");
            request.AddRequestHeader("PartnerToken", partnerToken);
            request.SetNotificationVisibility(DownloadVisibility.VisibleNotifyCompleted);
            var fileName = $"Room {roomNumber} EcheckIn Documents.zip";
            request.SetDestinationInExternalPublicDir(Android.OS.Environment.DirectoryDownloads, fileName);
            request.SetTitle($"Room {roomNumber} EcheckIn Documents");
            request.SetDescription("Echeck In Documents");
            long downloadId = manager.Enqueue(request);
        }

        private void GetEChekinDocumentsForReservation(string reservationCode, string roomNumber)
        {
            //Clear any previous Results
            ResetCheckECheckinDocumentsExistOperations();

            //Show the Getting Documents Reservation loader
            this.CheckECheckInDocumentsForReservationExistProgressBar.Visibility = ViewStates.Visible;

            Task.Run(async () =>
            {
                this.CheckECheckinDocumentsForReservationExistCTS = new CancellationTokenSource();
                Tuple<string, string, string> result = await CheckECheckinDocumentsExist(reservationCode, roomNumber, this.CheckECheckinDocumentsForReservationExistCTS);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleCheckECheckinDocumentsExist(result.Item1, result.Item2, result.Item3);
                });
            });
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private async Task RequestPermissions()
        {
            var storageReadStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
            var storageWritestatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();

            if (storageReadStatus != PermissionStatus.Granted)
            {
                await Permissions.RequestAsync<Permissions.StorageWrite>();
            }
            if (storageWritestatus != PermissionStatus.Granted)
            {
                await Permissions.RequestAsync<Permissions.StorageRead>();
            }
        }

        private class MatchingReservationCheckChangedListener : Java.Lang.Object, RadioGroup.IOnCheckedChangeListener
        {
            private WeakReference<ECheckInMonitorActivity> weakActivity;

            public MatchingReservationCheckChangedListener(ECheckInMonitorActivity echeckInMonitorActivity)
            {
                this.weakActivity = new WeakReference<ECheckInMonitorActivity>(echeckInMonitorActivity);
            }

            public void OnCheckedChanged(RadioGroup group, int checkedId)
            {
                this.weakActivity.TryGetTarget(out ECheckInMonitorActivity activity);
                activity?.HandleMatchingReservationCheckChanged(checkedId);
            }
        }

        private async Task<Tuple<List<Reservation>, string>> CheckAllReservationsForRoomNumber(string roomNumber, CancellationTokenSource cts)
        {
            List<Reservation> reservations = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetAllReservationsForRoomNumberUrl(roomNumber), cts.Token);
                reservations = JsonConvert.DeserializeObject<List<Reservation>>(resultsResponse.Content.ReadAsStringAsync().Result, new JsonSerializerSettings { DateFormatString = "dd/MM/yyyy" });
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
            return new Tuple<List<Reservation>, string>(reservations, message);
        }

        private async Task<Tuple<string, string, string>> CheckECheckinDocumentsExist(string reservationCode, string roomNumber, CancellationTokenSource cts)
        {
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                //Check if there are CheckinDocument for that reservation
                HttpResponseMessage resultsResponse = await httpClient.GetAsync(Urls.GetHasCustomerECheckedInUrl(reservationCode), cts.Token);

                if (resultsResponse.IsSuccessStatusCode)
                {
                    string resultString = await resultsResponse.Content.ReadAsStringAsync();
                    if (!string.Equals(resultString, Boolean.TrueString, StringComparison.OrdinalIgnoreCase))
                    {
                        message = "No documents found for the selected Reservation";
                    }
                }
                else
                {
                    throw new Exception();
                }
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                else if (ex is TaskCanceledException || ex.InnerException is TaskCanceledException)
                {
                    message = "Operation Cancelled";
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

            return new Tuple<string, string, string>(reservationCode, roomNumber, message);

        }
    }
}