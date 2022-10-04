using System;
using System.Collections.Generic;
using Android.Graphics;
using Android.Runtime;
using Android.Views;
using AndroidX.Core.Content;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.ViewHolders;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class MealRequestBasketAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<MealMenuItemFlatModel> orderItemModels;
		private bool viewMode;

		public MealRequestBasketAdapter(List<MealMenuItemFlatModel> orderItemModels, bool viewMode = false)
		{
			this.orderItemModels = orderItemModels;
			this.viewMode = viewMode;
		}

		public MealRequestBasketAdapter()
		{
		}

		public MealRequestBasketAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			MealMenuItemFlatModel modelItem = this.orderItemModels[position];

			if (holder is MealRequestBasketOrderItemViewHolder itemHolder)
			{
				itemHolder.TextViewOrderItemQuantity.Text = $"{modelItem.Quantity} x  ";
				itemHolder.TextViewOrderItemTitle.Text = modelItem.Title;
				itemHolder.TextViewOrderItemPrice.Text = modelItem.Price + " €";
				itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;
				itemHolder.TextViewRemoveItem.Tag = modelItem.Id;

				itemHolder.TextViewRemoveItem.Visibility = this.viewMode ? ViewStates.Gone : ViewStates.Visible;

				if (string.IsNullOrEmpty(modelItem.Notes))
				{
					itemHolder.TextViewOrderItemNotes.Visibility = ViewStates.Gone;
				}
				else
				{
					itemHolder.TextViewOrderItemNotes.Visibility = ViewStates.Visible;
					itemHolder.TextViewOrderItemNotes.Text = modelItem.Quantity == 1 ? modelItem.Notes.Substring(modelItem.Notes.IndexOf('-') + 1) : modelItem.Notes.Replace(",", "\n");
				}

				if (modelItem.IsAvailable || this.viewMode)
				{
					itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryDark)));
					itemHolder.TextViewOrderItemPrice.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemPrice.Context, Resource.Color.colorPrimaryDark)));
				}
				else
				{
					itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryLight)));
					itemHolder.TextViewOrderItemPrice.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemPrice.Context, Resource.Color.colorPrimaryLight)));
				}

				itemHolder.BindSubscriptions();
			}
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as MealRequestBasketOrderItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View orderItemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new MealRequestBasketOrderItemViewHolder(orderItemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_meal_request_order_item;
		}

		public override int ItemCount => this.orderItemModels == null ? 0 : this.orderItemModels.Count;

		public void Destroy()
		{
			this.orderItemModels = null;
		}
	}
}