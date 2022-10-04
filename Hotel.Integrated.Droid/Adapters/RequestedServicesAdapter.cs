using System;
using System.Collections.Generic;
using Android.Runtime;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Hotel.Integrated.Droid.Helpers;
using Hotel.Integrated.Droid.Listeners;
using Hotel.Integrated.Droid.ViewHolders;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	public class RequestedServicesAdapter : RecyclerView.Adapter
	{
		private RequestedServiceItemClickListener requestedServiceItemClickListener;
		private List<IRequestModel> requestedServices;

		public RequestedServicesAdapter(List<IRequestModel> requestedServices)
		{
			this.requestedServices = requestedServices;
		}

		public RequestedServicesAdapter()
		{

		}

		public RequestedServicesAdapter(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetItemClickListener(RequestedServiceItemClickListener clickListener)
		{
			this.requestedServiceItemClickListener = clickListener;
		}

		public override int ItemCount => this.requestedServices == null ? 0 : this.requestedServices.Count;

		public void SetModel(List<IRequestModel> services)
		{
			this.requestedServices = services;
		}

		public List<IRequestModel> GetModel()
		{
			return requestedServices;
		}

		public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
		{
			IRequestModel modelItem = this.requestedServices[position];
			RequestedServicesViewHolder itemHolder = holder as RequestedServicesViewHolder;

			if (itemHolder == null)
				return;

			itemHolder.SetItemClickListener(this.requestedServiceItemClickListener);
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
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.baggagesrequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
				case TransferRequest transferRequest:
					{
						itemHolder.TextViewTitle.Text = "Transfer Request";
						itemHolder.TextViewStatus.Text = "Status: " + transferRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(transferRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = "From: " + transferRequest.PickUpAddress + "\n" + "To: " + transferRequest.DestinationAddress;
						itemHolder.TextViewTotal.Visibility = ViewStates.Visible;
						itemHolder.TextViewTotal.Text = $"Total: {transferRequest.Total}€";
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Visible;
						itemHolder.TextViewPaymentMethod.Text = GetPaymentMethodText(transferRequest.PaymentMethod);
						itemHolder.ImageView.SetImageResource(Resource.Drawable.ic_menu_transfer_request);
						itemHolder.ButtonInProgress.Visibility = transferRequest.Status == Enums.TransferRequestStatus.InProgress ? ViewStates.Visible : ViewStates.Gone;
						break;
					}
				case LateCheckOutRequest lateCheckOutRequest:
					{
						itemHolder.TextViewTitle.Text = "Late Check Out Request";
						itemHolder.TextViewStatus.Text = "Status: " + lateCheckOutRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(lateCheckOutRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = "At: " + lateCheckOutRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.latecheckout);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
				case EarlyCheckInRequest earlyCheckInRequest:
					{
						itemHolder.TextViewTitle.Text = "Early Check In Request";
						itemHolder.TextViewStatus.Text = "Status: " + earlyCheckInRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(earlyCheckInRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = "At: " + earlyCheckInRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.earlycheckin);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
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
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = String.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.hoteinshoprequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
				case SunbedRequest sunbedRequest:
					{
						itemHolder.TextViewTitle.Text = "Sunbed Request";
						itemHolder.TextViewStatus.Text = "Status: " + sunbedRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(sunbedRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = $"Sunbed Number:{sunbedRequest.SunbedNumber} for {sunbedRequest.TimeInterval.GetDisplayText()}";
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = String.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.sunbedrequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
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
						itemHolder.TextViewTotal.Text = $"Total: {mealRequest.Total}€";
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Visible;
						itemHolder.TextViewPaymentMethod.Text = GetPaymentMethodText(mealRequest.PaymentMethod);
						itemHolder.ImageView.SetImageResource(Resource.Drawable.ic_menu_meal_request);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
				case AmenitiesRequest amenitiesRequest:
					{
						itemHolder.TextViewTitle.Text = "Amenities Request";
						itemHolder.TextViewStatus.Text = "Status: " + amenitiesRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(amenitiesRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = "Items: " + amenitiesRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.amenitiesrequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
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
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.acondeandrequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
				case WineRequest wineRequest:
					{
						itemHolder.TextViewTitle.Text = "Wine Request";
						itemHolder.TextViewStatus.Text = "Status: " + wineRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(wineRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewTotal.Visibility = ViewStates.Visible;
						itemHolder.TextViewTotal.Text = $"Total: {wineRequest.Total}€";
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Visible;
						itemHolder.TextViewPaymentMethod.Text = GetPaymentMethodText(wineRequest.PaymentMethod);
						itemHolder.TextViewData.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.cocktailrequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
				case BreakfastRequest breakfastInBedRequest:
					{
						itemHolder.TextViewTitle.Text = "Breakfast Request";
						itemHolder.TextViewStatus.Text = "Status: " + breakfastInBedRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(breakfastInBedRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = string.Empty;
						itemHolder.TextViewData.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.breakfastinbedrequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
				case DoNotDisturbRequest doNotDisturbRequest:
					{
						itemHolder.TextViewTitle.Text = "Do Not Disturb Request";
						itemHolder.TextViewStatus.Text = "Status: " + doNotDisturbRequest.Status.GetDisplayText();
						itemHolder.TextViewRequestedOn.Text = "Requested on: " + DroidUtils.GetDateFromUnixTimeMilliseconds(doNotDisturbRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						itemHolder.TextViewData.Text = "Until: " + doNotDisturbRequest.ActionData;
						itemHolder.TextViewTotal.Visibility = ViewStates.Gone;
						itemHolder.TextViewTotal.Text = string.Empty;
						itemHolder.TextViewPaymentMethod.Visibility = ViewStates.Gone;
						itemHolder.TextViewPaymentMethod.Text = string.Empty;
						itemHolder.ImageView.SetImageResource(Resource.Drawable.donotdisturbrequest);
						itemHolder.ButtonInProgress.Visibility = ViewStates.Gone;
						break;
					}
			}
		}

		private string GetPaymentMethodText(string paymentMethodString)
		{
			if (Enum.TryParse(paymentMethodString, out Enums.PaymentMethods paymentMethod))
			{
				return $"({paymentMethod.GetDisplayText()})";
			}

			return string.Empty;
		}

		public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
		{
			View itemView = LayoutInflater.From(parent.Context)?.Inflate(viewType, parent, false);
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
			this.requestedServices = null;
			this.requestedServiceItemClickListener = null;
			base.Dispose(disposing);
		}
	}
}