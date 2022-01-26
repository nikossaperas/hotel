using Hotel.iOS.Helpers;
using System;
using UIKit;
using Framework.Helpers;
using Framework.Common;
using Framework.Models;
using Framework.Interfaces;

namespace Hotel.iOS
{
	public partial class RequestedServicesUITableViewCell : AbstractTableViewCell
	{
		private bool CardViewMade { get; set; }

		public enum RequestedServicesUIButtonsIndex
		{
			ViewButton = 0,
			InProgressButton
		}

		public RequestedServicesUITableViewCell(IntPtr handle) : base(handle)
		{
		}

		public void MakeCardView()
		{
			if (this.CardViewMade)
				return;

			RequestedServicesItemCardUIView.Layer.CornerRadius = 20.0f;
			RequestedServicesItemCardUIView.Layer.BorderWidth = 1;
			RequestedServicesItemCardUIView.Layer.BorderColor = UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0);

			this.RequestedServiceItemInProgressButton.TitleLabel.AdjustsFontForContentSizeCategory = true;

			this.CardViewMade = true;
		}

		public override void BindSubscriptions()
		{			
			this.RequestedServiceItemButton.TouchUpInside -= RequestedServiceItemButton_TouchUpInside;
			this.RequestedServiceItemButton.TouchUpInside += RequestedServiceItemButton_TouchUpInside;

			this.RequestedServiceItemInProgressButton.TouchUpInside -= RequestedServiceItemInProgressButton_TouchUpInside;
			this.RequestedServiceItemInProgressButton.TouchUpInside += RequestedServiceItemInProgressButton_TouchUpInside;

			base.BindSubscriptions();
		}

		private void RequestedServiceItemInProgressButton_TouchUpInside(object sender, EventArgs e)
		{
			var currentController = UIHelpers.GetCurrentViewController();
			if (currentController is AccountViewController accountViewController)
			{
				var currentPagerViewController = accountViewController.GetCurrentController();
				if (currentPagerViewController is RequestedSevicesViewController requestedSevicesViewController)
				{
					requestedSevicesViewController.SelectRow((int)this.Tag, (int)RequestedServicesUIButtonsIndex.InProgressButton);
				}
			}
		}

		private void RequestedServiceItemButton_TouchUpInside(object sender, EventArgs e)
		{
			var currentController = UIHelpers.GetCurrentViewController();
			if (currentController is AccountViewController accountViewController)
			{
				var currentPagerViewController = accountViewController.GetCurrentController();
				if (currentPagerViewController is RequestedSevicesViewController requestedSevicesViewController)
				{
					requestedSevicesViewController.SelectRow((int)this.Tag, (int)RequestedServicesUIButtonsIndex.ViewButton);
				}
			}
		}

