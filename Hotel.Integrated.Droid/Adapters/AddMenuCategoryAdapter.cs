using System;
using System.Collections.Generic;
using System.Linq;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.ViewHolders;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class AddMenuCategoryAdapter : RecyclerView.Adapter, IHotelAdapter, IItemTouchHelperAdapter
	{
		private List<MenuCategoryModel> categoriesModel;
		private IOnStartDragListener dragListener;
		private View.IOnClickListener clickListener;

		public AddMenuCategoryAdapter(List<MenuCategoryModel> categories, IOnStartDragListener onDragListener, View.IOnClickListener onClickListener = null)
		{
			this.categoriesModel = categories;
			this.dragListener = onDragListener;
			this.clickListener = onClickListener;
		}

		public AddMenuCategoryAdapter()
		{

		}

		public AddMenuCategoryAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public List<MenuCategoryModel> GetModel()
		{
			return this.categoriesModel;
		}

		public void SetModel(List<MenuCategoryModel> model)
		{
			this.categoriesModel = model;
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			MenuCategoryModel modelItem = this.categoriesModel[position];

			if (holder is AddMenuCategoryViewHolder itemHolder)
			{
				itemHolder.CategoryNameTextView.Text = modelItem.Name;
				itemHolder.ItemView.Tag = modelItem.Id;
				itemHolder.CategoryOrderTextView.Text = (modelItem.Order + 1).ToString();

				itemHolder.SetMenuCategoryLongClickListener(this.dragListener);
				itemHolder.SetMenuCategoryClickListener(this.clickListener);
				itemHolder.BindSubscriptions();
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View orderItemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new AddMenuCategoryViewHolder(orderItemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_add_menu_category;
		}

		public override int ItemCount => this.categoriesModel == null ? 0 : this.categoriesModel.Count;

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as AddMenuCategoryViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		public void Destroy()
		{
			this.categoriesModel = null;
			this.dragListener = null;
		}

		public bool OnItemMove(int fromPosition, int toPosition)
		{
			var fromItem = this.categoriesModel.FirstOrDefault(item => item.Order == fromPosition);
			var toItem = this.categoriesModel.FirstOrDefault(item => item.Order == toPosition);

			if (fromItem == null || toItem == null)
				return false;

			var toOrder = toItem.Order;
			var fromOrder = fromItem.Order;

			fromItem.Order = toOrder;
			toItem.Order = fromOrder;

			this.categoriesModel[fromOrder] = toItem;
			this.categoriesModel[toOrder] = fromItem;

			NotifyDataSetChanged();

			return true;
		}

		public void OnItemDismiss(int position)
		{
			this.categoriesModel.RemoveAt(position);

			for (int i = 0; i < this.categoriesModel.Count; i++)
			{
				this.categoriesModel[i].Order = i;
			}

			NotifyDataSetChanged();
		}
	}
}