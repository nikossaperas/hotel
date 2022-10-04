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
	public class BreakfastRequestsMonitorItemsAdapter : RecyclerView.Adapter
	{
		private List<BreakfastRequest> breakfastRequestsModels;
		private BreakfastRequestMonitorItemClickListener breakfastRequestMonitorItemClickListener;
		private bool isInDetailsMode;

		public BreakfastRequestsMonitorItemsAdapter(List<BreakfastRequest> models, BreakfastRequestMonitorItemClickListener modelItemClickListener, bool inDetailsMode)
		{
			this.breakfastRequestsModels = models;
			this.breakfastRequestMonitorItemClickListener = modelItemClickListener;
			this.isInDetailsMode = inDetailsMode;
		}

		public BreakfastRequestsMonitorItemsAdapter()
		{

		}
		public BreakfastRequestsMonitorItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public List<BreakfastRequest> GetModel()
		{
			return this.breakfastRequestsModels;
		}

		public void SetModel(List<BreakfastRequest> models)
		{
			this.breakfastRequestsModels = models;
		}

		public void InsertModelItemOnTop(BreakfastRequest model)
		{
			this.breakfastRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, BreakfastRequest updatedModel)
		{
			this.breakfastRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.breakfastRequestsModels.RemoveAt(position);
		}

		public override int ItemCount => this.breakfastRequestsModels == null ? 0 : this.breakfastRequestsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			BreakfastRequest modelItem = this.breakfastRequestsModels[position];

			if (!(holder is BreakfastRequestsMonitorItemViewHolder itemHolder))
				return;

			itemHolder.SetItemClickListener(this.breakfastRequestMonitorItemClickListener);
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

				if (modelItem.Status == Enums.BasicServiceRequestsStatus.Received || modelItem.Status == Enums.BasicServiceRequestsStatus.Keep)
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
			return new BreakfastRequestsMonitorItemViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_breakfast_request_monitor_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as BreakfastRequestsMonitorItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.breakfastRequestsModels = null;
			this.breakfastRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}