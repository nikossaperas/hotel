using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Services;
using System; 
using AndroidX.AppCompat.Widget;
using AndroidX.ConstraintLayout.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class WineRequestBasketOrderItemViewHolder : RecyclerView.ViewHolder
	{
		public LinearLayout ConstraintItemWrapper { get; private set; }
		public ImageButton RemoveItemButton { get; set; }
		public AppCompatImageView ItemImageView { get; set; }
		public TextView QuantityTextView { get; set; }
		public TextView TitleTextView { get; set; }
		public TextView PriceTextView { get; set; }

		public WineRequestBasketOrderItemViewHolder(View itemView) : base(itemView)
		{
			this.ConstraintItemWrapper = itemView.FindViewById<LinearLayout>(Resource.Id.holder_wine_request_order_item_linear_layout);
			this.ItemImageView = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_wine_request_order_item_imageview);
			this.QuantityTextView = itemView.FindViewById<TextView>(Resource.Id.holder_wine_request_order_item_quantity_textview);
			this.TitleTextView = itemView.FindViewById<TextView>(Resource.Id.holder_wine_request_order_item_title_textview);
			this.PriceTextView = itemView.FindViewById<TextView>(Resource.Id.holder_wine_request_order_item_price_textview);
			this.RemoveItemButton = itemView.FindViewById<ImageButton>(Resource.Id.holder_wine_request_order_item_remove_button);
		}

		public WineRequestBasketOrderItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void BindSubscriptions()
		{
			RemoveItemButton.Click -= TextViewRemoveItem_Click;
			RemoveItemButton.Click += TextViewRemoveItem_Click;
		}

		private void TextViewRemoveItem_Click(object sender, EventArgs e)
		{
			ServicesProvider.WineRequestBasket.RemoveItemFromBasket((sender as View)?.Tag?.ToString());
		}

		public void DisposeSubscriptions()
		{
			RemoveItemButton.Click -= TextViewRemoveItem_Click;
		}
	}
}