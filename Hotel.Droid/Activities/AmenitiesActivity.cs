using System.Collections.Generic;
using System.Linq;
using Android.App;
using Android.Content.PM;
using Android.Views;
using Android.Widget;
using Framework.Common;
using Framework.Models;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class AmenitiesActivity : ServicesAbstractActivity
	{
		public override string ServiceRequest { get => $"{Enums.RoomServices.Amenities}Requests"; }
		public override string ServiceTitle { get => "Amenities Request"; }
		public override string ServiceTitleText { get => "Please select the amenities you require."; }

		private CheckBox SleepersCheckBox;
		private CheckBox TowelsCheckBox;
		private CheckBox ToiletPaperCheckBox;
		private CheckBox ExtraPillowCheckBox;

		public override void InitializeServiceControls()
		{
			SetContentView(Resource.Layout.activity_amenities_request);

			this.ServiceSubmitButton = this.FindViewById<Button>(Resource.Id.activity_amenities_submit_button);
			this.ServiceTitleTextView = this.FindViewById<TextView>(Resource.Id.activity_amenities_title_textview);
			this.ServiceProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_amenities_submit_progress);

			this.SleepersCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_sleepers);
			this.TowelsCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_towels);
			this.ToiletPaperCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_Toilet_Paper);
			this.ExtraPillowCheckBox = this.FindViewById<CheckBox>(Resource.Id.activity_amenities_checkbox_Toilet_Extra_Pillow);

			this.ServiceProgressBar.Visibility = ViewStates.Gone;
			this.ServiceTitleTextView.Text = this.ServiceTitleText;

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Amenities";
				this.SupportActionBar.CustomView = titleBarView;				
			}
		}

		public override void ResetControls()
		{
			if(this.SleepersCheckBox!=null)
			   this.SleepersCheckBox.Checked = false;

			if (this.TowelsCheckBox != null)
				this.TowelsCheckBox.Checked = false;

			if (this.ToiletPaperCheckBox != null)
				this.ToiletPaperCheckBox.Checked = false;

			if (this.ExtraPillowCheckBox != null)
				this.ExtraPillowCheckBox.Checked = false;
		}

		public override string GetActionData()
		{
			var actionData = new List<string>();

			if(this.SleepersCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.Sleepers.ToString());
			if(this.TowelsCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.Towels.ToString());
			if (this.ToiletPaperCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.ToiletPapper.ToString());
			if (this.ExtraPillowCheckBox.Checked)
				actionData.Add(Enums.AmenitiesRequest.ExtraPillow.ToString());

			return actionData.Any()?string.Join('-',actionData):string.Empty;
		}
	}
}