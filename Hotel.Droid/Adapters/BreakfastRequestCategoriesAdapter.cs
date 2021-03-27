using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class BreakfastRequestCategoriesAdapter : RecyclerView.Adapter
	{
		private List<BreakfastMenuItemFlatModel> BreakfastCategoriesModels;
		private string ModelVersion;
		private View.IOnClickListener ItemClickListener { get; set; }

		public BreakfastRequestCategoriesAdapter(List<BreakfastMenuItemFlatModel> models, string modelVersion, View.IOnClickListener clickListener)
		{
			this.BreakfastCategoriesModels = models;
			this.ModelVersion = modelVersion;
			this.ItemClickListener = clickListener;
		}

		public BreakfastRequestCategoriesAdapter()
		{
		}

		public BreakfastRequestCategoriesAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetModel(List<BreakfastMenuItemFlatModel> models)
		{
			this.BreakfastCategoriesModels = models;
		}

		public void SetModelVersion(string version)
		{
			this.ModelVersion = version;
		}

		public List<BreakfastMenuItemFlatModel> GetModel()
		{
			return this.BreakfastCategoriesModels;
		}

		public string GetModelVersion()
		{
			return this.ModelVersion;
		}

		public override int ItemCount => BreakfastCategoriesModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (holder is BreakfastRequestCategoryViewHolder itemHolder)
			{
				BreakfastMenuItemFlatModel modelItem = this.BreakfastCategoriesModels[position];
				itemHolder.CategoryTitleTextView.Text = modelItem.Title;
				itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;

				switch (modelItem.Title.Replace(" ","").Trim())
				{
					case nameof(BreakfastMenuCategory.Beverages):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Beverages);
							break;
						}
					case nameof(BreakfastMenuCategory.ColdCuts):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Cold_Cuts);
							break;
						}
					case nameof(BreakfastMenuCategory.Dairy):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Dairy);
							break;
						}
					case nameof(BreakfastMenuCategory.Eggs):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Eggs);
							break;
						}
					case nameof(BreakfastMenuCategory.Fruits):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Fruits);
							break;
						}
					case nameof(BreakfastMenuCategory.Pastries):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Pastries);
							break;
						}
					case nameof(BreakfastMenuCategory.Savory):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Savory);
							break;
						}
					case nameof(BreakfastMenuCategory.Serials):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Serials);
							break;
						}
					case nameof(BreakfastMenuCategory.Spreads):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Spreads);
							break;
						}
					case nameof(BreakfastMenuCategory.Sweets):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Sweets);
							break;
						}
				}

				itemHolder.SetClickListener(this.ItemClickListener);
				itemHolder.BindSubscriptions();
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new BreakfastRequestCategoryViewHolder(itemView, this.ItemClickListener);
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as BreakfastRequestCategoryViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.ItemClickListener = null;
			base.Dispose(disposing);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_breakfast_request_category;
		}
	}
}