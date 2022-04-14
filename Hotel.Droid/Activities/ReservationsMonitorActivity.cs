using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Google.Android.Material.Snackbar;
using Google.Android.Material.TextField;
using Hotel.Droid.Helpers;
using System;
using System.Globalization;

namespace Hotel.Droid.Activities
{
    [Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class ReservationsMonitorActivity : AbstractActivity
    {
        private TextInputEditText FromDateEditText;
        private TextInputEditText ToDateEditText;
        private TextInputEditText RoomNumberEditText;
        private Button SubmitButton;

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

            if (this.ParentView == null || this.FromDateEditText == null ||
                this.ToDateEditText == null || this.SubmitButton == null || this.RoomNumberEditText == null)
                return;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {

        }

        private void BindSubscriptions()
        {
            this.FromDateEditText.Click += FromDateEditText_Click;
            this.ToDateEditText.Click += ToDateEditText_Click;
            this.SubmitButton.Click += SubmitButton_Click;
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (DateTime.TryParseExact(this.FromDateEditText.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fromDateTime) &&
                DateTime.TryParseExact(this.ToDateEditText.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime toDateTime))
            {
                if (toDateTime < fromDateTime)
                {
                    UIHelper.ShowSnackBar(this, "Start Date must be before End Date", Snackbar.LengthShort);
                    return;
                }
            }
            else
            {
                UIHelper.ShowSnackBar(this, "Invalid Dates", Snackbar.LengthShort);
                return;
            }

            if(string.IsNullOrEmpty(this.RoomNumberEditText.Text))
            {
                UIHelper.ShowSnackBar(this, "Invalid Room Number", Snackbar.LengthShort);
                return;
            }

            //TODO: Make the Call to the server
        }

        private void ToDateEditText_Click(object sender, EventArgs e)
        {
            DateTime localDateTime;

            if (DateTime.TryParseExact(this.ToDateEditText.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime toDateTime))
                localDateTime = toDateTime;
            else
                localDateTime = DroidUtils.GetCurrentLocalDateTime();

            new DatePickerDialog(this, new ToDateSetListener(this), localDateTime.Year, localDateTime.Month - 1, localDateTime.Day).Show();
        }

        private void FromDateEditText_Click(object sender, EventArgs e)
        {
            DateTime localDateTime;

            if (DateTime.TryParseExact(this.FromDateEditText.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fromDateTime))
                localDateTime = fromDateTime;
            else
                localDateTime = DroidUtils.GetCurrentLocalDateTime();

            new DatePickerDialog(this, new FromDateSetListener(this), localDateTime.Year, localDateTime.Month - 1, localDateTime.Day).Show();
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
                    activity.FromDateSet($"{dayOfMonth}/{(month+1).ToString("00")}/{year}");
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