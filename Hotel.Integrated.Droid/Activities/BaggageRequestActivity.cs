using System;
using System.Globalization;
using Android.App;
using Android.Content.PM;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Framework.Common;
using Framework.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BaggageRequestActivity : BasicServicesActivity
	{
		public override string ServiceType => Enums.HotelServices.Baggage.ToString();
		public override string ServiceRequestCollectionName => Utils.GetCollectionName(Enums.HotelServices.Baggage);
		public override string ServiceTitle => this.GetString(Resource.String.BaggageRequest);
		public override string ServiceTitleText => GetString(Resource.String.DeliverBaggage);

		private RadioButton AirportCheckBox { get; set; }
		private RadioButton HarborCheckBox { get; set; }
		public TimePicker ServiceTimePicker { get; set; }

		public override void InitializeServiceControls()
		{
			SetContentView(Resource.Layout.activity_baggage_request);

			this.ServiceSubmitButton = this.FindViewById<Button>(Resource.Id.activity_baggage_request_submit_button);
			this.ServiceTitleTextView = this.FindViewById<TextView>(Resource.Id.activity_baggage_request_title_textview);
			this.ServiceProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_baggage_request_submit_progress);

			this.AirportCheckBox = this.FindViewById<RadioButton>(Resource.Id.activity_baggage_request_airport_checkbox);
			this.HarborCheckBox = this.FindViewById<RadioButton>(Resource.Id.activity_baggage_request_port_checkbox);
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_baggage_request_constraintlayout);
			
			this.ServiceTimePicker = this.FindViewById<TimePicker>(Resource.Id.activity_baggage_request_time_picker);
			if (this.ServiceTimePicker != null)
			{
				this.ServiceTimePicker.SetIs24HourView(new Java.Lang.Boolean(true));
				this.ServiceTimePicker.Hour = 09;
				this.ServiceTimePicker.Minute = 0;
			}

			this.ServiceProgressBar.Visibility = ViewStates.Gone;
			this.ServiceTitleTextView.Text = this.ServiceTitleText;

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

			titleBarTextView.Text = this.GetString(Resource.String.BaggageRequest);
			this.SupportActionBar.CustomView = titleBarView;
		}

		public override void ResetControls()
		{
			if (this.AirportCheckBox != null)
				this.AirportCheckBox.Checked = true;

			if (this.HarborCheckBox != null)
				this.HarborCheckBox.Checked = false;

			if (this.ServiceTimePicker != null)
			{
				this.ServiceTimePicker.Hour = 9;
				this.ServiceTimePicker.Minute = 0;
			}
		}

		public override string GetActionData()
		{
			DateTime setTime = DateTime.Now.Date.AddHours(this.ServiceTimePicker.Hour).AddMinutes(this.ServiceTimePicker.Minute);

			string deliveryTime = setTime.ToString("HH:mm", CultureInfo.InvariantCulture);

			string deliveryAt = this.AirportCheckBox.Checked ? "Airport" : "Port";

			return $"At the {deliveryAt} on {deliveryTime}";
		}
	}
}