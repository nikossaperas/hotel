using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Interfaces;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class AddMenuCategoryAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<MenuCategoryModel> categoriesModel;

		public AddMenuCategoryAdapter(List<MenuCategoryModel> categories)
		{
			this.categoriesModel = categories;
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
				itemHolder.CategoryOrderTextView.Text = (modelItem.Order + 1).ToString();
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

		public void Destroy()
		{
			this.categoriesModel = null;
		}
	}
}