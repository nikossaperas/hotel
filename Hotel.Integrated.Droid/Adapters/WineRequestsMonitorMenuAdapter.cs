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
	public class WineRequestsMonitorMenuAdapter: RecyclerView.Adapter
	{
		private List<WineMenuItemFlatModel> WineRequestsModels;
		private WineRequestMonitorMenuItemClickListener WineRequestMonitorItemClickListener;

		public WineRequestsMonitorMenuAdapter(List<WineMenuItemFlatModel> models)
		{
			this.WineRequestsModels = models;
		}

		public WineRequestsMonitorMenuAdapter()
		{

		}

		public WineRequestsMonitorMenuAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public List<WineMenuItemFlatModel> GetModel()
		{
			return this.WineRequestsModels;
		}

		public void SetListener(WineRequestMonitorMenuItemClickListener modelItemClickListener)
		{
			this.WineRequestMonitorItemClickListener = modelItemClickListener;
		}

		public void SetModel(List<WineMenuItemFlatModel> models)
		{
			this.WineRequestsModels = models;
		}

		public void InsertModelItemOnTop(WineMenuItemFlatModel model)
		{
			this.WineRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, WineMenuItemFlatModel updatedModel)
		{
			this.WineRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.WineRequestsModels.RemoveAt(position);
		}

		public override int ItemCount => this.WineRequestsModels == null ? 0 : this.WineRequestsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			WineMenuItemFlatModel modelItem = this.WineRequestsModels[position];

			switch (holder)
			{
				case WineRequestsMonitorMenuItemViewHolder WineItemHolder:
					{
						WineItemHolder.SetItemClickListener(this.WineRequestMonitorItemClickListener);
						WineItemHolder.BindSubscriptions();

						WineItemHolder.TextViewWineItemTitle.TextFormatted = UIHelper.GetBoldPartString("Title: ", modelItem.Title);																
						WineItemHolder.RadioButtonIsAvailable.Checked = modelItem.IsAvailable;
						break;
					}
				case WineRequestsMonitorMenuCategoryItemViewHolder categoryItemHolder:
					{
						categoryItemHolder.TextViewWineCategoryItemTitle.Text = modelItem.Title;
						break;
					}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			switch (viewType)
			{
				case Resource.Layout.holder_wine_request_monitor_menu_category_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new WineRequestsMonitorMenuCategoryItemViewHolder(itemView);
					}
				case Resource.Layout.holder_wine_request_monitor_menu_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new WineRequestsMonitorMenuItemViewHolder(itemView);
					}
				default:
					return null;
			}
		}

		public override int GetItemViewType(int position)
		{
			WineMenuItemFlatModel modelItem = this.WineRequestsModels[position];
			return modelItem.IsCategory ? Resource.Layout.holder_wine_request_monitor_menu_category_item : Resource.Layout.holder_wine_request_monitor_menu_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			switch (holder)
			{
				case WineRequestsMonitorMenuItemViewHolder menuItemHolder:
					{
						menuItemHolder.DisposeSubscriptions();
						base.OnViewRecycled(holder);
						break;
					}
			}
		}

		protected override void Dispose(bool disposing)
		{
			this.WineRequestsModels = null;
			this.WineRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}

	}
}