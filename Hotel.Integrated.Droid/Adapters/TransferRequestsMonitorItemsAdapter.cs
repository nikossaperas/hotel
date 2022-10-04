using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Hotel.Integrated.Droid.Activities;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.ViewHolders;
using Framework.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class TransferRequestsMonitorItemsAdapter : RecyclerView.Adapter
	{
		private List<TransferRequest> transferRequestsModels;
		private TransferRequestMonitorItemClickListener transferRequestMonitorItemClickListener;
		private bool isInDetailsMode;

		public override int ItemCount => this.transferRequestsModels == null ? 0 : this.transferRequestsModels.Count;

		public TransferRequestsMonitorItemsAdapter(List<TransferRequest> models, TransferRequestMonitorItemClickListener modelItemClickListener, bool inDetailsMode)
		{
			this.transferRequestsModels = models;
			this.transferRequestMonitorItemClickListener = modelItemClickListener;
			this.isInDetailsMode = inDetailsMode;
		}

		public TransferRequestsMonitorItemsAdapter()
		{
		}

		public TransferRequestsMonitorItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public List<TransferRequest> GetModel()
		{
			return this.transferRequestsModels;
		}

		public void SetModel(List<TransferRequest> models)
		{
			this.transferRequestsModels = models;
		}

		public void InsertModelItemOnTop(TransferRequest model)
		{
			this.transferRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, TransferRequest updatedModel)
		{
			this.transferRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.transferRequestsModels.RemoveAt(position);
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			TransferRequest modelItem = this.transferRequestsModels[position];

			if (!(holder is TransferRequestsMonitorItemViewHolder itemHolder))
				return;

			itemHolder.SetItemClickListener(this.transferRequestMonitorItemClickListener);
			itemHolder.BindSubscriptions();

			itemHolder.TextViewStatus.Text = modelItem.Status.ToString();
			itemHolder.TextViewRequestTime.Text = DroidUtils.GetDateStringFromUnixTimeMilliseconds(modelItem.RequestTime);
			itemHolder.TextViewReservationId.Text = Utils.GetUserIdentifier(modelItem.RoomNumber);
			itemHolder.TextViewScheduleTime.Text = "Scheduled for: " + (string.IsNullOrEmpty(modelItem.ScheduleTime) ? " - " : modelItem.ScheduleTime);

			if (this.isInDetailsMode)
			{
				itemHolder.ButtonA.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonA.Visibility = ViewStates.Gone;
				itemHolder.ButtonB.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
			}
			else
			{
				itemHolder.ProgressBarForButtonB.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonA.Visibility = ViewStates.Gone;

				if (modelItem.Status == Enums.TransferRequestStatus.Received)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Visible;
					itemHolder.ButtonA.Enabled = true;
					itemHolder.ButtonA.Text = "Decline";

					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = true;
					itemHolder.ButtonB.Text = "Accept";

				}
				else if (modelItem.Status == Enums.TransferRequestStatus.Accepted)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Invisible;
					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = false;
					itemHolder.ButtonB.Text = "Pending Payment";
				}
				else if (modelItem.Status == Enums.TransferRequestStatus.Paid)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Invisible;
					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = true;
					if (string.IsNullOrEmpty(modelItem.ScheduleTime))
					{
						itemHolder.ButtonB.Text = "Start Driving!";
					}
					else
					{
						itemHolder.ButtonB.Text = "OK";
					}
				}
				else if (modelItem.Status == Enums.TransferRequestStatus.InProgress)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Visible;
					itemHolder.ButtonA.Enabled = true;
					itemHolder.ButtonA.Text = "Cancel";

					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = true;
					itemHolder.ButtonB.Text = "You are driving here!";
				}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new TransferRequestsMonitorItemViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_transfer_request_monitor_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			TransferRequestsMonitorItemViewHolder infoItemHolder = holder as TransferRequestsMonitorItemViewHolder;
			infoItemHolder?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.transferRequestsModels = null;
			this.transferRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}