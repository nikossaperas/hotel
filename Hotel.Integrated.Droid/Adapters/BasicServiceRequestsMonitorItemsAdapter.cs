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
	public class BasicServiceRequestsMonitorItemsAdapter : RecyclerView.Adapter
	{
		private List<BasicServiceRequest> BasicServiceRequestModels;
		private BasicServiceRequestMonitorItemClickListener BasicServiceRequestMonitorItemClickListener;
		private bool isInDetailsMode;
		private string serviceName;

		public BasicServiceRequestsMonitorItemsAdapter(List<BasicServiceRequest> models, BasicServiceRequestMonitorItemClickListener modelItemClickListener, bool inDetailsMode, string serviceName)
		{
			this.BasicServiceRequestModels = models;
			this.BasicServiceRequestMonitorItemClickListener = modelItemClickListener;
			this.isInDetailsMode = inDetailsMode;
			this.serviceName = serviceName;
		}

		public BasicServiceRequestsMonitorItemsAdapter()
		{

		}

		public BasicServiceRequestsMonitorItemsAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public List<BasicServiceRequest> GetModel()
		{
			return this.BasicServiceRequestModels;
		}

		public void SetModel(List<BasicServiceRequest> models)
		{
			this.BasicServiceRequestModels = models;
		}

		public void InsertModelItemOnTop(BasicServiceRequest model)
		{
			this.BasicServiceRequestModels.Insert(0, model);
		}

		public void UpdateModelItem(int position, BasicServiceRequest model)
		{
			if (position < this.BasicServiceRequestModels.Count)
				this.BasicServiceRequestModels[position] = model;
		}

		public void RemoveModelItem(int position)
		{
			this.BasicServiceRequestModels.RemoveAt(position);
		}

		public override int ItemCount => this.BasicServiceRequestModels == null ? 0 : this.BasicServiceRequestModels.Count;

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			BasicServiceRequest modelItem = this.BasicServiceRequestModels[position];

			if (!(holder is BasicServiceRequestsMonitorItemViewHolder itemHolder))
				return;

			itemHolder.SetItemClickListener(this.BasicServiceRequestMonitorItemClickListener);
			itemHolder.BindSubscriptions();

			itemHolder.TextViewStatus.Text = modelItem.Status.ToString();
			itemHolder.TextViewRequestTime.Text = DroidUtils.GetDateStringFromUnixTimeMilliseconds(modelItem.RequestTime);
			itemHolder.TextViewReservationId.Text = Utils.GetUserIdentifier(modelItem.RoomNumber);


			switch (this.serviceName)
			{
				case nameof(Enums.RoomServices.DoNotDisturb):
					{
						itemHolder.TextViewActionData.Text = "Do not disturb until:" + modelItem.ActionData;
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.donotdisturbrequest);
						break;
					}
				case nameof(Enums.RoomServices.ACOnDemand):
					{
						itemHolder.TextViewActionData.Text = "A/C on Demand for:" + modelItem.ActionData;
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.acondeandrequest);
						break;
					}
				case nameof(Enums.RoomServices.Amenities):
					{
						itemHolder.TextViewActionData.Text = "Required Amenities:" + modelItem.ActionData;
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.amenitiesrequest);
						break;
					}
				case nameof(Enums.RoomServices.Breakfast):
					{
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.breakfastinbedrequest);
						break;
					}
				case nameof(Enums.RoomServices.Meal):
					{
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.ic_menu_meal_request);
						break;
					}
				case nameof(Enums.RoomServices.Wine):
					{
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.cocktailrequest);
						break;
					}
				case nameof(Enums.HotelServices.Baggage):
					{
						itemHolder.TextViewActionData.Text = "Baggage Delivery:" + modelItem.ActionData;
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.baggagesrequest);
						break;
					}
				case nameof(Enums.HotelServices.EarlyCheckIn):
					{
						itemHolder.TextViewActionData.Text = "Early Check in:" + modelItem.ActionData;
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.earlycheckin);
						break;
					}
				case nameof(Enums.HotelServices.HotelShop):
					{
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.hoteinshoprequest);
						break;
					}
				case nameof(Enums.HotelServices.LateCheckOut):
					{
						itemHolder.TextViewActionData.Text = "Late Check out:" + modelItem.ActionData;
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.latecheckout);
						break;
					}
				case nameof(Enums.HotelServices.Sunbed):
					{
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.sunbedrequest);
						break;
					}
				case nameof(Enums.HotelServices.Transfer):
					{
						itemHolder.ViewImage.SetImageResource(Resource.Drawable.ic_menu_transfer_request);
						break;
					}
			}

			if (this.isInDetailsMode)
			{
				itemHolder.ButtonA.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonA.Visibility = ViewStates.Invisible;
				itemHolder.ButtonB.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonB.Visibility = ViewStates.Invisible;
				itemHolder.ButtonC.Visibility = ViewStates.Gone;
				itemHolder.ProgressBarForButtonC.Visibility = ViewStates.Invisible;
			}
			else
			{
				itemHolder.ProgressBarForButtonA.Visibility = ViewStates.Invisible;
				itemHolder.ProgressBarForButtonB.Visibility = ViewStates.Invisible;
				itemHolder.ProgressBarForButtonC.Visibility = ViewStates.Invisible;

				if (modelItem.Status == Enums.BasicServiceRequestsStatus.Received || modelItem.Status == Enums.BasicServiceRequestsStatus.Keep)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Visible;
					itemHolder.ButtonA.Enabled = true;
					itemHolder.ButtonA.Text = "Decline";

					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = true;
					itemHolder.ButtonB.Text = "Accept";

					itemHolder.ButtonC.Visibility = ViewStates.Visible;
					itemHolder.ButtonC.Enabled = true;
				}
				else if (modelItem.Status == Enums.BasicServiceRequestsStatus.Accepted)
				{
					itemHolder.ButtonA.Visibility = ViewStates.Invisible;

					itemHolder.ButtonB.Visibility = ViewStates.Visible;
					itemHolder.ButtonB.Enabled = false;
					itemHolder.ButtonB.Text = "OK";

					itemHolder.ButtonC.Visibility = ViewStates.Visible;
					itemHolder.ButtonC.Enabled = false;

				}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
			return new BasicServiceRequestsMonitorItemViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_basic_service_request_monitor_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as BasicServiceRequestsMonitorItemViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.BasicServiceRequestModels = null;
			this.BasicServiceRequestMonitorItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}