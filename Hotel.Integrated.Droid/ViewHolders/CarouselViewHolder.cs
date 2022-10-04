using System;
using Android.Runtime;
using Android.Views;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Hotel.Integrated.Droid.Listeners;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class CarouselViewHolder : CommonViewHolder
    {	
		private CarouselItemClickListener CarouselItemClickListener;
		
		public CarouselViewHolder(View itemView) : base(itemView)
		{
			
		}

		public void BindSubscriptions()
		{
			base.ItemView.Click -= ItemView_Click;
			base.ItemView.Click += ItemView_Click;
		}

		private void ItemView_Click(object sender, EventArgs e)
		{
			this.CarouselItemClickListener.OnClick(sender as View);
		}

		public void SetCarouselItemClickListener(CarouselItemClickListener clickListener)
		{
			this.CarouselItemClickListener = clickListener;
		}

        public CarouselViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }
        
		public override int getImageId()
        {
            return Resource.Id.carousel_imageView;
        }

		public void DisposeSubscriptions()
		{	
			base.ItemView.Click -= ItemView_Click;

			this.CarouselItemClickListener = null;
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