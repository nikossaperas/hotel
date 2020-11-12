using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Runtime;
using Android.Views;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Hotel.Droid.Fragments;
using Hotel.Droid.ViewHolders;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Helpers;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.Adapters
{
	public class CarouselAdapter : RecyclerView.Adapter
	{
		private List<string> Images;
		private CarouselItemClickListener CarouselItemClickListener;

		public CarouselAdapter(List<string> images, CarouselItemClickListener listener)
		{
			this.Images = images;
			this.CarouselItemClickListener = listener;
		}

		public CarouselAdapter()
		{

		}

		public CarouselAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public override int ItemCount => this.Images.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			string imageName = this.Images[position];

			if (holder is CarouselViewHolder carouselHolder)
			{
				if (carouselHolder.Image.LayoutParameters is ConstraintLayout.LayoutParams layoutParams)
				{
					layoutParams.DimensionRatio = UIHelper.GetDimensionRatio(imageName);
				}

				carouselHolder.Image.SetImageResource(Resource.Drawable.loading);

				_ = Task.Run(async () =>
				{
					try
					{
						await ImageService.Instance
							.LoadUrl(Urls.GetHouseImageUrl(imageName, 100, UIHelper.GetResizeImageWidth(imageName), UIHelper.GetResizeImageHeight(imageName)))
							.Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Home.ToString(), imageName); })
							.Retry(3)
							.CacheKey(imageName)
							.FadeAnimation(true)
							.IntoAsync(carouselHolder.Image);
					}
					catch (Exception)
					{

					}
				});

				carouselHolder.SetCarouselItemClickListener(this.CarouselItemClickListener);
				carouselHolder.BindSubscriptions();
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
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