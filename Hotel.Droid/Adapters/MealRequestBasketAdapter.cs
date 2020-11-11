using System.Collections.Generic;
using Android.Graphics;
using Android.Support.V4.Content;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class MealRequestBasketAdapter : RecyclerView.Adapter
	{
		private List<MealMenuItemFlatModel> OrderItemModels;
		private bool ViewMode;

		public MealRequestBasketAdapter(List<MealMenuItemFlatModel> orderItemModels, bool viewMode = false)
		{
			this.OrderItemModels = orderItemModels;
			this.ViewMode = viewMode;
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			MealMenuItemFlatModel modelItem = this.OrderItemModels[position];

			if (holder is MealRequestBasketOrderItemViewHolder itemHolder)
			{
				itemHolder.TextViewOrderItemQuantity.Text = $"{modelItem.Quantity.ToString()} x  ";
				itemHolder.TextViewOrderItemTitle.Text = modelItem.Title;
				itemHolder.TextViewOrderItemPrice.Text = modelItem.Price + " €";
				itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;
				itemHolder.TextViewRemoveItem.Tag = modelItem.Id;

				if (this.ViewMode)
				{
					itemHolder.TextViewRemoveItem.Visibility = ViewStates.Gone;
				}

				if (string.IsNullOrEmpty(modelItem.Notes))
				{
					itemHolder.TextViewOrderItemNotes.Visibility = ViewStates.Gone;
				}
				else
				{
					itemHolder.TextViewOrderItemNotes.Visibility = ViewStates.Visible;
					itemHolder.TextViewOrderItemNotes.Text = modelItem.Quantity == 1 ? modelItem.Notes.Substring(modelItem.Notes.IndexOf('-') + 1) : modelItem.Notes.Replace(",", "\n");
				}

				if (modelItem.IsAvailable)
				{
					itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryDark)));
					itemHolder.TextViewOrderItemPrice.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemPrice.Context, Resource.Color.colorPrimaryDark)));
				}
				else
				{
					itemHolder.TextViewOrderItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemTitle.Context, Resource.Color.colorPrimaryLight)));
					itemHolder.TextViewOrderItemPrice.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewOrderItemPrice.Context, Resource.Color.colorPrimaryLight)));
				}

				itemHolder.CreateSubscriptions();
			}
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as MealRequestBasketOrderItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View orderItemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
			return new MealRequestBasketOrderItemViewHolder(orderItemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_meal_request_order_item;
		}

		public override int ItemCount => OrderItemModels.Count;
	}
}