		public void UpdateContent(IRequestModel modelItem)
		{
			switch (modelItem)
			{
				case TransferRequest transferRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("TransferRequest"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;
						this.RequestedServiceItemTotalLabel.Hidden = false;
						this.RequestedServiceItemTotalLabel.Text = "Total: " + transferRequest.Total + "€";
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = false;
						this.RequestedServiceItemPaymentMethodUILabel.Text = GetPaymentMethodText(transferRequest.PaymentMethod);
						this.RequestedServiceItemInProgressButton.Hidden = transferRequest.Status != Enums.TransferRequestStatus.InProgress;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Transfer Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + transferRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(transferRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = "From: " + transferRequest.PickUpAddress + "\n" + "To: " + transferRequest.DestinationAddress;
						break;
					}
				case MealRequest mealRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("MealRequest"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;
						this.RequestedServiceItemTotalLabel.Hidden = false;
						this.RequestedServiceItemTotalLabel.Text = "Total: " + mealRequest.Total + "€";
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = false;
						this.RequestedServiceItemPaymentMethodUILabel.Text = GetPaymentMethodText(mealRequest.PaymentMethod);
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Meal Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + mealRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(mealRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = mealRequest.HaveOnRestaurant ? "On the Restaurant" : "On the Room";
						break;
					}
				case SunbedRequest sunbedRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("Sunbed"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;						 
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Sunbed Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + sunbedRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(sunbedRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = sunbedRequest.ActionData;
						break;
					}
				case HotelShopRequest hotelShopRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("HotelShop"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Shop Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + hotelShopRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(hotelShopRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = string.Empty;
						break;
					}
				case EarlyCheckInRequest earlyCheckInRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("EarlyCheckIn"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;
						this.RequestedServiceItemTotalLabel.Hidden = false;
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Early Check In Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + earlyCheckInRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(earlyCheckInRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = "At: " + earlyCheckInRequest.ActionData;

						break;
					}
				case LateCheckOutRequest lateCheckOutRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("LateCheckOut"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Late Check Out Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + lateCheckOutRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(lateCheckOutRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = "At: " + lateCheckOutRequest.ActionData;

						break;
					}
				case BaggageRequest baggageRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("Baggage"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;						 
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Baggage Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + baggageRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(baggageRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = baggageRequest.ActionData;
						break;
					}
				case ACOnDemandRequest acOnDemandRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("AirCondition"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;						 
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemTypeTitleUILabel.Text = "A/C On Demand Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + acOnDemandRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(acOnDemandRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = acOnDemandRequest.ActionData;
						break;
					}
				case WineRequest wineCoctailRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("Coctail"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;
						this.RequestedServiceItemTotalLabel.Hidden = false;
						this.RequestedServiceItemTotalLabel.Text = "Total: " + wineCoctailRequest.Total + "€";
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = false;
						this.RequestedServiceItemPaymentMethodUILabel.Text = GetPaymentMethodText(wineCoctailRequest.PaymentMethod);
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Wine-Cocktail Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + wineCoctailRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(wineCoctailRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = string.Empty;
						break;
					}
				case BreakfastRequest breakfastInBedRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("BreakfastInBed"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;					 
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Breakfast Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + breakfastInBedRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(breakfastInBedRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = string.Empty;
						break;
					}
				case DoNotDisturbRequest doNotDisturbRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("DoNotDisturb"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;						 
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Do Not Disturb Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + doNotDisturbRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(doNotDisturbRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = "Until: " + doNotDisturbRequest.ActionData;

						break;
					}
				case AmenitiesRequest amenitiesRequest:
					{
						this.RequestedServiceItemButton.SetImage(UIImage.FromBundle("Amenities"), forState: UIControlState.Normal);
						this.RequestedServiceItemButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB((float)27.0, (float)49.0, (float)71.0));
						this.RequestedServiceItemButton.ContentMode = UIViewContentMode.ScaleAspectFit;						 
						this.RequestedServiceItemTotalLabel.Hidden = true;
						this.RequestedServiceItemTotalLabel.Text = string.Empty;
						this.RequestedServiceItemPaymentMethodUILabel.Hidden = true;
						this.RequestedServiceItemPaymentMethodUILabel.Text = string.Empty;
						this.RequestedServiceItemInProgressButton.Hidden = true;
						this.RequestedServiceItemTypeTitleUILabel.Text = "Amenities Request";
						this.RequestedServiceItemStatusUILabel.Text = "Status: " + amenitiesRequest.Status.GetDisplayText();
						this.RequestedServiceItemRequestedOnUILAbel.Text = "Requested on: " + Helpers.iOSUtils.GetDateFromUnixTimeMilliseconds(amenitiesRequest.RequestTime).ToString("dd/MM/yyyy HH:mm");
						this.RequestedServiceItemDataUILabel.Text = "Items: " + amenitiesRequest.ActionData;

						break;
					}
				default:
					{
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

		public override void DisposeSubscriptions()
		{
			this.RequestedServiceItemButton.TouchUpInside -= RequestedServiceItemButton_TouchUpInside;
			this.RequestedServiceItemInProgressButton.TouchUpInside -= RequestedServiceItemInProgressButton_TouchUpInside;

			base.DisposeSubscriptions();
		}
	}
}