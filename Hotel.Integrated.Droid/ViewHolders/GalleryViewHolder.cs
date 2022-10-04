using System;
using Android.Runtime;
using Android.Views;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
    public class GalleryViewHolder : CommonViewHolder
    {

		public GalleryViewHolder(View itemView) : base(itemView)
        {
                     
        }

        public GalleryViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {

        }
        
		public override int getImageId()
        {
            return Resource.Id.gallery_imageView;
        }

        public void DisposeSubscriptions()
        {
            try
            {
                ImageService.Instance.CancelWorkForView(this.Image);
                this.Image.SetImageDrawable(null);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}