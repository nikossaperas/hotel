using System;
using System.Globalization;
using Android.App;
using Android.Content.PM;
using Android.Views;
using Android.Widget;
using Framework.Common;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BaggageRequestActivity : ServicesAbstractActivity
	{
		public override string ServiceRequest { get => $"{Enums.HotelServices.Baggage}Requests"; }
		public override string ServiceTitle { get => "Baggage Request"; }
		public override string ServiceTitleText { get => "Please deliver my baggage at:"; }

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

			this.ServiceTimePicker = this.FindViewById<TimePicker>(Resource.Id.activity_baggage_request_time_picker);
			this.ServiceTimePicker.SetIs24HourView(new Java.Lang.Boolean(true));
			this.ServiceTimePicker.CurrentHour = new Java.Lang.Integer(09);
			this.ServiceTimePicker.CurrentMinute = new Java.Lang.Integer(0);
			
			this.ServiceProgressBar.Visibility = ViewStates.Gone;
			this.ServiceTitleTextView.Text = this.ServiceTitleText;

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Baggage Request";
				this.SupportActionBar.CustomView = titleBarView;
			}
		}
		
		public override void ResetControls()
		{
			if (this.AirportCheckBox != null)
				this.AirportCheckBox.Checked = true;

			if (this.HarborCheckBox != null)
				this.HarborCheckBox.Checked = false;
			
			if (this.ServiceTimePicker != null)
			{
				this.ServiceTimePicker.CurrentHour = new Java.Lang.Integer(09);
				this.ServiceTimePicker.CurrentMinute = new Java.Lang.Integer(0);
			}
		}

		public override string GetActionData()
		{
			DateTime setTime = DateTime.Now.Date.AddHours((int)this.ServiceTimePicker.CurrentHour).AddMinutes((int)this.ServiceTimePicker.CurrentMinute);
			
			string deliveryTime = setTime.ToString("HH:mm", CultureInfo.InvariantCulture);

			string deliveryAt = this.AirportCheckBox.Checked ? "Airport" : "Port";

			return $"At the {deliveryAt} on {deliveryTime}";
		}
	}
}