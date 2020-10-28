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
	public class DoNotDisturbActivity : ServicesAbstractActivity
	{
		public override string ServiceRequest { get => $"{Enums.RoomServices.DoNotDisturb}Requests"; }
		public override string ServiceTitle { get => "Do not Disturb"; }
		public override string ServiceTitleText { get => "Please do not disturb me until:"; }
		public TimePicker ServiceTimePicker { get; set; }

		public override void InitializeServiceControls()
		{
			SetContentView(Resource.Layout.activity_time_picker_service_request);
			
			this.ServiceSubmitButton = this.FindViewById<Button>(Resource.Id.activity_time_picker_service_submit_button);
			this.ServiceTitleTextView = this.FindViewById<TextView>(Resource.Id.activity_time_picker_service_title_textview);
			this.ServiceProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_time_picker_service_submit_progress);
			this.ServiceTimePicker = this.FindViewById<TimePicker>(Resource.Id.activity_time_picker_service_title_time_picker);
			this.ServiceTimePicker.SetIs24HourView(new Java.Lang.Boolean(true));

			this.ServiceProgressBar.Visibility = ViewStates.Gone;
			this.ServiceTimePicker.CurrentHour = new Java.Lang.Integer(09);
			this.ServiceTimePicker.CurrentMinute = new Java.Lang.Integer(0);
			this.ServiceTitleTextView.Text = this.ServiceTitleText;

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Do Not Disturb";
				this.SupportActionBar.CustomView = titleBarView;
			}
		}

		public override void ResetControls()
		{
			if (this.ServiceTimePicker != null)
			{
				this.ServiceTimePicker.CurrentHour = new Java.Lang.Integer(09);
				this.ServiceTimePicker.CurrentMinute = new Java.Lang.Integer(0);
			}
		}

		public override string GetActionData()
		{
			DateTime setTime = DateTime.Now.Date.AddHours((int)this.ServiceTimePicker.CurrentHour).AddMinutes((int)this.ServiceTimePicker.CurrentMinute);
			return setTime.ToString("HH:mm",CultureInfo.InvariantCulture);
		}
	}
}