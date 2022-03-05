using System;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.CardView.Widget;
using AndroidX.RecyclerView.Widget;

namespace Hotel.Droid.ViewHolders
{
	public class ComplaintsMonitorComplaintItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView TextRoomNumber { get; }
		public TextView TextCreated { get;}
		public TextView TextComplaint { get;set; }		
		public CardView CardViewWrapper { get;set;}

		private View.IOnClickListener ItemClickListener { get; set; }

		public ComplaintsMonitorComplaintItemViewHolder(View itemView, View.IOnClickListener clickListener) : base(itemView)
		{
			//TODO:Fix these based on the layout!
			this.CardViewWrapper = itemView.FindViewById<CardView>(Resource.Id.meal_request_monitor_menu_category_item_title_textview);
			this.TextRoomNumber = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_category_item_title_textview);
			this.TextCreated = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_category_item_title_textview);
			this.TextComplaint = itemView.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_category_item_title_textview);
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