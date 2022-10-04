using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.CardView.Widget;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Integrated.Droid.Listeners;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class RequestedServicesViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextViewTitle { get; private set; }
		public TextView TextViewStatus { get; private set; }
		public TextView TextViewRequestedOn { get; private set; }
		public TextView TextViewData { get; private set; }
		public TextView TextViewTotal { get; set; }
		public TextView TextViewPaymentMethod { get;set;}

		public AppCompatImageView ImageView { get; private set; }
		public ConstraintLayout CliclkableConstraint { get; private set; }
		public Button ButtonInProgress { get; private set; }

		private RequestedServiceItemClickListener RequestedServiceItemClickListener { get; set; }

		public RequestedServicesViewHolder(View itemView) : base(itemView)
		{
			ImageView = itemView.FindViewById<AppCompatImageView>(Resource.Id.requested_service_item_image);
			CliclkableConstraint = itemView.FindViewById<ConstraintLayout>(Resource.Id.requested_service_clickable_constraint);
			TextViewStatus = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_status_textview);
			TextViewTotal = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_total_textview);
			TextViewPaymentMethod = itemView.FindViewById<TextView>(Resource.Id.requested_service_item_paymentmethod_textview);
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
			this.ImageView.Click -= ImageView_Click;
			this.ButtonInProgress.Click -= ButtonInProgress_Click;
			this.RequestedServiceItemClickListener = null;
		}

		public void BindSubscriptions()
		{
			this.ImageView.Click -= ImageView_Click;
			this.ImageView.Click += ImageView_Click;

			this.ButtonInProgress.Click -= ButtonInProgress_Click;
			this.ButtonInProgress.Click += ButtonInProgress_Click;

			this.CliclkableConstraint.Click -= CliclkableConstraint_Click;
			this.CliclkableConstraint.Click += CliclkableConstraint_Click;
		}

		private void CliclkableConstraint_Click(object sender, EventArgs e)
		{
			this.RequestedServiceItemClickListener?.OnClick(sender as View, base.ItemView);
		}

		private void ButtonInProgress_Click(object sender, EventArgs e)
		{
			this.RequestedServiceItemClickListener?.OnClick(sender as View, base.ItemView);
		}

		private void ImageView_Click(object sender, EventArgs e)
		{
			this.RequestedServiceItemClickListener?.OnClick(sender as View, base.ItemView);
		}
	}
}