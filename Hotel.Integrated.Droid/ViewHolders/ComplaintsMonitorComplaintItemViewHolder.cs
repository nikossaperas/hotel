using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.CardView.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
	public class ComplaintsMonitorComplaintItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextTitle { get; }		 
		public TextView TextComplaint { get;set; }		
		public CardView CardViewWrapper { get;set;}

		private View.IOnClickListener ItemClickListener { get; set; }

		public ComplaintsMonitorComplaintItemViewHolder(View itemView, View.IOnClickListener clickListener) : base(itemView)
		{	 
			this.CardViewWrapper = itemView.FindViewById<CardView>(Resource.Id.holder_complaints_monitor_item_complaint_cardview);
			this.TextTitle = itemView.FindViewById<TextView>(Resource.Id.holder_complaints_monitor_item_complaint_title_textview);
			this.TextComplaint = itemView.FindViewById<TextView>(Resource.Id.holder_complaints_monitor_item_complaint_textview);		 
			this.ItemClickListener = clickListener;
		}

		public ComplaintsMonitorComplaintItemViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public void SetItemClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = this.ItemClickListener ?? clickListener;
		}

		public void BindSubscriptions()
		{
			this.CardViewWrapper.Click -= CardViewWrapper_Click;
			this.CardViewWrapper.Click += CardViewWrapper_Click;
		}

		private void CardViewWrapper_Click(object sender, EventArgs e)
		{
			this.ItemClickListener.OnClick(sender as View);
		}

		public void DisposeSubscriptions()
		{
			this.CardViewWrapper.Click -= CardViewWrapper_Click;
			this.ItemClickListener = null;
		}
	}
}