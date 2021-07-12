using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using AndroidX.AppCompat.Widget;

namespace Hotel.Droid.ViewHolders
{
	public class HotelShopProductViewHolder : RecyclerView.ViewHolder
	{
		public AppCompatImageView ImageViewOne { get; set; }
		public AppCompatImageView ImageViewTwo { get; set; }
		public TextView TextViewOne { get; set; }
		public TextView TextViewTwo { get; set; }

		public HotelShopProductViewHolder(View itemView) : base(itemView)
		{
			this.ImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_hotel_shop_product_one_imageview);
			this.TextViewOne = itemView.FindViewById<TextView>(Resource.Id.holder_hotel_shop_product_one_txtView);

			this.ImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_hotel_shop_product_two_imageview);
			this.TextViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_hotel_shop_product_two_txtView);
		}
	}
}