using Android.Views;
using AndroidX.RecyclerView.Widget;
using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using Framework.Common;
using System.Threading;
using Android.Widget;
using FFImageLoading;
using Microsoft.AppCenter.Crashes;
using Google.Android.Material.FloatingActionButton;

namespace Hotel.Droid.ViewHolders
{
	public class BreakfastRequestCategoryItemsViewHolder : RecyclerView.ViewHolder
	{
		public FloatingActionButton FloatActionButtonOne { get; private set; }
		public FloatingActionButton FloatActionButtonTwo { get; private set; }
		public TextView CategoryItemTitleTextViewOne { get; private set; }
		public TextView CategoryItemTitleTextViewTwo { get; private set; }
		private View.IOnClickListener ItemClickListener { get; set; }
		private IDisposable ItemOneClickObservable { get; set; }
		private IDisposable ItemTwoClickObservable { get; set; }

		public BreakfastRequestCategoryItemsViewHolder(View itemView, View.IOnClickListener clickListener) : base(itemView)
		{
			this.FloatActionButtonOne = itemView.FindViewById<FloatingActionButton>(Resource.Id.breakfast_request_category_item_one_fab);
			this.FloatActionButtonTwo = itemView.FindViewById<FloatingActionButton>(Resource.Id.breakfast_request_category_item_two_fab);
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
					handler => this.FloatActionButtonOne.Click += handler,
					handler => this.FloatActionButtonOne.Click -= handler)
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
					handler => this.FloatActionButtonTwo.Click += handler,
					handler => this.FloatActionButtonTwo.Click -= handler)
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
				ImageService.Instance.CancelWorkForView(this.FloatActionButtonOne);
				ImageService.Instance.CancelWorkForView(this.FloatActionButtonTwo);

				this.FloatActionButtonOne.Tag = null;
				this.FloatActionButtonTwo.Tag = null;

				this.FloatActionButtonOne.SetImageDrawable(null);
				this.FloatActionButtonTwo.SetImageDrawable(null);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}
	}
}