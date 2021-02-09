using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Views;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Hotel.Droid.ViewHolders;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.Adapters
{
    public class GalleryAdapter : RecyclerView.Adapter
    {
        private List<string> images;

        public GalleryAdapter(List<string> images)
        {
            this.images = images;
        }

        public override int ItemCount => this.images.Count;

        public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
        {
            string imageName = this.images[position];

            if (holder is GalleryViewHolder galleryViewHolder)
            {
                if (galleryViewHolder.Image.LayoutParameters is ConstraintLayout.LayoutParams imageLayoutParams)
                {
                    imageLayoutParams.DimensionRatio = UIHelper.GetDimensionRatio(imageName);
                }

                galleryViewHolder.Image.SetImageDrawable(null);

                Task.Run(async () =>
                {
                    try
                    {
                        await ImageService.Instance
                            .LoadUrl(Urls.GetHouseImageUrl(imageName, 100, UIHelper.GetResizeImageWidth(imageName), UIHelper.GetResizeImageHeight(imageName)))
                            .Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Home.ToString(), imageName); })
                            .Retry(3)
                            .CacheKey(imageName)
                            .FadeAnimation(true)
                            .IntoAsync(galleryViewHolder.Image);
                    }
                    catch (Exception ex)
                    {
                        Crashes.TrackError(ex);
                    }
                });
            }
        }

        public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
        {
            View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
            return new GalleryViewHolder(itemView);
        }

        public override int GetItemViewType(int position)
        {
            return Resource.Layout.holder_gallery;
        }

        public override void OnViewRecycled(Java.Lang.Object holder)
        {
            GalleryViewHolder galleryViewHolder = holder as GalleryViewHolder;
            galleryViewHolder?.Image.SetImageDrawable(null);
            galleryViewHolder?.DisposeSubscriptions();
            base.OnViewRecycled(holder);
        }
    }
}