using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Adapters
{
	public class BreakfastRequestCategoryItemsAdapter : RecyclerView.Adapter
	{
		private List<BreakfastMenuItemFlatModel> BreakfastCategoryItemsModels;
		private string ModelVersion;
		private View.IOnClickListener ItemClickListener { get; set; }

		public BreakfastRequestCategoryItemsAdapter(List<BreakfastMenuItemFlatModel> models, string modelVersion, View.IOnClickListener clickListener)
		{
			this.BreakfastCategoryItemsModels = models;
			this.ModelVersion = modelVersion;
			this.ItemClickListener = clickListener;
		}

		public BreakfastRequestCategoryItemsAdapter()
		{
		}

		public BreakfastRequestCategoryItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetModel(List<BreakfastMenuItemFlatModel> models)
		{
			this.BreakfastCategoryItemsModels = models;
		}

		public void SetModelVersion(string version)
		{
			this.ModelVersion = version;
		}

		public List<BreakfastMenuItemFlatModel> GetModel()
		{
			return this.BreakfastCategoryItemsModels;
		}

		public override int ItemCount => (int)Math.Ceiling((decimal)BreakfastCategoryItemsModels.Count / 2);

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (holder is BreakfastRequestCategoryItemsViewHolder itemHolder)
			{
				int itemOneIndex = position * 2;
				int itemTwoIndex = itemOneIndex + 1;

				BreakfastMenuItemFlatModel modelOneItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemOneIndex] : null;
				BreakfastMenuItemFlatModel modelTwoItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemTwoIndex] : null;

				if (modelOneItem != null)
				{
					itemHolder.ImageViewOne.Tag = modelOneItem.Id.ToString();
					itemHolder.CategoryItemTitleTextViewOne.Text = modelOneItem.Title;
					SetImageOne(itemHolder, modelOneItem.Image, modelOneItem.Id);
				}

				if (modelTwoItem != null)
				{
					itemHolder.ImageViewTwo.Tag = modelTwoItem.Id.ToString();
					itemHolder.CategoryItemTitleTextViewTwo.Text = modelTwoItem.Title;
					SetImageTwo(itemHolder, modelTwoItem.Image, modelTwoItem.Id);
				}

				itemHolder.SetClickListener(this.ItemClickListener);
				itemHolder.BindSubscriptions();
			}
		}

		private void SetImageOne(BreakfastRequestCategoryItemsViewHolder itemHolder, string imageName, string id)
		{
			Task.Run(async () =>
			{
				try
				{
					var drawableOne = await ImageService.Instance
						 .LoadUrl(Urls.GetBreakfastImageUrl(imageName))
						 .Retry(3)
						 .FadeAnimation(true)
						 .AsBitmapDrawableAsync();

					if (drawableOne != null && itemHolder?.ImageViewOne?.Tag?.ToString() == id)
						itemHolder.ImageViewOne.SetImageDrawable(drawableOne);

				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		private void SetImageTwo(BreakfastRequestCategoryItemsViewHolder itemHolder, string imageName, string title)
		{
			Task.Run(async () =>
			{
				try
				{
					var drawableTwo = await ImageService.Instance
						 .LoadUrl(Urls.GetBreakfastImageUrl(imageName))
						 .Retry(3)
						 .FadeAnimation(true)
						 .AsBitmapDrawableAsync();

					if (drawableTwo != null && itemHolder?.ImageViewTwo?.Tag?.ToString() == title)
						itemHolder.ImageViewTwo.SetImageDrawable(drawableTwo);

				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new BreakfastRequestCategoryItemsViewHolder(itemView, this.ItemClickListener);
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as BreakfastRequestCategoryItemsViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.ItemClickListener = null;
			base.Dispose(disposing);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_breakfast_request_category_items;
		}

		public string GetModelVersion()
		{
			return this.ModelVersion;
		}
	}
}