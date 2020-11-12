using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Runtime;
using Android.Views;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Framework.Common;
using Hotel.Droid.Fragments;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.ViewHolders
{
	public class CarouselViewHolder : CommonViewHolder
    {
		private IDisposable itemViewClickSubscription;
		private CarouselItemClickListener CarouselItemClickListener;
		
		public CarouselViewHolder(View itemView) : base(itemView)
		{
			
		}

		public void BindSubscriptions()
		{
			this.itemViewClickSubscription = Observable.FromEventPattern(
					handler => base.ItemView.Click += handler,
					handler => base.ItemView.Click -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) => {
					this.CarouselItemClickListener.OnClick(obj.Sender as View);
				});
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
			this.itemViewClickSubscription?.Dispose();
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