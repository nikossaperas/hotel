using System;
using System.Collections.Generic;
using System.Linq;
using Android.Runtime;
using Android.Support.V7.Widget;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.ViewHolders;
using Newtonsoft.Json;


namespace Hotel.Droid.Adapters
{
	public class SleepingArrangmentsAdapter : RecyclerView.Adapter
	{
		private List<FlatAmenity> Amentities;

		public SleepingArrangmentsAdapter(string houseJson)
		{
			var house = JsonConvert.DeserializeObject<House>(houseJson);
			this.Amentities = ConvertToFlatAmentities(house.SleepigArrangments);
		}

		public SleepingArrangmentsAdapter()
		{

		}

		public SleepingArrangmentsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}


		public override int ItemCount => Amentities.Count();

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			var amentity = this.Amentities[position];

			var sleepingArrangementsViewHolder = holder as SleepingArrangementsViewHolder;

			sleepingArrangementsViewHolder.Title.Text = amentity.Title;
			sleepingArrangementsViewHolder.Text.Text = amentity.Text;

			//Set the first image
			if (amentity.Text.Contains("double"))
			{
				sleepingArrangementsViewHolder.Image.SetImageResource(Resource.Drawable.doublebed);
			}
			if (amentity.Text.Contains("sofa") || amentity.Text.Contains("single"))
			{
				sleepingArrangementsViewHolder.Image.SetImageResource(Resource.Drawable.singlebed);
			}
			//Set the second iamge
			if (amentity.Text.Contains("mattress"))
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
			var itemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
			return new SleepingArrangementsViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_sleeping_arrangement;
		}

		private List<FlatAmenity> ConvertToFlatAmentities(Ammentities ammentities)
		{
			var flatAmetnties = new List<FlatAmenity>();

			foreach (var group in ammentities.Groups)
			{
				foreach (var section in group.Sections)
				{
					var title = string.IsNullOrEmpty(section.Title) ? group.Title : section.Title;

					flatAmetnties.Add(new FlatAmenity { Title = title, Text = section.Text, Type = FlatAmenityType.GroupItem });
				}
			}
			return flatAmetnties;
		}
	}
}