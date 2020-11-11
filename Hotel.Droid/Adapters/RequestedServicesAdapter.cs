using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Interfaces;
using Framework.Models;
using Hotel.Droid.Fragments;
using Hotel.Droid.Helpers;
using Hotel.Droid.ViewHolders;

namespace Hotel.Droid.Adapters
{
	public class RequestedServicesAdapter : RecyclerView.Adapter
	{
		private RequestedServiceItemClickListener RequestedServiceItemClickListener;
		private List<IRequestModel> RequestedServices;

		public RequestedServicesAdapter(List<IRequestModel> requestedServices)
		{
			this.RequestedServices = requestedServices;
		}

		public RequestedServicesAdapter()
		{

		}

		public RequestedServicesAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetRequestedServiceItemItemClickListener(RequestedServiceItemClickListener requestedServiceItemClickListener)
		{
			this.RequestedServiceItemClickListener = requestedServiceItemClickListener;
		}

		public override int ItemCount => this.RequestedServices.Count;

		public void SetModel(List<IRequestModel> requestedServices)
		{
			this.RequestedServices = requestedServices;
		}

		public List<IRequestModel> GetModel()
		{
			return RequestedServices;
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			IRequestModel modelItem = this.RequestedServices[position];
			RequestedServicesViewHolder itemHolder = holder as RequestedServicesViewHolder;

			if (itemHolder == null)
				return;

			itemHolder.SetItemClickListener(this.RequestedServiceItemClickListener);
			itemHolder.BindSubscriptions();

			switch (modelItem)
			{
				//HotelServices
				case BaggageRequest baggageRequest:
					{
						itemHolder.TextViewTitle.Text = "Baggage Request";
						itemHolder.TextViewStatus.Text = "Status: " + baggageRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(baggageRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = baggageRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.baggagesrequest);
						break;
					}
				case TransferRequest transferRequest:
					{
						itemHolder.TextViewTitle.Text = "Transfer Request";
						itemHolder.TextViewStatus.Text = "Status: " + transferRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(transferRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = "From: " + transferRequest.PickUpAddress + "\n" + "To: " + transferRequest.DestinationAddress;
						itemHolder.TextViewTotal.Visibility = ViewStates.Visible;
						itemHolder.TextViewTotal.Text = "Total: " + transferRequest.Total + "€";
						itemHolder.ImageView.SetImageResource(Resource.Drawable.ic_menu_transfer_request);
						break;
					}
				case LateCheckOutRequest lateCheckOutRequest:
					{
						itemHolder.TextViewTitle.Text = "Late Check Out Request";
						itemHolder.TextViewStatus.Text = "Status: " + lateCheckOutRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(lateCheckOutRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = lateCheckOutRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.latecheckout);
						break;
					}
				case EarlyCheckInRequest earlyCheckInRequest:
					{
						itemHolder.TextViewTitle.Text = "Early Check In Request";
						itemHolder.TextViewStatus.Text = "Status: " + earlyCheckInRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(earlyCheckInRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = earlyCheckInRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.earlycheckin);
						break;
					}
				case HotelShopRequest hotelShopRequest:
					{
						itemHolder.TextViewTitle.Text = "Hotel Shop Request";
						itemHolder.TextViewStatus.Text = "Status: " + hotelShopRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(hotelShopRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = hotelShopRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.hoteinshoprequest);
						break;
					}
				case SunbedRequest sunbedRequest:
					{
						itemHolder.TextViewTitle.Text = "Sunbed Request";
						itemHolder.TextViewStatus.Text = "Status: " + sunbedRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(sunbedRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = sunbedRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.sunbedrequest);
						break;
					}

				//RoomServices
				case MealRequest mealRequest:
					{
						itemHolder.TextViewTitle.Text = "Meal Request";
						itemHolder.TextViewStatus.Text = "Status: " + mealRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(mealRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = mealRequest.HaveOnRestaurant ? "On the Restaurant" : "On the Room";
						itemHolder.TextViewTotal.Visibility = ViewStates.Visible;
						itemHolder.TextViewTotal.Text = "Total: " + mealRequest.Total + "€";
						itemHolder.ImageView.SetImageResource(Resource.Drawable.ic_menu_meal_request);
						break;
					}
				case AmenitiesRequest amenitiesRequest:
					{
						itemHolder.TextViewTitle.Text = "Amenities Request";
						itemHolder.TextViewStatus.Text = "Status: " + amenitiesRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(amenitiesRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = amenitiesRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.amenitiesrequest);
						break;
					}
				case ACOnDemandRequest aCOnDemandRequest:
					{
						itemHolder.TextViewTitle.Text = "A/C On Demand Request";
						itemHolder.TextViewStatus.Text = "Status: " + aCOnDemandRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(aCOnDemandRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = aCOnDemandRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.acondeandrequest);
						break;
					}
				case WineCoctailRequest wineCoctailRequest:
					{
						itemHolder.TextViewTitle.Text = "Wine-Coctail Request";
						itemHolder.TextViewStatus.Text = "Status: " + wineCoctailRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(wineCoctailRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = wineCoctailRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.cocktailrequest);
						break;
					}
				case BreakfastInBedRequest breakfastInBedRequest:
					{
						itemHolder.TextViewTitle.Text = "Breakfast In Bed Request";
						itemHolder.TextViewStatus.Text = "Status: " + breakfastInBedRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(breakfastInBedRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = breakfastInBedRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.breakfastinbedrequest);
						break;
					}
				case DoNotDisturbRequest doNotDisturbRequest:
					{
						itemHolder.TextViewTitle.Text = "Do Not Disturb Request";
						itemHolder.TextViewStatus.Text = "Status: " + doNotDisturbRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(doNotDisturbRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = doNotDisturbRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.donotdisturbrequest);
						break;
					}
			}
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context).Inflate(viewType, parent, false);
			return new RequestedServicesViewHolder(itemView);
		}

		public override int GetItemViewType(int position)
		{
			return Resource.Layout.holder_requested_services_request_item;
		}

		public override void OnViewRecycled(Java.Lang.Object holder)
		{
			(holder as RequestedServicesViewHolder)?.DisposeSubscriptions();
			base.OnViewRecycled(holder);
		}

		protected override void Dispose(bool disposing)
		{
			this.RequestedServices = null;
			this.RequestedServiceItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}