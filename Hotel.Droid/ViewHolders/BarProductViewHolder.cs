using Android.Views;
using AndroidX.RecyclerView.Widget;
using AndroidX.AppCompat.Widget;

namespace Hotel.Droid.ViewHolders
{
	public class BarProductViewHolder: RecyclerView.ViewHolder
	{
		public AppCompatImageView ImageViewOne { get; set; }
		public AppCompatImageView ImageViewTwo { get; set; }

		public BarProductViewHolder(View itemView) : base(itemView)
		{
			this.ImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_wine_request_one_imageview);
			this.ImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_wine_request_two_imageview);
		}
	}
}