using System;
using System.Globalization;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Common;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class EarlyCheckInLateCheckOutActivity : ServicesAbstractActivity
	{
		public Enums.HotelServices? SelectedService { get; set; }

		public override string ServiceRequest { get => $"{this.SelectedService}Requests"; }
		public override string ServiceTitle { get => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? "Early Check In" : "Late Check Out"; }
		public override string ServiceTitleText { get => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? "I would like to check in early, at:" : "I would like to check out early, at:"; }
		public TimePicker ServiceTimePicker { get; set; }

		protected override void OnSaveInstanceState(Bundle outState)
		{
			var existingExtras = this.Intent.Extras ?? new Bundle();

			if (this.SelectedService != null)
				existingExtras.PutString("SelectedService", this.SelectedService.ToString());

			this.Intent.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		public override void InitializeServiceControls()
		{
			SetContentView(Resource.Layout.activity_time_picker_service_request);

			SetServiceType();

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
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = this.ServiceTitle;
				this.SupportActionBar.CustomView = titleBarView;
			}
		}

		public override void ResetControls()
		{
			SetServiceType();

			SupportActionBar.Title = this.ServiceTitle;

			if (this.ServiceTimePicker != null)
			{
				this.ServiceTimePicker.CurrentHour = new Java.Lang.Integer(09);
				this.ServiceTimePicker.CurrentMinute = new Java.Lang.Integer(0);
			}
		}

		private void SetServiceType()
		{
			var selectedService = this.Intent.GetStringExtra("SelectedService");
			if (string.IsNullOrEmpty(selectedService))
			{
				Finish();
			}
			else
			{
				this.SelectedService = (Enums.HotelServices)Enum.Parse(typeof(Enums.HotelServices), selectedService, true);
			}
		}

		public override string GetActionData()
		{
			DateTime setTime = DateTime.Now.Date.AddHours((int)this.ServiceTimePicker.CurrentHour).AddMinutes((int)this.ServiceTimePicker.CurrentMinute);
			return setTime.ToString("HH:mm", CultureInfo.InvariantCulture);
		}
	}
}