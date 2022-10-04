using System;
using System.Collections.Generic;
using System.Linq;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.ViewHolders;
using Newtonsoft.Json;
using Resource = Hotel.Integrated.Droid.Resource;


namespace Hotel.Integrated.Droid.Adapters
{
	public class SleepingArrangementsAdapter : RecyclerView.Adapter
	{
		private List<FlatAmenity> amenities;

		public SleepingArrangementsAdapter(string houseJson)
		{
			House house = JsonConvert.DeserializeObject<House>(houseJson);
			this.amenities = ConvertToFlatAmenities(house.SleepigArrangments);
		}

		public SleepingArrangementsAdapter()
		{

		}

		public SleepingArrangementsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public override int ItemCount => amenities == null ? 0 : this.amenities.Count();

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			FlatAmenity amenity = this.amenities[position];

			if (!(holder is SleepingArrangementsViewHolder sleepingArrangementsViewHolder))
				return;

			sleepingArrangementsViewHolder.Title.Text = amenity.Title;
			sleepingArrangementsViewHolder.Text.Text = amenity.Text;

			//Set the first image
			if (amenity.Text.Contains("double"))
			{
				sleepingArrangementsViewHolder.Image.SetImageResource(Resource.Drawable.doublebed);
			}
			if (amenity.Text.Contains("sofa") || amenity.Text.Contains("single"))
			{
				sleepingArrangementsViewHolder.Image.SetImageResource(Resource.Drawable.singlebed);
			}
			//Set the second image
			if (amenity.Text.Contains("mattress"))
			{
				sleepingArrangementsViewHolder.Image2.Visibility = ViewStates.Visible;
				sleepingArrangementsViewHolder.Image2.SetImageResource(Resource.Drawable.mattress);
			}
			else
			{
				sleepingArrangementsViewHolder.Image2.Visibility = ViewStates.Gone;
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new SleepingArrangementsViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_sleeping_arrangement;
		}

		private List<FlatAmenity> ConvertToFlatAmenities(Ammentities allAmenities)
		{
			List<FlatAmenity> flatAmenities = new List<FlatAmenity>();

			foreach (Group group in allAmenities.Groups)
			{
				foreach (Section section in group.Sections)
				{
					string title = string.IsNullOrEmpty(section.Title) ? group.Title : section.Title;

					flatAmenities.Add(new FlatAmenity { Title = title, Text = section.Text, Type = FlatAmenityType.GroupItem });
				}
			}
			return flatAmenities;
		}
	}
}