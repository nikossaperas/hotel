using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Google.Android.Material.Snackbar;
using Google.Android.Material.TextField;
using Hotel.Integrated.Droid.Helpers;
using System;
using System.Globalization;
using Framework.Helpers;
using System.Threading.Tasks;
using Framework.Models;
using Xamarin.Essentials;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class ReservationsMonitorActivity : AbstractActivity
    {
        private TextInputEditText FromDateEditText;
        private TextInputEditText ToDateEditText;
        private TextInputEditText RoomNumberEditText;
        private TextInputEditText EmailEditText;
        private Button SubmitButton;
        private ProgressBar SubmitProgressBar;
        private ClickRegulator ReservationsMonitorClickRegulator;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_reservations_monitor);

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

            titleBarTextView.Text = "Pass";
            this.SupportActionBar.CustomView = titleBarView;
        }


        public void Init()
        {
            this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_reservations_monitor_constraint_layout);
            this.FromDateEditText = FindViewById<TextInputEditText>(Resource.Id.reservations_monitor_fromdate_text_edit_text);
            this.ToDateEditText = FindViewById<TextInputEditText>(Resource.Id.reservations_monitor_todate_text_edit_text);
            this.SubmitButton = FindViewById<Button>(Resource.Id.reservations_monitor_submit_btn);
            this.RoomNumberEditText = FindViewById<TextInputEditText>(Resource.Id.reservations_monitor_room_number_text_edit_text);
            this.EmailEditText = FindViewById<TextInputEditText>(Resource.Id.reservations_monitor_email_text_edit_text);
            this.SubmitProgressBar = FindViewById<ProgressBar>(Resource.Id.reservations_monitor_submit_progressbar);

            if (this.ParentView == null || this.FromDateEditText == null ||
                this.ToDateEditText == null || this.SubmitButton == null ||
                this.RoomNumberEditText == null || this.EmailEditText == null ||
                this.SubmitProgressBar == null)
                return;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {

        }

        private void BindSubscriptions()
        {
            this.ReservationsMonitorClickRegulator = new ClickRegulator();

            this.FromDateEditText.Click += FromDateEditText_Click;
            this.ToDateEditText.Click += ToDateEditText_Click;
            this.SubmitButton.Click += SubmitButton_Click;
        }

        private async void SubmitButton_Click(object sender, EventArgs e)
        {
            if (this.ReservationsMonitorClickRegulator.GetAndSet(nameof(ReservationsMonitorActivity)))
                return;

            if (string.IsNullOrEmpty(this.FromDateEditText.Text) || string.IsNullOrEmpty(this.ToDateEditText.Text))
            {
                UIHelper.ShowSnackBar(this, "Start Date and End Date are required", Snackbar.LengthShort);
                this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
                return;
            }

            if (string.IsNullOrEmpty(this.RoomNumberEditText.Text))
            {
                UIHelper.ShowSnackBar(this, "Room number is required", Snackbar.LengthShort);
                this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
                return;
            }

            if (!string.IsNullOrEmpty(this.EmailEditText.Text) && !Utils.IsValidEmail(this.EmailEditText.Text))
            {
                UIHelper.ShowSnackBar(this, "Invalid Email", Snackbar.LengthShort);
                this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
                return;
            }

            if (DateTime.TryParseExact(this.FromDateEditText.Text, Utils.DateFormatString, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fromDateTime) &&
                DateTime.TryParseExact(this.ToDateEditText.Text, Utils.DateFormatString, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime toDateTime))
            {
                if (toDateTime < fromDateTime)
                {
                    UIHelper.ShowSnackBar(this, "Start Date must be before End Date", Snackbar.LengthShort);
                    this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
                    return;
                }
            }
            else
            {
                UIHelper.ShowSnackBar(this, "Invalid Dates", Snackbar.LengthShort);
                this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
                return;
            }
                      
            this.SubmitProgressBar.Visibility = ViewStates.Visible;

            string roomNumber = this.RoomNumberEditText.Text;
            string email = this.EmailEditText.Text;

            await Task.Run(async () =>
            {
                string message = await CreateReservation(new CreateReservationRequest { CheckInDate = fromDateTime, CheckOutDate = toDateTime, RoomNumber = roomNumber, EMail = email });

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    this.HideKeyboard();

                    UIHelper.ShowSnackBar(this, message ?? "Pass created!", Snackbar.LengthShort);

                    this.FromDateEditText.Text = string.Empty;
                    this.ToDateEditText.Text = string.Empty;
                    this.RoomNumberEditText.Text = string.Empty;
                    this.EmailEditText.Text = string.Empty;

                    this.SubmitProgressBar.Visibility = ViewStates.Gone;
                });
            });

            this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
        }

        private async Task<string> CreateReservation(CreateReservationRequest createReservationRequest)
        {
            string message = null;

            var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
            try
            {
                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                string jsonContent = JsonConvert.SerializeObject(createReservationRequest);
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage result = await httpClient.PostAsync(Urls.GetCreateReservationUrl(), content);

                if (!result.IsSuccessStatusCode)
                    throw new Exception();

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

            return message;
        }

        private void ToDateEditText_Click(object sender, EventArgs e)
        {
            if (this.ReservationsMonitorClickRegulator.GetAndSet(nameof(ReservationsMonitorActivity)))
                return;

            DateTime localDateTime;

            if (DateTime.TryParseExact(this.ToDateEditText.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime toDateTime))
                localDateTime = toDateTime;
            else
                localDateTime = DroidUtils.GetCurrentLocalDateTime();

            new DatePickerDialog(this, new ToDateSetListener(this), localDateTime.Year, localDateTime.Month - 1, localDateTime.Day).Show();

            this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
        }

        private void FromDateEditText_Click(object sender, EventArgs e)
        {
            if (this.ReservationsMonitorClickRegulator.GetAndSet(nameof(ReservationsMonitorActivity)))
                return;

            DateTime localDateTime;

            if (DateTime.TryParseExact(this.FromDateEditText.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fromDateTime))
                localDateTime = fromDateTime;
            else
                localDateTime = DroidUtils.GetCurrentLocalDateTime();

            new DatePickerDialog(this, new FromDateSetListener(this), localDateTime.Year, localDateTime.Month - 1, localDateTime.Day).Show();

            this.ReservationsMonitorClickRegulator.Reset(nameof(ReservationsMonitorActivity));
        }

        public void FromDateSet(string fromDate)
        {
            this.FromDateEditText.Text = fromDate;
        }

        public void ToDateSet(string toDate)
        {
            this.ToDateEditText.Text = toDate;
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        public void DisposeSubscriptions()
        {
            this.ReservationsMonitorClickRegulator?.Dispose();
            this.ReservationsMonitorClickRegulator = null;

            this.FromDateEditText.Click -= FromDateEditText_Click;
            this.ToDateEditText.Click -= ToDateEditText_Click;
            this.SubmitButton.Click -= SubmitButton_Click;
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private class FromDateSetListener : Java.Lang.Object, DatePickerDialog.IOnDateSetListener
        {
            private WeakReference<ReservationsMonitorActivity> weakActivity;

            public FromDateSetListener(ReservationsMonitorActivity activity)
            {
                this.weakActivity = new WeakReference<ReservationsMonitorActivity>(activity);
            }

            void DatePickerDialog.IOnDateSetListener.OnDateSet(DatePicker view, int year, int month, int dayOfMonth)
            {
                if (this.weakActivity.TryGetTarget(out ReservationsMonitorActivity activity))
                    activity.FromDateSet($"{dayOfMonth}/{(month + 1).ToString("00")}/{year}");
            }
        }

        private class ToDateSetListener : Java.Lang.Object, DatePickerDialog.IOnDateSetListener
        {
            private WeakReference<ReservationsMonitorActivity> weakActivity;

            public ToDateSetListener(ReservationsMonitorActivity activity)
            {
                this.weakActivity = new WeakReference<ReservationsMonitorActivity>(activity);
            }

            void DatePickerDialog.IOnDateSetListener.OnDateSet(DatePicker view, int year, int month, int dayOfMonth)
            {
                if (this.weakActivity.TryGetTarget(out ReservationsMonitorActivity activity))
                    activity.ToDateSet($"{dayOfMonth}/{(month + 1).ToString("00")}/{year}");
            }
        }
    }
}