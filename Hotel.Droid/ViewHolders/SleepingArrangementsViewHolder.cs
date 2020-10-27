using System;
using Android.Runtime;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;

namespace Hotel.Droid.ViewHolders
{
	class SleepingArrangementsViewHolder : RecyclerView.ViewHolder
	{
		public TextView Title { get; private set; }
		public TextView Text { get; private set; }

		public AppCompatImageView Image { get; private set; }
		public AppCompatImageView Image2 { get; private set; }

		public SleepingArrangementsViewHolder(View itemView) : base(itemView)
		{
			Title = itemView.FindViewById<TextView>(Resource.Id.sleeping_arrangements_title);
			Text = itemView.FindViewById<TextView>(Resource.Id.sleeping_arrangements_text);
			Image = itemView.FindViewById<AppCompatImageView>(Resource.Id.sleeping_arrangements_imageView);
			Image2 = itemView.FindViewById<AppCompatImageView>(Resource.Id.sleeping_arrangements_imageView2);
		}

		public SleepingArrangementsViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}
	}
}