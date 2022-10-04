using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Services;
using System;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.AppCompat.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class BreakfastRequestBasketOrderItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextViewOrderItemTitle { get; private set; }
		public TextView TextViewOrderItemQuantity { get; private set; }
		public TextView TextViewRemoveItem { get; private set; }
		public AppCompatImageView ImageViewItem { get; private set; }
		public LinearLayout ConstraintItemWrapper { get; private set; }

		public BreakfastRequestBasketOrderItemViewHolder(View itemView) : base(itemView)
		{
			TextViewOrderItemTitle = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_order_item_title_textview);
			TextViewOrderItemQuantity = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_order_item_quantity_textview);
			TextViewRemoveItem = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_order_item_remove_item_textview);
			ConstraintItemWrapper = itemView.FindViewById<LinearLayout>(Resource.Id.holder_breakfast_request_order_item_linear_layout);
			ImageViewItem = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_breakfast_request_order_item_imageview);
		}

		public BreakfastRequestBasketOrderItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void BindSubscriptions()
		{
			TextViewRemoveItem.Click -= TextViewRemoveItem_Click;
			TextViewRemoveItem.Click += TextViewRemoveItem_Click;
		}

		private void TextViewRemoveItem_Click(object sender, EventArgs e)
		{
			ServicesProvider.BreakfastRequestBasket.RemoveItemFromBasket((sender as View)?.Tag?.ToString());
		}

		public void DisposeSubscriptions()
		{
			TextViewRemoveItem.Click -= TextViewRemoveItem_Click;
		}
	}
}