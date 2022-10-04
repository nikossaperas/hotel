using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.ViewHolders;
using Framework.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class WineRequestsMonitorItemsAdapter : RecyclerView.Adapter
	{
		private List<WineRequest> WineRequestsModels;
		private WineRequestMonitorItemClickListener WineRequestMonitorItemClickListener;
		private bool isInDetailsMode;

		public WineRequestsMonitorItemsAdapter(List<WineRequest> models, WineRequestMonitorItemClickListener modelItemClickListener, bool inDetailsMode)
		{
			this.WineRequestsModels = models;
			this.WineRequestMonitorItemClickListener = modelItemClickListener;
			this.isInDetailsMode = inDetailsMode;
		}

		public WineRequestsMonitorItemsAdapter()
		{

		}
		public WineRequestsMonitorItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public List<WineRequest> GetModel()
		{
			return this.WineRequestsModels;
		}

		public void SetModel(List<WineRequest> models)
		{
			this.WineRequestsModels = models;
		}

		public void InsertModelItemOnTop(WineRequest model)
		{
			this.WineRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, WineRequest updatedModel)
		{
			this.WineRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.WineRequestsModels.RemoveAt(position);
		}

		public override int ItemCount => this.WineRequestsModels == null ? 0 : this.WineRequestsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			WineRequest modelItem = this.WineRequestsModels[position];

			if (!(holder is WineRequestsMonitorItemViewHolder itemHolder))
				return;

			itemHolder.SetItemClickListener(this.WineRequestMonitorItemClickListener);
			itemHolder.BindSubscriptions();

			itemHolder.TextViewStatus.Text = modelItem.Status.ToString();
			itemHolder.TextViewRequestTime.Text = DroidUtils.GetDateStringFromUnixTimeMilliseconds(modelItem.RequestTime);
			itemHolder.TextViewReservationId.Text = Utils.GetUserIdentifier(modelItem.RoomNumber);

			if (this.isInDetailsMode)
			{
				itemHolder.ButtonA.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonA.Visibility = ViewStates.Invisible;
				itemHolder.ButtonB.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonB.Visibility = ViewStates.Invisible;
			}
			else
			{
				itemHolder.ProgressBarForButtonA.Visibility = ViewStates.Invisible;
				itemHolder.ProgressBarForButtonB.Visibility = ViewStates.Invisible;

				if (modelItem.Status == Enums.WineRequestStatus.Received)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Visible;
					itemHolder.ButtonA.Enabled = true;
					itemHolder.ButtonA.Text = "Decline";

					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = true;
					itemHolder.ButtonB.Text = "Accept";

				}							
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new WineRequestsMonitorItemViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_wine_request_monitor_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as WineRequestsMonitorItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.WineRequestsModels = null;
			this.WineRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}