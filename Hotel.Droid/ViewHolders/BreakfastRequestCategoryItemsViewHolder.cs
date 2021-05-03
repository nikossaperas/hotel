using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using Framework.Common;
using System.Threading;
using Android.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using AndroidX.AppCompat.Widget;

namespace Hotel.Droid.ViewHolders
{
	public class BreakfastRequestCategoryItemsViewHolder : RecyclerView.ViewHolder
	{
		public AppCompatImageView ImageViewOne { get; private set; }
		public AppCompatImageView ImageViewTwo { get; private set; }
		public TextView CategoryItemTitleTextViewOne { get; private set; }
		public TextView CategoryItemTitleTextViewTwo { get; private set; }
		private View.IOnClickListener ItemClickListener { get; set; }
		private IDisposable ItemOneClickObservable { get; set; }
		private IDisposable ItemTwoClickObservable { get; set; }

		public BreakfastRequestCategoryItemsViewHolder(View itemView, View.IOnClickListener clickListener) : base(itemView)
		{
			this.ImageViewOne = itemView.FindViewById<AppCompatImageView>(Resource.Id.breakfast_request_category_item_one_imageview);
			this.ImageViewTwo = itemView.FindViewById<AppCompatImageView>(Resource.Id.breakfast_request_category_item_two_imageview);
			this.CategoryItemTitleTextViewOne = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_category_item_one_textview);
			this.CategoryItemTitleTextViewTwo = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_category_item_two_textview);
			this.ItemClickListener = clickListener;
		}

		public void SetClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = this.ItemClickListener ?? clickListener;
		}

		public void BindSubscriptions()
		{
			ItemOneClickObservable?.Dispose();
			ItemOneClickObservable = Observable.FromEventPattern(
					handler => this.ImageViewOne.Click += handler,
					handler => this.ImageViewOne.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					this.ItemClickListener?.OnClick(obj.Sender as View);
				});

			ItemTwoClickObservable?.Dispose();
			ItemTwoClickObservable = Observable.FromEventPattern(
					handler => this.ImageViewTwo.Click += handler,
					handler => this.ImageViewTwo.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					this.ItemClickListener?.OnClick(obj.Sender as View);
				});
		}

		public void DisposeSubscriptions()
		{
			ItemOneClickObservable?.Dispose();
			ItemTwoClickObservable?.Dispose();

			this.ItemClickListener = null;
			
			try
			{
				ImageService.Instance.CancelWorkForView(this.ImageViewOne);
				ImageService.Instance.CancelWorkForView(this.ImageViewTwo);

				this.ImageViewOne.Tag = null;
				this.ImageViewTwo.Tag = null;

				this.ImageViewOne.SetImageDrawable(null);
				this.ImageViewTwo.SetImageDrawable(null);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}
	}
}