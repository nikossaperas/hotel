using System;
using System.Globalization;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Common;
using Framework.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class EarlyCheckInLateCheckOutActivity : BasicServicesActivity
	{
		public Enums.HotelServices? SelectedService { get; set; }
		public override string ServiceType => this.SelectedService.ToString();
		public override string ServiceRequestCollectionName => Utils.GetCollectionName(this.SelectedService.ToString());
		public override string ServiceTitle => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? this.GetString(Resource.String.EarlyCheckInRequest) : this.GetString(Resource.String.LateCheckOutRequest);
		public override string ServiceTitleText => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? this.GetString(Resource.String.EarlyCheckIn) : this.GetString(Resource.String.LateCheckOut);
		public TimePicker ServiceTimePicker { get; set; }

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();

			if (this.SelectedService != null)
				existingExtras.PutString("SelectedService", this.SelectedService.ToString());

			this.Intent?.PutExtras(existingExtras);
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

			if (this.ServiceTimePicker != null)
			{
				this.ServiceTimePicker.SetIs24HourView(new Java.Lang.Boolean(true));
				this.ServiceTimePicker.Hour = 9;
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

			if (titleBarView == null || titleBarTextView == null) return;
			
			titleBarTextView.Text = this.ServiceTitle;
			this.SupportActionBar.CustomView = titleBarView;
		}

		public override void ResetControls()
		{
			SetServiceType();

			SupportActionBar.Title = this.ServiceTitle;

			if (this.ServiceTimePicker == null) return;

			this.ServiceTimePicker.Hour = 9;
			this.ServiceTimePicker.Minute = 0;
		}

		private void SetServiceType()
		{
			string selectedService = this.Intent?.GetStringExtra("SelectedService");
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
			DateTime setTime = DateTime.Now.Date.AddHours(this.ServiceTimePicker.Hour).AddMinutes(this.ServiceTimePicker.Minute);
			return setTime.ToString("HH:mm", CultureInfo.InvariantCulture);
		}
	}
}