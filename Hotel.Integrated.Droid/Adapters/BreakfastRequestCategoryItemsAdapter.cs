using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Helpers;
using Framework.Models;
using Hotel.Integrated.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;
using Android.Graphics;
using AndroidX.Core.Content;
using Xamarin.Essentials;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Interfaces;
using Framework.Common;
using System.Linq;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class BreakfastRequestCategoryItemsAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<BreakfastMenuItemFlatModel> BreakfastCategoryItemsModels;
		private string MenuVersion;
		private View.IOnClickListener ItemClickListener { get; set; }

		public BreakfastRequestCategoryItemsAdapter(List<BreakfastMenuItemFlatModel> models, string menuVersion)
		{
			this.BreakfastCategoryItemsModels = models;
			this.MenuVersion = menuVersion;
		}

		public BreakfastRequestCategoryItemsAdapter()
		{

		}

		public BreakfastRequestCategoryItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public List<BreakfastMenuItemFlatModel> GetModel()
		{
			return this.BreakfastCategoryItemsModels;
		}

		public override int ItemCount => BreakfastCategoryItemsModels == null ? 0 : (int)Math.Ceiling((decimal)BreakfastCategoryItemsModels.Count / 2);

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			if (holder is BreakfastRequestCategoryItemsViewHolder itemHolder)
			{
				int itemOneIndex = position * 2;
				int itemTwoIndex = itemOneIndex + 1;

				BreakfastMenuItemFlatModel modelOneItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemOneIndex] : null;
				BreakfastMenuItemFlatModel modelTwoItem = itemTwoIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemTwoIndex] : null;

				if (modelOneItem != null)
				{
					itemHolder.ImageViewOne.Tag = modelOneItem.Id.ToString();
					itemHolder.CategoryItemTitleTextViewOne.Text = modelOneItem.Title;

					if (modelOneItem.IsAvailable)
					{
						itemHolder.CategoryItemTitleTextViewOne.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.CategoryItemTitleTextViewOne.Context, Resource.Color.colorPrimaryDark)));
					}
					else
					{
						itemHolder.CategoryItemTitleTextViewOne.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.CategoryItemTitleTextViewOne.Context, Resource.Color.colorPrimaryLight)));
					}

					itemHolder.ImageViewOne.SetImageDrawable(null);
					SetImageOne(itemHolder, modelOneItem.Image, modelOneItem.Id, modelOneItem.IsAvailable);
				}
				else
				{
					itemHolder.ImageViewOne.Tag = null;
					itemHolder.CategoryItemTitleTextViewOne.Text = string.Empty;
					itemHolder.ImageViewOne.SetImageDrawable(null);
				}

				if (modelTwoItem != null)
				{
					itemHolder.ImageViewTwo.Tag = modelTwoItem.Id.ToString();
					itemHolder.CategoryItemTitleTextViewTwo.Text = modelTwoItem.Title;

					if (modelTwoItem.IsAvailable)
					{
						itemHolder.CategoryItemTitleTextViewTwo.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.CategoryItemTitleTextViewTwo.Context, Resource.Color.colorPrimaryDark)));
					}
					else
					{
						itemHolder.CategoryItemTitleTextViewTwo.SetTextColor(new Color(ContextCompat.GetColor(itemHolder.CategoryItemTitleTextViewTwo.Context, Resource.Color.colorPrimaryLight)));
					}

					itemHolder.ImageViewTwo.SetImageDrawable(null);
					SetImageTwo(itemHolder, modelTwoItem.Image, modelTwoItem.Id, modelTwoItem.IsAvailable);
				}
				else
				{
					itemHolder.ImageViewTwo.Tag = null;
					itemHolder.CategoryItemTitleTextViewTwo.Text = string.Empty;
					itemHolder.ImageViewTwo.SetImageDrawable(null);
				}

				itemHolder.SetItemClickListener(this.ItemClickListener);
				itemHolder.BindSubscriptions();
			}
		}

		private void SetImageOne(BreakfastRequestCategoryItemsViewHolder itemHolder, string imageName, string id, bool isAvailable)
		{
			Task.Run(async () =>
			{
				try
				{
					var imagePixelsWidth = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 132);
					var imagePixelsHeight = imagePixelsWidth;

					var drawableOne = await ImageService.Instance
						 .LoadUrl(Urls.GetBreakfastImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
						 .DownSample(imagePixelsWidth, imagePixelsHeight)
						 .Retry(Constants.ImageRetryAttempts)
						 .AsBitmapDrawableAsync();

					Bitmap blackAndWhiteBitmap = null;
					if (!isAvailable)
						blackAndWhiteBitmap = UIHelper.CovertBitmapToGrayscale(drawableOne.Bitmap);

					if (itemHolder?.ImageViewOne?.Tag?.ToString() == id)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (isAvailable)
							{
								itemHolder.ImageViewOne.SetImageDrawable(drawableOne);
							}
							else
							{
								itemHolder.ImageViewOne.SetImageBitmap(blackAndWhiteBitmap);
							}
						});
					}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		private void SetImageTwo(BreakfastRequestCategoryItemsViewHolder itemHolder, string imageName, string id, bool isAvailable)
		{
			Task.Run(async () =>
			{
				try
				{
					var imagePixelsWidth = DroidUtils.GetPixelsFromDP(itemHolder.ImageViewOne.Context, 132);
					var imagePixelsHeight = imagePixelsWidth;

					var drawableTwo = await ImageService.Instance
						 .LoadUrl(Urls.GetBreakfastImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
						 .DownSample(imagePixelsWidth, imagePixelsHeight)
						 .Retry(Constants.ImageRetryAttempts)
						 .AsBitmapDrawableAsync();

					Bitmap blackAndWhiteBitmap = null;
					if (!isAvailable)
						blackAndWhiteBitmap = UIHelper.CovertBitmapToGrayscale(drawableTwo.Bitmap);

					if (itemHolder?.ImageViewTwo?.Tag?.ToString() == id)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (isAvailable)
							{
								itemHolder.ImageViewTwo.SetImageDrawable(drawableTwo);
							}
							else
							{
								itemHolder.ImageViewTwo.SetImageBitmap(blackAndWhiteBitmap);
							}
						});
					}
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

		public void SetModel(List<BreakfastMenuItemFlatModel> models, string menuVersion)
		{
			this.BreakfastCategoryItemsModels = models;
			this.MenuVersion = menuVersion;
		}

		public void SetItemClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = clickListener;
		}

		public string GetMenuVersion()
		{
			return this.MenuVersion;
		}

		public string GetCategoryVersion()
		{
			return this.BreakfastCategoryItemsModels.FirstOrDefault()?.CategoryVersion ?? string.Empty;
		}

		public void Destroy()
		{
			this.ItemClickListener = null;
		}
	}
}