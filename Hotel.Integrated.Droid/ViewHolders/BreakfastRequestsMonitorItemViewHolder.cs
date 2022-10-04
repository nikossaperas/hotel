using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Listeners;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class BreakfastRequestsMonitorItemViewHolder: RecyclerView.ViewHolder
	{
		public TextView TextViewReservationId { get; private set; }
		public TextView TextViewRequestTime { get; private set; }
		public AppCompatImageView ViewImage { get; private set; }
		public TextView TextViewStatus { get; private set; }
		public Button ButtonA { get; private set; }
		public Button ButtonB { get; private set; }
		public AppCompatImageView ErrorImage { get; set; }
		public ProgressBar ProgressBarForButtonA { get; set; }
		public ProgressBar ProgressBarForButtonB { get; set; }

		private BreakfastRequestMonitorItemClickListener breakfastRequestMonitorItemClickListener;
		public BreakfastRequestsMonitorItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public BreakfastRequestsMonitorItemViewHolder(View itemView) : base(itemView)
		{
			TextViewReservationId = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_item_reservationId_textview);
			TextViewRequestTime = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_item_request_time_textview);
			TextViewStatus = itemView.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_item_status_textview);
			ViewImage = itemView.FindViewById<AppCompatImageView>(Resource.Id.breakfast_request_monitor_item_image);
			ButtonA = itemView.FindViewById<Button>(Resource.Id.breakfast_request_monitor_item_button_A);
			ButtonB = itemView.FindViewById<Button>(Resource.Id.breakfast_request_monitor_item_button_B);
			ErrorImage = itemView.FindViewById<AppCompatImageView>(Resource.Id.breakfast_request_monitor_item_error_image);
			ProgressBarForButtonA = itemView.FindViewById<ProgressBar>(Resource.Id.breakfast_request_monitor_item_button_A_progress_bar);
			ProgressBarForButtonB = itemView.FindViewById<ProgressBar>(Resource.Id.breakfast_request_monitor_item_button_B_progress_bar);
		}

		public void SetItemClickListener(BreakfastRequestMonitorItemClickListener itemClickListener)
		{
			this.breakfastRequestMonitorItemClickListener = itemClickListener;
		}

		public void DisposeSubscriptions()
		{	
			this.ViewImage.Click -= ViewImage_Click;
			this.ButtonA.Click -= ButtonA_Click;		
			this.ButtonB.Click -= ButtonB_Click;

			this.breakfastRequestMonitorItemClickListener = null;
		}

		public void BindSubscriptions()
		{
			this.ViewImage.Click -= ViewImage_Click;
			this.ViewImage.Click += ViewImage_Click;

			this.ButtonA.Click -= ButtonA_Click;
			this.ButtonA.Click += ButtonA_Click;

			this.ButtonB.Click -= ButtonB_Click;
			this.ButtonB.Click += ButtonB_Click;
		}

		private void ButtonB_Click(object sender, EventArgs e)
		{
			this.breakfastRequestMonitorItemClickListener?.OnClick(sender as View, base.ItemView);
		}

		private void ButtonA_Click(object sender, EventArgs e)
		{
			this.breakfastRequestMonitorItemClickListener?.OnClick(sender as View, base.ItemView);
		}

		private void ViewImage_Click(object sender, EventArgs e)
		{
			this.breakfastRequestMonitorItemClickListener?.OnClick(sender as View, base.ItemView);
		}
	}
}