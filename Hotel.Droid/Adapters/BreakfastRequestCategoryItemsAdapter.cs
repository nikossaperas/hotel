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

		public override int ItemCount => BreakfastCategoryItemsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (holder is BreakfastRequestCategoryItemsViewHolder itemHolder)
			{
				int itemOneIndex = position * 2;
				int itemTwoIindex = itemOneIndex + 1;

				BreakfastMenuItemFlatModel modelOneItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemOneIndex] : null;
				BreakfastMenuItemFlatModel modelTwoItem = itemTwoIindex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemTwoIindex] : null;

				if (modelOneItem != null)
				{
					itemHolder.FloatActionButtonOne.Tag = modelOneItem.Id.ToString();
					itemHolder.CategoryItemTitleTextViewOne.Text = modelOneItem.Title;
				}

				if (modelTwoItem != null)
				{
					itemHolder.FloatActionButtonTwo.Tag = modelTwoItem.Id.ToString();
					itemHolder.CategoryItemTitleTextViewTwo.Text = modelTwoItem.Title;
				}

				SetImageOneOnFab(itemHolder, modelOneItem.Image, modelOneItem.Id);
				SetImageTwoOnFab(itemHolder, modelTwoItem.Image, modelTwoItem.Id);

				itemHolder.SetClickListener(this.ItemClickListener);
				itemHolder.BindSubscriptions();
			}
		}

		private void SetImageOneOnFab(BreakfastRequestCategoryItemsViewHolder itemHolder, string imageName, string id)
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

					if (drawableOne != null && itemHolder?.FloatActionButtonOne?.Tag?.ToString() == id)
						itemHolder.FloatActionButtonOne.SetImageDrawable(drawableOne);

				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		private void SetImageTwoOnFab(BreakfastRequestCategoryItemsViewHolder itemHolder, string imageName, string id)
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

					if (drawableTwo != null && itemHolder?.FloatActionButtonTwo?.Tag?.ToString() == id)
						itemHolder.FloatActionButtonTwo.SetImageDrawable(drawableTwo);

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