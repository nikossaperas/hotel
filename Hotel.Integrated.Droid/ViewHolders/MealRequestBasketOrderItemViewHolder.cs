using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Services;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class MealRequestBasketOrderItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextViewOrderItemTitle { get; private set; }
		public TextView TextViewOrderItemQuantity { get; private set; }

		public TextView TextViewOrderItemNotes { get; private set; }

		public TextView TextViewOrderItemPrice { get; private set; }

		public TextView TextViewRemoveItem { get; private set; }

		public LinearLayout ConstraintItemWrapper { get; private set; }

		public MealRequestBasketOrderItemViewHolder(View itemView) : base(itemView)
		{
			TextViewOrderItemTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_title_textview);
			TextViewOrderItemQuantity = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_quantity_textview);
			TextViewOrderItemNotes = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_notes_textview);
			TextViewOrderItemPrice = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_price_textview);
			ConstraintItemWrapper = itemView.FindViewById<LinearLayout>(Resource.Id.meal_request_order_item_linear_layout);
			TextViewRemoveItem = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_remove_item_textview);
		}

		public MealRequestBasketOrderItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void BindSubscriptions()
		{
			TextViewRemoveItem.Click -= TextViewRemoveItem_Click;
			TextViewRemoveItem.Click += TextViewRemoveItem_Click;
		}

		private void TextViewRemoveItem_Click(object sender, EventArgs e)
		{
			ServicesProvider.MealRequestBasket.RemoveItemFromBasket((sender as View).Tag.ToString());
			ServicesProvider.MealRequestBasket.BasketChanged();
		}

		public void DisposeSubscriptions()
		{
			TextViewRemoveItem.Click -= TextViewRemoveItem_Click;
		}
	}
}