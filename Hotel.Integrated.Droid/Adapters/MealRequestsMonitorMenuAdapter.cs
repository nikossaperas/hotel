using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.ViewHolders;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class MealRequestsMonitorMenuAdapter : RecyclerView.Adapter
	{
		private List<MealMenuItemFlatModel> MealRequestsModels;
		private MealRequestMonitorMenuItemClickListener MealRequestMonitorItemClickListener;

		public MealRequestsMonitorMenuAdapter(List<MealMenuItemFlatModel> models)
		{
			this.MealRequestsModels = models;
		}

		public MealRequestsMonitorMenuAdapter()
		{

		}

		public MealRequestsMonitorMenuAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public List<MealMenuItemFlatModel> GetModel()
		{
			return this.MealRequestsModels;
		}

		public void SetListener(MealRequestMonitorMenuItemClickListener modelItemClickListener)
		{
			this.MealRequestMonitorItemClickListener = modelItemClickListener;
		}

		public void SetModel(List<MealMenuItemFlatModel> models)
		{
			this.MealRequestsModels = models;
		}

		public void InsertModelItemOnTop(MealMenuItemFlatModel model)
		{
			this.MealRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, MealMenuItemFlatModel updatedModel)
		{
			this.MealRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.MealRequestsModels.RemoveAt(position);
		}

		public override int ItemCount => this.MealRequestsModels == null ? 0 : this.MealRequestsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			MealMenuItemFlatModel modelItem = this.MealRequestsModels[position];

			switch (holder)
			{
				case MealRequestsMonitorMenuItemViewHolder menuItemHolder:
					{
						menuItemHolder.SetItemClickListener(this.MealRequestMonitorItemClickListener);
						menuItemHolder.BindSubscriptions();

						menuItemHolder.TextViewMealItemTitle.TextFormatted = UIHelper.GetBoldPartString("Title: ", modelItem.Title);
						menuItemHolder.TextViewMealItemShortDescription.TextFormatted = UIHelper.GetBoldPartString("ShortDescription: ", modelItem.ShortDescription);
						menuItemHolder.TextViewMealItemLongDescription.TextFormatted = UIHelper.GetBoldPartString("LongDescription: ", modelItem.LongDescription);
						menuItemHolder.TextViewMealItemPrice.TextFormatted = UIHelper.GetBoldPartString("Price: ", modelItem.Price + " €");
						menuItemHolder.RadioButtonIsAvailable.Checked = modelItem.IsAvailable;
						break;
					}
				case MealRequestsMonitorMenuCategoryItemViewHolder categoryItemHolder:
					{
						categoryItemHolder.TextViewMealCategoryItemTitle.Text = modelItem.Title;
						break;
					}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			switch (viewType)
			{
				case Resource.Layout.holder_meal_request_monitor_menu_category_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new MealRequestsMonitorMenuCategoryItemViewHolder(itemView);
					}
				case Resource.Layout.holder_meal_request_monitor_menu_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new MealRequestsMonitorMenuItemViewHolder(itemView);
					}
				default:
					return null;
			}
		}

		public override int GetItemViewType(int position)
		{
			MealMenuItemFlatModel modelItem = this.MealRequestsModels[position];
			return modelItem.IsCategory ? Resource.Layout.holder_meal_request_monitor_menu_category_item : Resource.Layout.holder_meal_request_monitor_menu_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			switch (holder)
			{
				case MealRequestsMonitorMenuItemViewHolder menuItemHolder:
					{
						menuItemHolder.DisposeSubscriptions();
						base.OnViewRecycled(holder);
						break;
					}
			}
		}

		protected override void Dispose(bool disposing)
		{
			this.MealRequestsModels = null;
			this.MealRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}