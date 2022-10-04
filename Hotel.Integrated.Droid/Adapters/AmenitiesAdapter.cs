using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.ViewHolders;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class AmenitiesAdapter : RecyclerView.Adapter
	{
		private List<FlatAmenity> amenities;

		public AmenitiesAdapter(List<FlatAmenity> flatAmenities)
		{
			this.amenities = flatAmenities;
		}

		public AmenitiesAdapter()
		{

		}

		public AmenitiesAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public override int ItemCount => this.amenities == null ? 0 : this.amenities.Count;


		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			FlatAmenity amenity = this.amenities[position];

			if (!(holder is AmenitiesViewHolder amenitiesViewHolder))
				return;

			if (amenity.Type == FlatAmenityType.GroupHeader)
			{
				amenitiesViewHolder.Title.Text = amenity.Title;
			}
			else if (amenity.Type == FlatAmenityType.GroupItem)
			{
				if (string.IsNullOrEmpty(amenity.Title))
				{
					amenitiesViewHolder.Title.Text = amenity.Text;
					amenitiesViewHolder.Text.Visibility = ViewStates.Gone;
				}
				else
				{
					amenitiesViewHolder.Title.Text = amenity.Title;
					amenitiesViewHolder.Text.Text = amenity.Text;
					amenitiesViewHolder.Text.Visibility = ViewStates.Visible;
				}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new AmenitiesViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			FlatAmenity amenity = this.amenities[position];

			if (amenity.Type == FlatAmenityType.GroupHeader)
			{
				return Resource.Layout.holder_amentity_group_header;
			}
			else
			{
				return Resource.Layout.holder_amentity_group_item;
			}
		}
	}
}