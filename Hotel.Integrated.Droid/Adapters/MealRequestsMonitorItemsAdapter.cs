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
	public class MealRequestsMonitorItemsAdapter : RecyclerView.Adapter
	{
		private List<MealRequest> mealRequestsModels;
		private MealRequestMonitorItemClickListener mealRequestMonitorItemClickListener;
		private bool isInDetailsMode;

		public MealRequestsMonitorItemsAdapter(List<MealRequest> models, MealRequestMonitorItemClickListener modelItemClickListener, bool inDetailsMode)
		{
			this.mealRequestsModels = models;
			this.mealRequestMonitorItemClickListener = modelItemClickListener;
			this.isInDetailsMode = inDetailsMode;
		}

		public MealRequestsMonitorItemsAdapter()
		{

		}
		public MealRequestsMonitorItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public List<MealRequest> GetModel()
		{
			return this.mealRequestsModels;
		}

		public void SetModel(List<MealRequest> models)
		{
			this.mealRequestsModels = models;
		}

		public void InsertModelItemOnTop(MealRequest model)
		{
			this.mealRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, MealRequest updatedModel)
		{
			this.mealRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.mealRequestsModels.RemoveAt(position);
		}

		public override int ItemCount => this.mealRequestsModels == null ? 0 : this.mealRequestsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			MealRequest modelItem = this.mealRequestsModels[position];

			if (!(holder is MealRequestsMonitorItemViewHolder itemHolder))
				return;

			itemHolder.SetItemClickListener(this.mealRequestMonitorItemClickListener);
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

				if (modelItem.Status == Enums.MealRequestStatus.Received)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Visible;
					itemHolder.ButtonA.Enabled = true;
					itemHolder.ButtonA.Text = "Decline";

					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = true;
					itemHolder.ButtonB.Text = "Accept";

				}
				else if (modelItem.Status == Enums.MealRequestStatus.Accepted)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Invisible;
					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = false;
					itemHolder.ButtonB.Text = "Pending Payment";
				}
				else if (modelItem.Status == Enums.MealRequestStatus.Paid)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Invisible;
					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = true;
					itemHolder.ButtonB.Text = "OK";
				}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new MealRequestsMonitorItemViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_meal_request_monitor_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as MealRequestsMonitorItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.mealRequestsModels = null;
			this.mealRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}