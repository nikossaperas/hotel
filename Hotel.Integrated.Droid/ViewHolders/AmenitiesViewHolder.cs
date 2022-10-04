using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class AmenitiesViewHolder : RecyclerView.ViewHolder
	{
		public TextView Title { get; private set; }
		public TextView Text { get; private set; }
		
		public AmenitiesViewHolder(View itemView) : base(itemView)
		{
			Title = itemView.FindViewById<TextView>(Resource.Id.amentity_title);
			Text = itemView.FindViewById<TextView>(Resource.Id.amentity_text);
		}

		public AmenitiesViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}		
	}
}