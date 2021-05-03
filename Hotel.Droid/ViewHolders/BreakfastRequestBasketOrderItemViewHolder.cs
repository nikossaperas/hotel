using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Services;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Framework.Common;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.AppCompat.Widget;

namespace Hotel.Droid.ViewHolders
{
	public class BreakfastRequestBasketOrderItemViewHolder : RecyclerView.ViewHolder
	{
		private IDisposable clickObservable;
		public TextView TextViewOrderItemTitle { get; private set; }
		public TextView TextViewOrderItemQuantity { get; private set; }
		public TextView TextViewRemoveItem { get; private set; }
		public AppCompatImageView ImageViewItem{get;private set;}

		public ConstraintLayout ConstraintItemWrapper { get; private set; }

		public BreakfastRequestBasketOrderItemViewHolder(View itemView) : base(itemView)
		{
			TextViewOrderItemTitle = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_order_item_title_textview);
			TextViewOrderItemQuantity = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_order_item_quantity_textview);
			TextViewRemoveItem = itemView.FindViewById<TextView>(Resource.Id.holder_breakfast_request_order_item_remove_item_textview);
			ConstraintItemWrapper = itemView.FindViewById<ConstraintLayout>(Resource.Id.holder_breakfast_request_order_item_constraint);
			ImageViewItem = itemView.FindViewById<AppCompatImageView>(Resource.Id.holder_breakfast_request_order_item_imageview);
		}



		public BreakfastRequestBasketOrderItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void BindSubscriptions()
		{
			clickObservable?.Dispose();
			clickObservable = Observable.FromEventPattern(
					handler => TextViewRemoveItem.Click += handler,
					handler => TextViewRemoveItem.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					ServicesProvider.BreakfastRequestBasket.RemoveItemFromBasket((obj.Sender as View).Tag.ToString());
				});
		}

		public void DisposeSubscriptions()
		{
			clickObservable?.Dispose();
		}
	}
}