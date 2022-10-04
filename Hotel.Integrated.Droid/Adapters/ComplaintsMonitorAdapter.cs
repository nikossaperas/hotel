using System;
using System.Collections.Generic;
using System.Linq;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using Hotel.Integrated.Droid.ViewHolders;
using static Framework.Common.Enums;
using Framework.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class ComplaintsMonitorAdapter : RecyclerView.Adapter, IHotelAdapter
	{
		private List<Complaint> ComplaintsModel;
		private View.IOnClickListener ItemClickListener { get; set; }

		public ComplaintsMonitorAdapter(List<Complaint> model)
		{
			this.ComplaintsModel = model;			 
		}

		public ComplaintsMonitorAdapter()
		{

		}

		public ComplaintsMonitorAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{

		}

		public override int ItemCount => ComplaintsModel == null ? 0 : ComplaintsModel.Count();

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			Complaint complaint = this.ComplaintsModel[position];

			if (holder is ComplaintsMonitorComplaintItemViewHolder itemHolder)
			{				
				itemHolder.TextComplaint.Text = complaint.Message;
				itemHolder.TextTitle.Text = $"Room Number: {complaint.RoomNumber} - At:{complaint.Created.ToString("dd/MM/yyyy")} - { ((ComplaintStatus)Enum.Parse(typeof(ComplaintStatus), complaint.Status)).GetDisplayText()} ";
				itemHolder.CardViewWrapper.Tag = complaint.Id.ToString();

				itemHolder.SetItemClickListener(this.ItemClickListener);
				itemHolder.BindSubscriptions();
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new ComplaintsMonitorComplaintItemViewHolder(itemView, this.ItemClickListener);
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as ComplaintsMonitorComplaintItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_complaints_monitor_complaint_item;
		}

		public void SetModel(List<Complaint> model)
		{
			this.ComplaintsModel = model;			 
		}

		public List<Complaint> GetModel()
		{
			return this.ComplaintsModel;
		}

		public void SetItemClickListener(View.IOnClickListener clickListener)
		{
			this.ItemClickListener = clickListener;
		}

		protected override void Dispose(bool disposing)
		{
			this.ItemClickListener = null;
			this.ComplaintsModel = null;
			base.Dispose(disposing);
		}

		public void Destroy()
		{
			this.ComplaintsModel = null;
			this.ItemClickListener = null;
		}
	}
}