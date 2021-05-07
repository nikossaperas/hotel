using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Helpers;
using Hotel.Droid.Listeners;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class BreakfastRequestsMonitorMenuAdapter: RecyclerView.Adapter
	{
		private List<BreakfastMenuItemFlatModel> BreakfastRequestsModels;
		private BreakfastRequestMonitorMenuItemClickListener BreakfastRequestMonitorItemClickListener;

		public BreakfastRequestsMonitorMenuAdapter(List<BreakfastMenuItemFlatModel> models)
		{
			this.BreakfastRequestsModels = models;
		}

		public BreakfastRequestsMonitorMenuAdapter()
		{

		}

		public BreakfastRequestsMonitorMenuAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public List<BreakfastMenuItemFlatModel> GetModel()
		{
			return this.BreakfastRequestsModels;
		}

		public void SetListener(BreakfastRequestMonitorMenuItemClickListener modelItemClickListener)
		{
			this.BreakfastRequestMonitorItemClickListener = modelItemClickListener;
		}

		public void SetModel(List<BreakfastMenuItemFlatModel> models)
		{
			this.BreakfastRequestsModels = models;
		}

		public void InsertModelItemOnTop(BreakfastMenuItemFlatModel model)
		{
			this.BreakfastRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, BreakfastMenuItemFlatModel updatedModel)
		{
			this.BreakfastRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.BreakfastRequestsModels.RemoveAt(position);
		}

		public override int ItemCount => this.BreakfastRequestsModels == null ? 0 : this.BreakfastRequestsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			BreakfastMenuItemFlatModel modelItem = this.BreakfastRequestsModels[position];

			switch (holder)
			{
				case BreakfastRequestsMonitorMenuItemViewHolder breakfastItemHolder:
					{
						breakfastItemHolder.SetItemClickListener(this.BreakfastRequestMonitorItemClickListener);
						breakfastItemHolder.BindSubscriptions();

						breakfastItemHolder.TextViewBreakfastItemTitle.TextFormatted = UIHelper.GetBoldPartString("Title: ", modelItem.Title);
						breakfastItemHolder.TextViewBreakfastItemShortDescription.TextFormatted = UIHelper.GetBoldPartString("ShortDescription: ", modelItem.ShortDescription);
						breakfastItemHolder.TextViewBreakfastItemLongDescription.TextFormatted = UIHelper.GetBoldPartString("LongDescription: ", modelItem.LongDescription);
						breakfastItemHolder.TextViewBreakfastItemPrice.TextFormatted = UIHelper.GetBoldPartString("Price: ", modelItem.Price + " €");
						breakfastItemHolder.RadioButtonIsAvailable.Checked = modelItem.IsAvailable;
						break;
					}
				case BreakfastRequestsMonitorMenuCategoryItemViewHolder categoryItemHolder:
					{
						categoryItemHolder.TextViewBreakfastCategoryItemTitle.Text = modelItem.Title;
						break;
					}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			switch (viewType)
			{
				case Resource.Layout.holder_breakfast_request_monitor_menu_category_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new BreakfastRequestsMonitorMenuCategoryItemViewHolder(itemView);
					}
				case Resource.Layout.holder_breakfast_request_monitor_menu_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new BreakfastRequestsMonitorMenuItemViewHolder(itemView);
					}
				default:
					return null;
			}
		}

		public override int GetItemViewType(int position)
		{
			BreakfastMenuItemFlatModel modelItem = this.BreakfastRequestsModels[position];
			return modelItem.IsCategory ? Resource.Layout.holder_breakfast_request_monitor_menu_category_item : Resource.Layout.holder_breakfast_request_monitor_menu_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			switch (holder)
			{
				case BreakfastRequestsMonitorMenuItemViewHolder menuItemHolder:
					{
						menuItemHolder.DisposeSubscriptions();
						base.OnViewRecycled(holder);
						break;
					}
			}
		}

		protected override void Dispose(bool disposing)
		{
			this.BreakfastRequestsModels = null;
			this.BreakfastRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}

	}
}