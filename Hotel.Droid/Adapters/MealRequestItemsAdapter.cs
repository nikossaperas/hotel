using System;
using System.Collections.Generic;
using Android.Graphics;
using Android.Runtime;
using Android.Views;
using AndroidX.Core.Content;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Interfaces;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class MealRequestItemsAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<MealMenuItemFlatModel> MealItemModels;
		private string ModelVersion;
		private View.IOnClickListener ItemClickListener { get; set; }

		public MealRequestItemsAdapter(List<MealMenuItemFlatModel> models, string modelVersion)
		{
			this.MealItemModels = models;
			this.ModelVersion = modelVersion;			
		}

		public MealRequestItemsAdapter()
		{
		}

		public MealRequestItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetItemClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = clickListener;
		}

		public void SetModel(List<MealMenuItemFlatModel> models)
		{
			this.MealItemModels = models;
		}

		public void SetModelVersion(string version)
		{
			this.ModelVersion = version;
		}

		public List<MealMenuItemFlatModel> GetModel()
		{
			return this.MealItemModels;
		}

		public string GetModelVersion()
		{
			return this.ModelVersion;
		}

		public override int ItemCount => this.MealItemModels == null ? 0 : this.MealItemModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (position == 0)
			{

			}
			else
			{
				MealMenuItemFlatModel modelItem = this.MealItemModels[position];

				if (modelItem.IsCategory && holder is MealRequestCategoryItemViewHolder categoryItemHolder)
				{
					categoryItemHolder.TextViewCategoryTitle.Text = modelItem.Title;
				}
				else if (holder is MealRequestItemViewHolder itemHolder)
				{
					itemHolder.TextViewMealItemTitle.Text = modelItem.Title;
					itemHolder.TextViewMealItemShortDescription.Text = modelItem.ShortDescription;
					itemHolder.TextViewMealItemPrice.Text = modelItem.Price + " €";
					itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;
					itemHolder.SetItemClickListener(this.ItemClickListener);
					itemHolder.BindSubscriptions();

					if (modelItem.IsAvailable)
					{
						itemHolder.TextViewMealItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewMealItemTitle.Context, Resource.Color.colorPrimaryDark)));
						itemHolder.TextViewMealItemPrice.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewMealItemPrice.Context, Resource.Color.colorPrimaryDark)));
					}
					else
					{
						itemHolder.TextViewMealItemTitle.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewMealItemTitle.Context, Resource.Color.colorPrimaryLight)));
						itemHolder.TextViewMealItemPrice.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.TextViewMealItemPrice.Context, Resource.Color.colorPrimaryLight)));
					}
				}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			switch (viewType)
			{
				case Resource.Layout.holder_meal_request_header_item:
					{
						View headerView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new MealRequestHeaderViewHolder(headerView);
					}
				case Resource.Layout.holder_meal_request_category_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new MealRequestCategoryItemViewHolder(itemView);
					}
				case Resource.Layout.holder_meal_request_item:
					{
						View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
						return new MealRequestItemViewHolder(itemView);
					}
				default:
					{
						return null;
					}
			}
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as BreakfastRequestCategoryViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}		

		public override int GetItemViewType(int position)
		{
			if (position == 0)
			{
				return Resource.Layout.holder_meal_request_header_item;
			}
			else
			{
				MealMenuItemFlatModel modelItem = this.MealItemModels[position];
				return modelItem.IsCategory ? Resource.Layout.holder_meal_request_category_item : Resource.Layout.holder_meal_request_item;
			}
		}

		public void Destroy()
		{
			this.ItemClickListener = null;
			this.MealItemModels = null;
			this.ModelVersion = null;
		}
	}
}