using System.Collections.Generic;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;
using Hotel.Droid.Listeners;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class MealRequestsMonitorItemsAdapter : RecyclerView.Adapter
	{
		private List<MealRequest> MealRequestsModels;
		private MealRequestMonitorItemClickListener MealRequestMonitorItemClickListener;
		private bool IsInDetailsMode;

		public MealRequestsMonitorItemsAdapter(List<MealRequest> models, MealRequestMonitorItemClickListener modelItemClickListener, bool inDetailsMode)
		{
			this.MealRequestsModels = models;
			this.MealRequestMonitorItemClickListener = modelItemClickListener;
			this.IsInDetailsMode = inDetailsMode;
		}

		public List<MealRequest> GetModel()
		{
			return this.MealRequestsModels;
		}

		public void SetModel(List<MealRequest> models)
		{
			this.MealRequestsModels = models;
		}

		public void InsertModelItemOnTop(MealRequest model)
		{
			this.MealRequestsModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, MealRequest updatedModel)
		{
			this.MealRequestsModels[position] = updatedModel;
		}

		public void RemoveModelItem(int position)
		{
			this.MealRequestsModels.RemoveAt(position);
		}

		public override int ItemCount => this.MealRequestsModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			MealRequest modelItem = this.MealRequestsModels[position];

			MealRequestsMonitorItemViewHolder itemHolder = holder as MealRequestsMonitorItemViewHolder;

			if (itemHolder == null)
				return;

			itemHolder.SetItemClickListener(this.MealRequestMonitorItemClickListener);
			itemHolder.BindSubscriptions();

			itemHolder.TextViewStatus.Text = modelItem.Status.ToString();
			itemHolder.TextViewRequestTime.Text = DroidUtils.GetDateStringFromUnixTimeMilliseconds(modelItem.RequestTime);
			itemHolder.TextViewReservationId.Text = UIHelper.GetUserIdentifierDisplayText(modelItem.UserIdentifier);

			if (this.IsInDetailsMode)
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
			View itemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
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
			this.MealRequestsModels = null;
			this.MealRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}