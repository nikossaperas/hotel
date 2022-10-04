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
	public class DoNotDisturbActivity : BasicServicesActivity
	{
		public override string ServiceType => Enums.RoomServices.DoNotDisturb.ToString();
		public override string ServiceRequestCollectionName => Utils.GetCollectionName(Enums.RoomServices.DoNotDisturb);
		public override string ServiceTitle => GetString(Resource.String.DoNotDisturbRequest);
		public override string ServiceTitleText => GetString(Resource.String.DoNotDisturb);
		public TimePicker ServiceTimePicker { get; set; }

		public override void InitializeServiceControls()
		{
			SetContentView(Resource.Layout.activity_time_picker_service_request);

			this.ServiceSubmitButton = this.FindViewById<Button>(Resource.Id.activity_time_picker_service_submit_button);
			this.ServiceTitleTextView = this.FindViewById<TextView>(Resource.Id.activity_time_picker_service_title_textview);
			this.ServiceProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_time_picker_service_submit_progress);
			this.ServiceTimePicker = this.FindViewById<TimePicker>(Resource.Id.activity_time_picker_service_title_time_picker);
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_time_picker_service_constraintlayout);

			if (ServiceTimePicker != null)
			{
				this.ServiceTimePicker?.SetIs24HourView(new Java.Lang.Boolean(true));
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
			if (titleBarTextView != null)
				titleBarTextView.Text = "Do Not Disturb";
			
			this.SupportActionBar.CustomView = titleBarView;
		}

		public override void ResetControls()
		{
			if (this.ServiceTimePicker != null)
			{
				this.ServiceTimePicker.Hour = 09;
				this.ServiceTimePicker.Minute = 0;
			}
		}

		public override string GetActionData()
		{
			DateTime setTime = DateTime.Now.Date.AddHours(this.ServiceTimePicker.Hour).AddMinutes(this.ServiceTimePicker.Minute);
			return setTime.ToString("HH:mm", CultureInfo.InvariantCulture);
		}
	}
}