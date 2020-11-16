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
using Hotel.Droid.Activities;

namespace Hotel.Droid.ViewHolders
{
	public class TransferRequestsMonitorItemViewHolder : RecyclerView.ViewHolder
	{
		private IDisposable ButtonViewClickObservable;

		private IDisposable ButtonAClickObservable;

		private IDisposable ButtonBClickObservable;

		public TextView TextViewReservationId { get; private set; }
		public TextView TextViewRequestTime { get; private set; }

		public TextView TextViewScheduleTime { get; private set; }

		public AppCompatImageView ViewImage { get; private set; }

		public TextView TextViewStatus { get; private set; }

		public Button ButtonA { get; private set; }

		public Button ButtonB { get; private set; }

		public AppCompatImageView ErrorImage { get; set; }

		public ProgressBar ProgressBarForButtonA { get; set; }
		public ProgressBar ProgressBarForButtonB { get; set; }

		private TransferRequestMonitorItemClickListener transferRequestMonitorItemClickListener;
		public TransferRequestsMonitorItemViewHolder(View itemView) : base(itemView)
		{			
			TextViewReservationId = itemView.FindViewById<TextView>(Resource.Id.transfer_request_monitor_item_reservationId_textview);
			TextViewRequestTime = itemView.FindViewById<TextView>(Resource.Id.transfer_request_monitor_item_request_time_textview);
			TextViewStatus = itemView.FindViewById<TextView>(Resource.Id.transfer_request_monitor_item_status_textview);
			TextViewScheduleTime = itemView.FindViewById<TextView>(Resource.Id.transfer_request_monitor_item_scheduletime_textview); 
			ViewImage = itemView.FindViewById<AppCompatImageView>(Resource.Id.transfer_request_monitor_item_image);
			ButtonA = itemView.FindViewById<Button>(Resource.Id.transfer_request_monitor_item_button_A);
			ButtonB = itemView.FindViewById<Button>(Resource.Id.transfer_request_monitor_item_button_B);
			ErrorImage = itemView.FindViewById<AppCompatImageView>(Resource.Id.transfer_request_monitor_item_error_image);
			ProgressBarForButtonA = itemView.FindViewById<ProgressBar>(Resource.Id.transfer_request_monitor_item_button_A_progress_bar);
			ProgressBarForButtonB = itemView.FindViewById<ProgressBar>(Resource.Id.transfer_request_monitor_item_button_B_progress_bar);
		}
		public TransferRequestsMonitorItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetItemClickListener(TransferRequestMonitorItemClickListener itemClickListener)
		{
			this.transferRequestMonitorItemClickListener = itemClickListener;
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
					this.transferRequestMonitorItemClickListener?.OnClick(obj.Sender as View,base.ItemView);
				});

			this.ButtonAClickObservable = Observable.FromEventPattern(
				handler => this.ButtonA.Click += handler,
				handler => this.ButtonA.Click -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) => {
					this.transferRequestMonitorItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});

			this.ButtonBClickObservable = Observable.FromEventPattern(
				handler => this.ButtonB.Click += handler,
				handler => this.ButtonB.Click -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) => {					
					this.transferRequestMonitorItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});
		}

		public void DisposeSubscriptions()
		{			
			this.ButtonViewClickObservable?.Dispose();
			this.ButtonAClickObservable?.Dispose();
			this.ButtonBClickObservable?.Dispose();
			this.transferRequestMonitorItemClickListener = null;
		}
	}
}