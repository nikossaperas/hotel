using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Hotel.Droid.Helpers;
using Newtonsoft.Json;

namespace Hotel.Droid.Activities
{
	[Activity(Label = "@string/app_name", WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class GeneralDescriptionActivity : AbstractActivity
	{
		private House House;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_general_description);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			if (titleBarView != null)
				this.SupportActionBar.CustomView = titleBarView;
		}

		private void Init()
		{
			string houseModel;
			if ((houseModel = this.Intent?.GetStringExtra("houseModel")) != null)
			{
				this.House = JsonConvert.DeserializeObject<House>(houseModel);
			}
			else
			{
				Finish();
			}
			
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, DroidUtils.GetHouseName(this.House.Name));
			
			TextView fullGeneralDescriptionTextView = FindViewById<TextView>(Resource.Id.full_general_description_textview);
			if (fullGeneralDescriptionTextView != null)
				fullGeneralDescriptionTextView.TextFormatted = DroidUtils.FromHtml(this.House.GeneralDescription);

		}
		private void DisposeSubscriptions()
		{

		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("houseModel", JsonConvert.SerializeObject(this.House));
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
		}
	}
}