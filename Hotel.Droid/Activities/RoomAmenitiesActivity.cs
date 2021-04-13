using System.Collections.Generic;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Newtonsoft.Json;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class RoomAmenitiesActivity : AbstractActivity
	{
		private House house;
		private RecyclerView amenitiesRecyclerView;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_amentities);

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

		private List<FlatAmenity> ConvertToFlatAmenities(Ammentities amenities)
		{
			List<FlatAmenity> flatAmenities = new List<FlatAmenity>();

			foreach (Group group in amenities.Groups)
			{
				flatAmenities.Add(new FlatAmenity { Title = group.Title, Type = FlatAmenityType.GroupHeader });
				foreach (Section section in group.Sections)
				{
					flatAmenities.Add(new FlatAmenity { Title = section.Title, Text = section.Text, Type = FlatAmenityType.GroupItem });
				}
			}
			return flatAmenities;
		}

		private void Init()
		{
			string houseModel = this.Intent?.GetStringExtra("houseModel");
			if (string.IsNullOrEmpty(houseModel))
			{
				Finish();
			}
			else
			{
				this.house = JsonConvert.DeserializeObject<House>(houseModel);
			}

			this.amenitiesRecyclerView = FindViewById<RecyclerView>(Resource.Id.amentities_recyclerView);
			if (this.amenitiesRecyclerView == null)
				return;

			this.amenitiesRecyclerView.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));
			
			if (this.amenitiesRecyclerView.GetAdapter() == null)
				this.amenitiesRecyclerView.SetAdapter(new AmenitiesAdapter(ConvertToFlatAmenities(this.house.Ammentities)));
			
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, DroidUtils.GetHouseName(this.house.Name));

		}
		private void DisposeSubscriptions()
		{
			this.amenitiesRecyclerView?.GetAdapter()?.Dispose();
			this.amenitiesRecyclerView?.SetAdapter(null);
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("houseModel", JsonConvert.SerializeObject(this.house));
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