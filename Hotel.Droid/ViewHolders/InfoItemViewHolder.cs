using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Framework.Common;
using Hotel.Droid.Activities;

namespace Hotel.Droid.ViewHolders
{
	public class InfoItemViewHolder : RecyclerView.ViewHolder
	{
		public AppCompatImageView Image { get; private set; }
		public TextView Title { get; set; }
		public TextView DescriptionText { get; set; }
		public TextView More { get; set; }
        public AppCompatImageView Share { get; set; }

		private InfoTypeActivity.InfoItemClickListener InfoItemClickListener;
        private InfoTypeActivity.InfoItemShareClickListener InfoItemShareClickListener;
        private IDisposable clickObservable;
        private IDisposable clickShareObservable;

		public InfoItemViewHolder(View itemView, InfoTypeActivity.InfoItemClickListener infoItemClickListener, InfoTypeActivity.InfoItemShareClickListener infoItemShareClickListener) : base(itemView)
		{
			Image = itemView.FindViewById<AppCompatImageView>(Resource.Id.info_item_imageView_thumb);
			Title = itemView.FindViewById<TextView>(Resource.Id.info_item_title_textView);
			DescriptionText = itemView.FindViewById<TextView>(Resource.Id.info_item_text_textView);
			More = itemView.FindViewById<TextView>(Resource.Id.textview_info_item_more);
            Share = itemView.FindViewById<AppCompatImageView>(Resource.Id.info_item_imageView_share);
            this.InfoItemClickListener = infoItemClickListener;
            this.InfoItemShareClickListener = infoItemShareClickListener;
        }

		public InfoItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}
		

		public void BindSubscriptions()
		{
            this.clickObservable?.Dispose();
            this.clickObservable = Observable.FromEventPattern(
				handler => this.More.Click += handler,
				handler => this.More.Click -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) => {

					this.InfoItemClickListener?.OnClick(obj.Sender as View);

				});

            this.clickShareObservable?.Dispose();
            this.clickShareObservable = Observable.FromEventPattern(
                    handler => this.Share.Click += handler,
                    handler => this.Share.Click -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) => {

                    this.InfoItemShareClickListener?.OnClick(obj.Sender as View);

                });
        }
        

        public void DisposeSubscriptions()
		{
			this.clickObservable?.Dispose();
            this.clickShareObservable?.Dispose();
            this.InfoItemClickListener = null;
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

