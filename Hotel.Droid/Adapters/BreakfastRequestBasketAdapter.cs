using Android.Graphics;
using Android.Runtime;
using Android.Views;
using AndroidX.Core.Content;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.ViewHolders;
using System;
using System.Collections.Generic;

namespace Hotel.Droid.Adapters
{
	public class BreakfastRequestBasketAdapter : RecyclerView.Adapter
	{
		private List<BreakfastMenuItemFlatModel> orderItemModels;

		public BreakfastRequestBasketAdapter(List<BreakfastMenuItemFlatModel> orderItemModels)
		{
			this.orderItemModels = orderItemModels;
		}

		public BreakfastRequestBasketAdapter()
        {
        }

		public BreakfastRequestBasketAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			BreakfastMenuItemFlatModel modelItem = this.orderItemModels[position];

			if (holder is BreakfastRequestBasketOrderItemViewHolder itemHolder)
			{
				itemHolder.TextViewOrderItemQuantity.Text = $"{modelItem.Quantity} x  ";
				itemHolder.TextViewOrderItemTitle.Text = modelItem.Title;				
				itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;
				itemHolder.TextViewRemoveItem.Tag = modelItem.Id;

				if (modelItem.IsAvailable)
				{
					itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryDark)));					
				    itemHolder.TextViewRemoveItem.Text = "Remove";
				}
				else
				{
					itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryLight)));					
				    itemHolder.TextViewRemoveItem.Text = "Remove (Unavailable)";
				}

				itemHolder.BindSubscriptions();
			}
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as BreakfastRequestBasketOrderItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View orderItemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new BreakfastRequestBasketOrderItemViewHolder(orderItemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_breakfast_request_order_item;
		}

		public override int ItemCount => orderItemModels.Count;
	}
}