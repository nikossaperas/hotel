using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class TransferRequestsMonitorItemsAdapter : RecyclerView.Adapter
	{
		private List<TransferRequest> TransferRequestsModels;
		private TransferRequestMonitorItemClickListener TransferRequestMonitorItemClickListener;
		private bool IsInDetailsMode;

		public override int ItemCount => this.TransferRequestsModels.Count;

		public TransferRequestsMonitorItemsAdapter(List<TransferRequest> models, TransferRequestMonitorItemClickListener modelItemClickListener, bool inDetailsMode)
		{
			this.TransferRequestsModels = models;
			this.TransferRequestMonitorItemClickListener = modelItemClickListener;
			this.IsInDetailsMode = inDetailsMode;
		}

		public TransferRequestsMonitorItemsAdapter()
		{
		}

		public TransferRequestsMonitorItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public List<TransferRequest> GetModel()
		{
			return this.TransferRequestsModels;
		}

		public void SetModel(List<TransferRequest> models)
		{
			this.TransferRequestsModels = models;
		}

		public void InsertModelItemOnTop(TransferRequest model)
		{
			this.TransferRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, TransferRequest updatedModel)
		{
			this.TransferRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.TransferRequestsModels.RemoveAt(position);
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			TransferRequest modelItem = this.TransferRequestsModels[position];

			TransferRequestsMonitorItemViewHolder itemHolder = holder as TransferRequestsMonitorItemViewHolder;

			if (itemHolder == null)
				return;

			itemHolder.SetItemClickListener(this.TransferRequestMonitorItemClickListener);
			itemHolder.BindSubscriptions();

			itemHolder.TextViewStatus.Text = modelItem.Status.ToString();
			itemHolder.TextViewRequestTime.Text = DroidUtils.GetDateStringFromUnixTimeMilliseconds(modelItem.RequestTime);
			itemHolder.TextViewReservationId.Text = UIHelper.GetUserIdentifierDisplayText(modelItem.UserIdentifier);
			itemHolder.TextViewScheduleTime.Text = "Scheduled for: " + (string.IsNullOrEmpty(modelItem.ScheduleTime) ? " - " : modelItem.ScheduleTime);

			if (this.IsInDetailsMode)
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
			View itemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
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
			this.TransferRequestsModels = null;
			this.TransferRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}