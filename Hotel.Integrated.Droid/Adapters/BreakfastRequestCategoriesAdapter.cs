using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.ViewHolders;
using Framework.Helpers;
using System.Threading.Tasks;
using FFImageLoading;
using Hotel.Integrated.Droid.Helpers;
using Framework.Common;
using Xamarin.Essentials;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class BreakfastRequestCategoriesAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<BreakfastMenuItemFlatModel> BreakfastCategoriesModels;
		private string MenuVersion;
		private View.IOnClickListener ItemClickListener { get; set; }

		public BreakfastRequestCategoriesAdapter(List<BreakfastMenuItemFlatModel> models, string modelVersion)
		{
			this.BreakfastCategoriesModels = models;
			this.MenuVersion = modelVersion;
		}

		public BreakfastRequestCategoriesAdapter()
		{

		}

		public BreakfastRequestCategoriesAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetModel(List<BreakfastMenuItemFlatModel> models, string version)
		{
			this.BreakfastCategoriesModels = models;
			this.MenuVersion = version;
		}

		public void SetItemClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = clickListener;
		}

		public List<BreakfastMenuItemFlatModel> GetModel()
		{
			return this.BreakfastCategoriesModels;
		}

		public string GetMemuVersion()
		{
			return this.MenuVersion;
		}

		public override int ItemCount => this.BreakfastCategoriesModels == null ? 0 : this.BreakfastCategoriesModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (holder is BreakfastRequestCategoryViewHolder itemHolder)
			{
				BreakfastMenuItemFlatModel modelItem = this.BreakfastCategoriesModels[position];
				itemHolder.CategoryTitleTextView.Text = modelItem.Title;
				itemHolder.ConstraintItemWrapper.Tag = modelItem.Id;

				string categoryFileName = Utils.GetImageFileNameFromTitle(modelItem.Title);

				itemHolder.Image.SetImageDrawable(null);

				switch (categoryFileName)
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
					case nameof(BreakfastMenuCategory.Cereals):
						{
							itemHolder.Image.SetImageResource(Resource.Drawable.Cereals);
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
					default:
						{
							SetImageView(itemHolder, categoryFileName, modelItem.Id);
							break;
						}
				}

				itemHolder.SetItemClickListener(this.ItemClickListener);
				itemHolder.BindSubscriptions();
			}
		}

		private void SetImageView(BreakfastRequestCategoryViewHolder itemHolder, string categoryFileName, string id)
		{
			var imagePixelsHeight = DroidUtils.GetPixelsFromDP(itemHolder.Image.Context, 180);
			var imagePixelsWidth = 0;

			Task.Run(async () =>
			{
				var drawable = await ImageService.Instance
				 .LoadUrl(Urls.GetBreakfastImageUrl(categoryFileName, imagePixelsWidth, imagePixelsHeight))
				 .DownSample(imagePixelsWidth, imagePixelsHeight)
				 .Retry(Constants.ImageRetryAttempts)
				 .AsBitmapDrawableAsync();

				if (itemHolder?.ConstraintItemWrapper?.Tag?.ToString() == id)
				{
					MainThread.BeginInvokeOnMainThread(() =>
					{
						itemHolder.Image.SetImageDrawable(drawable);
					});
				}
			});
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

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_breakfast_request_category;
		}

		public void Destroy()
		{
			this.ItemClickListener = null;
			this.BreakfastCategoriesModels = null;
			this.MenuVersion = null;
		}
	}
}