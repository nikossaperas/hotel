using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Activities;
using Framework.Common;

namespace Hotel.Droid.ViewHolders
{
	public class BasicServiceRequestsMonitorItemViewHolder : RecyclerView.ViewHolder
	{
		private IDisposable ButtonViewClickObservable;

		private IDisposable ButtonAClickObservable;

		private IDisposable ButtonBClickObservable;

		private IDisposable ButtonCClickObservable;

		public TextView TextViewReservationId { get; private set; }
		public TextView TextViewActionData { get; private set; }
		public TextView TextViewRequestTime { get; private set; }
		public AppCompatImageView ViewImage { get; private set; }
		public TextView TextViewStatus { get; private set; }
		public Button ButtonA { get; private set; }
		public Button ButtonB { get; private set; }
		public Button ButtonC { get; private set; }
		public ProgressBar ProgressBarForButtonA { get; set; }
		public ProgressBar ProgressBarForButtonB { get; set; }
		public ProgressBar ProgressBarForButtonC { get; set; }

		private BasicServiceRequestMonitorItemClickListener basicServiceRequestMonitorItemClickListener;

		public BasicServiceRequestsMonitorItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public BasicServiceRequestsMonitorItemViewHolder(View itemView) : base(itemView)
		{
			TextViewReservationId = itemView.FindViewById<TextView>(Resource.Id.basic_service_request_monitor_item_reservationId_textview);
			TextViewRequestTime = itemView.FindViewById<TextView>(Resource.Id.basic_service_request_monitor_item_request_time_textview);
			TextViewStatus = itemView.FindViewById<TextView>(Resource.Id.basic_service_request_monitor_item_status_textview);
			ViewImage = itemView.FindViewById<AppCompatImageView>(Resource.Id.basic_service_request_monitor_item_image);
			ButtonA = itemView.FindViewById<Button>(Resource.Id.basic_service_request_monitor_item_button_A);
			ButtonB = itemView.FindViewById<Button>(Resource.Id.basic_service_request_monitor_item_button_B);
			ButtonC = itemView.FindViewById<Button>(Resource.Id.basic_service_request_monitor_item_button_C);

			TextViewActionData = itemView.FindViewById<TextView>(Resource.Id.basic_service_request_monitor_item_action_data_textview);
			ProgressBarForButtonA = itemView.FindViewById<ProgressBar>(Resource.Id.basic_service_request_monitor_button_A_progress_bar);
			ProgressBarForButtonB = itemView.FindViewById<ProgressBar>(Resource.Id.basic_service_request_monitor_button_B_progress_bar);
			ProgressBarForButtonC = itemView.FindViewById<ProgressBar>(Resource.Id.basic_service_request_monitor_button_C_progress_bar);
		}

		public void SetItemClickListener(BasicServiceRequestMonitorItemClickListener itemClickListener)
		{
			this.basicServiceRequestMonitorItemClickListener = itemClickListener;
		}

		public void DisposeSubscriptions()
		{
			this.ButtonViewClickObservable?.Dispose();
			this.ButtonAClickObservable?.Dispose();
			this.ButtonBClickObservable?.Dispose();
			this.ButtonCClickObservable?.Dispose();
			this.basicServiceRequestMonitorItemClickListener = null;
		}

		public void BindSubscriptions()
		{
			this.ButtonViewClickObservable = Observable.FromEventPattern(
					handler => this.ViewImage.Click += handler,
					handler => this.ViewImage.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => {
					//this.mealRequestMonitorItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});

			this.ButtonAClickObservable = Observable.FromEventPattern(
					handler => this.ButtonA.Click += handler,
					handler => this.ButtonA.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => {
					this.basicServiceRequestMonitorItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});

			this.ButtonBClickObservable = Observable.FromEventPattern(
					handler => this.ButtonB.Click += handler,
					handler => this.ButtonB.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => {
					this.basicServiceRequestMonitorItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});

			this.ButtonCClickObservable = Observable.FromEventPattern(
					handler => this.ButtonC.Click += handler,
					handler => this.ButtonC.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => {
					this.basicServiceRequestMonitorItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});
		}
	}
}