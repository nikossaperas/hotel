using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Runtime;
using Android.Views;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Hotel.Integrated.Droid.ViewHolders;
using Framework.Common;
using Framework.Helpers;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class CarouselAdapter : RecyclerView.Adapter
	{
		private List<string> images;
		private CarouselItemClickListener carouselItemClickListener;

		public CarouselAdapter(List<string> images, CarouselItemClickListener listener)
		{
			this.images = images;
			this.carouselItemClickListener = listener;
		}

		public CarouselAdapter()
		{

		}

		public CarouselAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public override int ItemCount => this.images == null ? 0 : this.images.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			string imageName = this.images[position];

			if (holder is CarouselViewHolder carouselHolder)
			{
				if (carouselHolder.Image.LayoutParameters is ConstraintLayout.LayoutParams layoutParams)
				{
					layoutParams.DimensionRatio = UIHelper.GetDimensionRatio(imageName);
				}

				carouselHolder.Image.SetImageResource(Resource.Drawable.loading);

				int imagePixelsWidth = holder.ItemView.Context.Resources.DisplayMetrics.WidthPixels;

				Task.Run(async () =>
				{
					try
					{
						await ImageService.Instance
							.LoadUrl(Urls.GetHouseImageUrl(imageName, 100, imagePixelsWidth, 0))
							.DownSample(width: imagePixelsWidth)
							.Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Home.ToString(), imageName); })
							.Retry(3)
							.CacheKey(imageName)
							.FadeAnimation(true)
							.IntoAsync(carouselHolder.Image);
					}
					catch (Exception ex)
					{
						Crashes.TrackError(ex);
					}
				});

				carouselHolder.SetCarouselItemClickListener(this.carouselItemClickListener);
				carouselHolder.BindSubscriptions();
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new CarouselViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_carousel;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			CarouselViewHolder carouselHolder = holder as CarouselViewHolder;
			carouselHolder?.Image?.SetImageDrawable(null);
			carouselHolder?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}
	}
}