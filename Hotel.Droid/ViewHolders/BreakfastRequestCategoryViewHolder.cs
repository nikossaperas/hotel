using Android.Views;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using Framework.Common;
using System.Threading;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Droid.ViewHolders
{
	public class BreakfastRequestCategoryViewHolder : RecyclerView.ViewHolder
	{
		public ConstraintLayout ConstraintItemWrapper { get; private set; }
		public AppCompatImageView Image { get; private set; }
		public TextView CategoryTitleTextView { get; private set; }
		private View.IOnClickListener ItemClickListener { get; set; }
		private IDisposable clickObservable;

		public BreakfastRequestCategoryViewHolder(View itemView, View.IOnClickListener clickListener) : base(itemView)
		{
			this.ConstraintItemWrapper = itemView.FindViewById<ConstraintLayout>(Resource.Id.breakfast_request_category_wrapper_constraintlayout);
			this.CategoryTitleTextView = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_category_title_textView);
			this.Image = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_breakfast_request_category_imageView);
			this.ItemClickListener = clickListener;
		}

		public void SetClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = this.ItemClickListener ?? clickListener;
		}

		public void BindSubscriptions()
		{
			clickObservable?.Dispose();
			clickObservable = Observable.FromEventPattern(
					handler => this.ConstraintItemWrapper.Click += handler,
					handler => this.ConstraintItemWrapper.Click -= handler)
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
			this.clickObservable?.Dispose();
			this.ItemClickListener = null;

			if (this.ConstraintItemWrapper != null)
				this.ConstraintItemWrapper.Tag = null;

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