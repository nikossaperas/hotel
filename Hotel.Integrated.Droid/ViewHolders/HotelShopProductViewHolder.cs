using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using AndroidX.AppCompat.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class HotelShopProductViewHolder : RecyclerView.ViewHolder
	{
		public AppCompatImageView ImageViewOne { get; set; }
		public AppCompatImageView ImageViewTwo { get; set; }
		public TextView TitleTextViewOne { get; set; }
		public TextView TitleTextViewTwo { get; set; }
		public TextView PriceTextViewOne {get;set;}
		public TextView PriceTextViewTwo {get;set;}
		public AppCompatImageView AddToBasketImageViewOne {get;set;}
		public AppCompatImageView AddToBasketImageViewTwo {get;set;}

		public HotelShopProductViewHolder(View itemView) : base(itemView)
		{
			this.ImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_hotel_shop_product_one_imageview);
			this.TitleTextViewOne = itemView.FindViewById<TextView>(Resource.Id.holder_hotel_shop_product_one_txtView);
			this.PriceTextViewOne = itemView.FindViewById<TextView>(Resource.Id.holder_hotel_shop_product_one_price_txtView);
			this.AddToBasketImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_hotel_shop_product_one_add_to_basket_imageview);

			this.ImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_hotel_shop_product_two_imageview);
			this.TitleTextViewTwo = itemView.FindViewById<TextView>(Resource.Id.holder_hotel_shop_product_two_txtView);
			this.PriceTextViewTwo = itemView.FindViewById<TextView>(Resource.Id.holder_hotel_shop_product_two_price_txtView);
			this.AddToBasketImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_hotel_shop_product_two_add_to_basket_imageview);
		}
	}
}