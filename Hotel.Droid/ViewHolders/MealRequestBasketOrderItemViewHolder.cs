using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;

namespace Hotel.Droid.ViewHolders
{
	public class MealRequestBasketOrderItemViewHolder : RecyclerView.ViewHolder
	{
		private IDisposable clickObservable;

		public TextView TextViewOrderItemTitle { get; private set; }
		public TextView TextViewOrderItemQuantity { get; private set; }

		public TextView TextViewOrderItemNotes { get; private set; }

		public TextView TextViewOrderItemPrice { get; private set; }

		public TextView TextViewRemoveItem { get; private set; }

		public ConstraintLayout ConstraintItemWrapper { get; private set; }

		public MealRequestBasketOrderItemViewHolder(View itemView) : base(itemView)
		{
			TextViewOrderItemTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_title_textview);
			TextViewOrderItemQuantity = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_quantity_textview);
			TextViewOrderItemNotes = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_notes_textview);
			TextViewOrderItemPrice = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_price_textview);
			ConstraintItemWrapper = itemView.FindViewById<ConstraintLayout>(Resource.Id.meal_request_order_item_constraint);
			TextViewRemoveItem = itemView.FindViewById<TextView>(Resource.Id.meal_request_order_item_remove_item_textview);
		}

		public MealRequestBasketOrderItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void CreateSubscriptions()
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
					ServicesProvider.MealRequestBasket.RemoveItemFromBasket((obj.Sender as View).Tag.ToString());
					ServicesProvider.MealRequestBasket.BasketChanged();
				});
		}

		public void DisposeSubscriptions()
		{
			clickObservable?.Dispose();
		}
	}
}