using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Activities;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class BasicServiceRequestsMonitorItemViewHolder : RecyclerView.ViewHolder
	{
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
			this.ButtonA.Click -= ButtonA_Click;
			this.ButtonB.Click -= ButtonB_Click;
			this.ButtonC.Click -= ButtonC_Click;
			this.ViewImage.Click -= ViewImage_Click;
			
			this.basicServiceRequestMonitorItemClickListener = null;
		}

		public void BindSubscriptions()
		{
			this.ViewImage.Click -= ViewImage_Click;
			this.ViewImage.Click += ViewImage_Click;

			this.ButtonA.Click -= ButtonA_Click;
			this.ButtonA.Click += ButtonA_Click;

			this.ButtonB.Click -= ButtonB_Click;
			this.ButtonB.Click += ButtonB_Click;
		
			this.ButtonC.Click -= ButtonC_Click;
			this.ButtonC.Click += ButtonC_Click;
		}

		private void ButtonC_Click(object sender, EventArgs e)
		{
			this.basicServiceRequestMonitorItemClickListener?.OnClick(sender as View, base.ItemView);
		}

		private void ButtonB_Click(object sender, EventArgs e)
		{
			this.basicServiceRequestMonitorItemClickListener?.OnClick(sender as View, base.ItemView);
		}

		private void ButtonA_Click(object sender, EventArgs e)
		{
			this.basicServiceRequestMonitorItemClickListener?.OnClick(sender as View, base.ItemView);
		}

		private void ViewImage_Click(object sender, EventArgs e)
		{
			
		}
	}
}