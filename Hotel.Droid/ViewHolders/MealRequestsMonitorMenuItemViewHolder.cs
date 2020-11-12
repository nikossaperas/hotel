using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Runtime;
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.ViewHolders
{
	public class MealRequestsMonitorMenuItemViewHolder : RecyclerView.ViewHolder
	{
		private MealRequestMonitorMenuItemClickListener ItemClickListener { get; set; }
		public TextView TextViewMealItemTitle { get; }
		public TextView TextViewMealItemShortDescription { get; }
		public TextView TextViewMealItemLongDescription { get; }
		public TextView TextViewMealItemPrice { get; }

		public CheckBox RadioButtonIsAvailable { get; }

		public AppCompatImageView DeleteItemImageView { get; }

		private IDisposable clickObservable;
		
		private RadioButtonCheckChangedListener IsAvailableCheckChangedListener { get; set; }

		public MealRequestsMonitorMenuItemViewHolder(View itemView) : base(itemView)
		{			
			TextViewMealItemTitle = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_title_textview);
			TextViewMealItemShortDescription = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_short_description_textview);
			TextViewMealItemLongDescription = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_long_description_textview);
			RadioButtonIsAvailable = itemView.FindViewById<CheckBox>(Resource.Id.meal_request_monitor_menu_item_is_available_checkbox);
			TextViewMealItemPrice = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_item_price_textview);
			DeleteItemImageView = itemView.FindViewById<AppCompatImageView>(Resource.Id.meal_request_monitor_menu_item_delete_image_view);
		}

		public MealRequestsMonitorMenuItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetItemClickListener(MealRequestMonitorMenuItemClickListener clickListener)
		{
			this.ItemClickListener = clickListener;
		}

		public void BindSubscriptions()
		{
			clickObservable?.Dispose();
			clickObservable = Observable.FromEventPattern(
					handler => DeleteItemImageView.Click += handler,
					handler => DeleteItemImageView.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) =>
				{
					this.ItemClickListener?.OnClick(obj.Sender as View, this.ItemView);
				});

			this.IsAvailableCheckChangedListener = new RadioButtonCheckChangedListener(this.ItemClickListener, this.RadioButtonIsAvailable, this.ItemView);
			RadioButtonIsAvailable.SetOnCheckedChangeListener(this.IsAvailableCheckChangedListener);
		}

		public void DisposeSubscriptions()
		{
			clickObservable?.Dispose();
			this.IsAvailableCheckChangedListener.DisposeSubscriptions();
			RadioButtonIsAvailable?.SetOnCheckedChangeListener(null);
			this.ItemClickListener = null;
		}

		private class RadioButtonCheckChangedListener : Java.Lang.Object, CompoundButton.IOnCheckedChangeListener
		{
			private MealRequestMonitorMenuItemClickListener ItemClickListener { get; set; }
			private View SenderView { get; set; }
			private View ItemView { get; set; }

			public RadioButtonCheckChangedListener(MealRequestMonitorMenuItemClickListener clickListener, View senderView, View itemView)
			{
				this.ItemClickListener = clickListener;
				this.SenderView = senderView;
				this.ItemView = itemView;
			}

			public void OnCheckedChanged(CompoundButton buttonView, bool isChecked)
			{
				this.ItemClickListener.OnClick(this.SenderView, this.ItemView);
			}

			public void DisposeSubscriptions()
			{
				this.ItemClickListener = null;
				this.ItemView = null;
				this.SenderView = null;
			}
		}
	}
}