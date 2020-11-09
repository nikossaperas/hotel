using System.Collections.Generic;
using System.Linq;
using Android.App;
using Android.Content.PM;
using Android.Views;
using Android.Widget;
using Framework.Common;
using Framework.Helpers;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class AmenitiesActivity : ServicesAbstractActivity
	{
		public override string ServiceRequest => Utils.GetCollectionName(Enums.RoomServices.Amenities);
		public override string ServiceTitle => this.GetString(Resource.String.AmenitiesRequest);
		public override string ServiceTitleText => this.GetString(Resource.String.SelectAmenities);

		private CheckBox _sleepersCheckBox;
		private CheckBox _towelsCheckBox;
		private CheckBox _toiletPaperCheckBox;
		private CheckBox _extraPillowCheckBox;

		public override void InitializeServiceControls()
		{
			SetContentView(Resource.Layout.activity_amenities_request);

			this.ServiceSubmitButton = this.FindViewById<Button>(Resource.Id.activity_amenities_submit_button);
			this.ServiceTitleTextView = this.FindViewById<TextView>(Resource.Id.activity_amenities_title_textview);
			this.ServiceProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_amenities_submit_progress);

			this._sleepersCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_sleepers);
			this._towelsCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_towels);
			this._toiletPaperCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_Toilet_Paper);
			this._extraPillowCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_Toilet_Extra_Pillow);

			this.ServiceProgressBar.Visibility = ViewStates.Gone;
			this.ServiceTitleTextView.Text = this.ServiceTitleText;

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
			titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = this.GetString(Resource.String.AmenitiesRequest);
			this.SupportActionBar.CustomView = titleBarView;
		}

		public override void ResetControls()
		{
			if (this._sleepersCheckBox != null)
				this._sleepersCheckBox.Checked = false;

			if (this._towelsCheckBox != null)
				this._towelsCheckBox.Checked = false;

			if (this._toiletPaperCheckBox != null)
				this._toiletPaperCheckBox.Checked = false;

			if (this._extraPillowCheckBox != null)
				this._extraPillowCheckBox.Checked = false;
		}

		public override string GetActionData()
		{
			var actionData = new List<string>();

			if (this._sleepersCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.Sleepers.ToString());
			if (this._towelsCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.Towels.ToString());
			if (this._toiletPaperCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.ToiletPapper.ToString());
			if (this._extraPillowCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.ExtraPillow.ToString());

			return actionData.Any() ? string.Join('-', actionData) : string.Empty;
		}
	}
}