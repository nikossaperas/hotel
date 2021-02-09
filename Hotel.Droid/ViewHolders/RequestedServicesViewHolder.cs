using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.CardView.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.ViewHolders
{
	public class RequestedServicesViewHolder : RecyclerView.ViewHolder
	{
		private IDisposable ButtonViewClickObservable { get;set; }
		private IDisposable ButtonInProgressClickObservable { get; set; }
		public TextView TextViewTitle { get; private set; }
		public TextView TextViewStatus { get;private set; }
		public TextView TextViewRequestedOn { get; private set; }
		public TextView TextViewData { get; private set; }
		public TextView TextViewTotal { get; set; }
		public AppCompatImageView ImageView { get; private set; }
		public Button ButtonInProgress { get; private set; }

		private RequestedServiceItemClickListener RequestedServiceItemClickListener { get;set; }

		public RequestedServicesViewHolder(View itemView) : base(itemView)
		{	
			ImageView = itemView.FindViewById<AppCompatImageView>(Resource.Id.requested_service_item_image);
			TextViewStatus = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_status_textview);
			TextViewTotal = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_total_textview);
			TextViewTitle = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_title_textview);
			TextViewRequestedOn = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_requested_on_textview);
			TextViewData = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_data_textview);
			ButtonInProgress = itemView.FindViewById<Button>(Resource.Id.requested_service_item_inprogress_button);
			CardView cardView = itemView.FindViewById<CardView>(Resource.Id.requested_service_item_card_view);
			cardView?.SetBackgroundResource(Resource.Drawable.card_view_border);
		}

		public RequestedServicesViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetItemClickListener(RequestedServiceItemClickListener itemClickListener)
		{
			this.RequestedServiceItemClickListener = itemClickListener;
		}

		public void DisposeSubscriptions()
		{
			this.ButtonViewClickObservable?.Dispose();
			this.ButtonInProgressClickObservable?.Dispose();
			this.RequestedServiceItemClickListener = null;
		}

		public void BindSubscriptions()
		{
			this.ButtonViewClickObservable = Observable.FromEventPattern(
					handler => this.ImageView.Click += handler,
					handler => this.ImageView.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => {
					this.RequestedServiceItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});

			this.ButtonInProgressClickObservable = Observable.FromEventPattern(
					handler => this.ButtonInProgress.Click += handler,
					handler => this.ButtonInProgress.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => {
					this.RequestedServiceItemClickListener?.OnClick(obj.Sender as View, base.ItemView);
				});
		}
	}
}