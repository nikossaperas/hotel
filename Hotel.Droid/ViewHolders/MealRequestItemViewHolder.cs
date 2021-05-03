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

namespace Hotel.Droid.ViewHolders
{
    public class MealRequestItemViewHolder : RecyclerView.ViewHolder
    {
        private View.IOnClickListener ItemClickListener { get; set; }
        public TextView TextViewMealItemTitle { get; private set; }
        public TextView TextViewMealItemShortDescription { get; private set; }

        public TextView TextViewMealItemPrice { get; private set; }
        
        public ConstraintLayout ConstraintItemWrapper { get; private set; }

        private IDisposable clickObservable;

        public MealRequestItemViewHolder(View itemView) : base(itemView)
        {
            TextViewMealItemTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_item_title_textview);
            TextViewMealItemShortDescription = itemView.FindViewById<TextView>(Resource.Id.meal_request_item_short_description_textview);
            TextViewMealItemPrice = itemView.FindViewById<TextView>(Resource.Id.meal_request_item_price_textview);
            ConstraintItemWrapper = itemView.FindViewById<ConstraintLayout>(Resource.Id.meal_request_item_constraint);
          
        }

        public MealRequestItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {

        }

        public void SetClickListener(View.IOnClickListener clickListener)
		{
              this.ItemClickListener = this.ItemClickListener ?? clickListener;
		}

        public void BindSubscriptions()
        {
            clickObservable?.Dispose();
            clickObservable = Observable.FromEventPattern(
                    handler => ConstraintItemWrapper.Click += handler,
                    handler => ConstraintItemWrapper.Click -= handler)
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
            clickObservable?.Dispose();
            this.ItemClickListener = null;
        }
    }
}