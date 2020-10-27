using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class AmentitiesAdapter : RecyclerView.Adapter
	{
		private List<FlatAmenity> Amentities;

		public AmentitiesAdapter(List<FlatAmenity> amentities)
		{
			this.Amentities = amentities;
		}

		public AmentitiesAdapter()
		{

		}

		public AmentitiesAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public override int ItemCount => this.Amentities.Count;



		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			var amentity = this.Amentities[position];
			var amentityViewHolder = holder as AmenitiesViewHolder;


			if (amentity.Type == FlatAmenityType.GroupHeader)
			{
				amentityViewHolder.Title.Text = amentity.Title;
			}
			else if (amentity.Type == FlatAmenityType.GroupItem)
			{
				if (string.IsNullOrEmpty(amentity.Title))
				{
					amentityViewHolder.Title.Text = amentity.Text;
					amentityViewHolder.Text.Visibility = ViewStates.Gone;
				}
				else
				{
					amentityViewHolder.Title.Text = amentity.Title;
					amentityViewHolder.Text.Text = amentity.Text;
					amentityViewHolder.Text.Visibility = ViewStates.Visible;
				}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			var itemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
			return new AmenitiesViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			var amentity = this.Amentities[position];

			if (amentity.Type == FlatAmenityType.GroupHeader)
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