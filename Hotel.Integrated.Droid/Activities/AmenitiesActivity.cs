using System.Collections.Generic;
using System.Linq;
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
	public class AmenitiesActivity : BasicServicesActivity
	{
		public override string ServiceType => Enums.RoomServices.Amenities.ToString();
		public override string ServiceRequestCollectionName => Utils.GetCollectionName(Enums.RoomServices.Amenities);
		public override string ServiceTitle => this.GetString(Resource.String.AmenitiesRequest);
		public override string ServiceTitleText => this.GetString(Resource.String.SelectAmenities);

		private CheckBox sleepersCheckBox;
		private CheckBox towelsCheckBox;
		private CheckBox toiletPaperCheckBox;
		private CheckBox extraPillowCheckBox;

		public override void InitializeServiceControls()
		{
			SetContentView(Resource.Layout.activity_amenities_request);

			this.ServiceSubmitButton = this.FindViewById<Button>(Resource.Id.activity_amenities_submit_button);
			this.ServiceTitleTextView = this.FindViewById<TextView>(Resource.Id.activity_amenities_title_textview);
			this.ServiceProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_amenities_submit_progress);

			this.sleepersCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_sleepers);
			this.towelsCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_towels);
			this.toiletPaperCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_Toilet_Paper);
			this.extraPillowCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_Toilet_Extra_Pillow);
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_amenities_constraintlayout);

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

			titleBarTextView.Text = this.GetString(Resource.String.AmenitiesRequest);
			this.SupportActionBar.CustomView = titleBarView;
		}

		public override void ResetControls()
		{
			if (this.sleepersCheckBox != null)
				this.sleepersCheckBox.Checked = false;

			if (this.towelsCheckBox != null)
				this.towelsCheckBox.Checked = false;

			if (this.toiletPaperCheckBox != null)
				this.toiletPaperCheckBox.Checked = false;

			if (this.extraPillowCheckBox != null)
				this.extraPillowCheckBox.Checked = false;
		}

		public override string GetActionData()
		{
			List<string> actionData = new List<string>();

			if (this.sleepersCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.Slippers.ToString());
			if (this.towelsCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.Towels.ToString());
			if (this.toiletPaperCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.ToiletPapper.ToString());
			if (this.extraPillowCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.ExtraPillow.ToString());

			return actionData.Any() ? string.Join('-', actionData) : string.Empty;
		}
	}
}