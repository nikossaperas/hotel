using System;
using System.Reflection;

namespace IlianthosHouses.Helpers
{
	public class Enums
	{
		public enum Storyboards
		{
			Launch,
			Main
		}

		public enum TransferInProgressMode
		{
			Client,
			Driver
		}

		public enum Controllers
		{
			SplashViewViewController,
			MainController,
			HomeViewController,
            HouseViewController,
			ContactViewController,
			FullMapViewController,
			AmenitiesViewController,
			MykonosPopoverMenuViewController,
			ReservationViewController,
			AccountViewController,
			RequestedSevicesViewController,
			ServicesViewController,
			PaymentViewController,
            TransferInProgressViewController,
			ThingsToDoViewController,
			MapViewController,
			EventsViewController,
			TransferRequestViewController,
			MealRequestViewController,
			MealRequestItemViewController,
			MealRequestBasketViewController,
			CustomAlertViewController,
			NotesViewController,
            CustomWebViewController,
            EventViewController,
			InformationViewController,
			InformationItemsViewController,
			DoNotDisturbViewController,
			BreakfastInBedViewController,
			AmenitiesRequestViewController,
			EarlyCheckInLateCheckOutViewController,
			WhetherNotificationUIViewController,
			BaggageRequestViewController,
			MealRequestDetailsViewController,
			TransferRequestDetailsViewController
		}

		public enum TabItems
		{
			Home,
			Services,
			Account,
			Mykonos
		}

		public enum NavigationControllers
		{
			HomeUINavigationController,
			ServicesUINavigationController,
			AccountUINavigationController,			
			MykonosUINavigationController,
        }

		public enum StaticObjectsKeys
		{
			HouseModels
		}

        public enum Houses
        {
            Helios = 0,
            Anthos = 1,
            Faethon = 2
        }

        public enum TransferRequestMode
        {
	        PickUp = 0,
	        Destination = 1,
	        RequestTransfer = 2
        }

        public enum PaymentType
        {
	        TransferRequests,
	        MealRequests
        }

		public enum TransferRequestStatus
		{
			[DisplayText(Value = "Received")]
			Received = 0,//Received the request
			[DisplayText(Value = "Accepted (Unfulfilled Payment)")]
			Accepted = 1,//Accepted by driver to fulfill the request
			[DisplayText(Value = "Declined")]
			Declined = 2,//Declined by driver
			[DisplayText(Value = "Paid")]
			Paid = 3, //Paid by client
			[DisplayText(Value = "Uncompleted (Payment Incomplete)")]
			PaymentActionRequired = 99,//Need to Redirect for the payment
			[DisplayText(Value = "Uncompleted (Payment Failed)")]
			PaymentFailed = 4, //Payment Failed
			[DisplayText(Value = "Pending")]
			Pending = 5,//Driver saw the payment and set request as Pending 
			[DisplayText(Value = "InProgress")]
			InProgress = 6, //Driver started driving -> InProgress	- before the client entered the car
			[DisplayText(Value = "Uncompleted (Canceled)")]
			UserCanceled = 7,//Canceled by client
			[DisplayText(Value = "Canceled")]
			DriverCanceled = 8,//The driver for any reason canceled the request
			[DisplayText(Value = "Auto Canceled")]
			SystemCanceled = 9, // The System Reconciliation Process determined that it should be canceled
			[DisplayText(Value = "Completed")]
			Completed = 10,//Done - The client entered the car
			[DisplayText(Value = "System Error")]
			Unknown = 11
		}

		public enum MealRequestStatus
		{
			[DisplayText(Value = "Received")]
			Received = 0,//Received the request
			[DisplayText(Value = "Accepted (Unfulfilled Payment)")]
			Accepted = 1,//Accepted by chef to fulfill the request
			[DisplayText(Value = "Declined")]
			Declined = 2,//Declined by chef
			[DisplayText(Value = "Paid")]
			Paid = 3, //Paid by client
			[DisplayText(Value = "Uncompleted (Payment Failed)")]
			PaymentFailed = 4, //Payment Failed
			[DisplayText(Value = "Uncompleted (Payment Incomplete)")]
			PaymentActionRequired = 99,//Need to Redirect for the payment
			[DisplayText(Value = "Pending")]
			Pending = 5,//Chef saw the payment and set request as Pending 
			[DisplayText(Value = "Uncompleted (Canceled)")]
			UserCanceled = 6,//Canceled by client
			[DisplayText(Value = "Canceled")]
			DriverCanceled = 7,//The chef for any reason canceled the request
			[DisplayText(Value = "Auto Canceled")]
			SystemCanceled = 8, // The System Reconciliation Process determined that it should be canceled
			[DisplayText(Value = "Completed")]
			Completed = 9,//Done - The chef prepared the order
			[DisplayText(Value = "System Error")]
			Unknown = 10
		}

		public enum ServiceRequestStatus
        {
			[DisplayText(Value = "Received")]
			Received = 0,//Received the request
			[DisplayText(Value = "Accepted")]
			Accepted = 1,//Accepted by stuff to fulfill the request
			[DisplayText(Value = "Declined")]
			Declined = 2,//Declined by stuff
			[DisplayText(Value = "Uncompleted (Canceled)")]
			UserCanceled = 6,//Canceled by client
		}

		public enum InfoOptions
		{
			Restaurants,
			Museums,
			Souvenirs,
			Transportation
		}

		public enum ThingsToDo
		{
			Rizes,
			Vioma,
			HorseLand,
			AroundMykonos
		}

		public enum Account
        {
			VerifyReservation,
			RequestedServices
        }

		public enum HotelServices
        {
			Sunbed,
			HotelShop,
			EarlyCheckIn,
			LateCheckOut,
			Baggage,
			TransferRequest
        }

		public enum RoomServices
        {
			DoNotDisturb,
			BreakfastInBed,
			WineConctailRequest,
			ACOnDemand,
			Amenities,
			MealRequest
        }

		public enum AmenitiesRequest
        {
			Sleepers,
			Towels,
			ToiletPapper,
			ExtraPillow
        }		
	}

	#region Enum Helpers
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class EnumAttribute : Attribute
	{
		public EnumAttribute()
		{
		}
	}

	public class DisplayText : EnumAttribute
	{
		public string Value { get; set; }
	}

	public static class EnumExtension
	{
		public static string GetDisplayText(this Enum value)
		{
			Type type = value.GetType();
			FieldInfo fieldInfo = type.GetField(value.ToString());
			var atts = (EnumAttribute[])fieldInfo.GetCustomAttributes(typeof(EnumAttribute), false);
			return atts.Length > 0 ? (atts[0] as DisplayText)?.Value : value.ToString();
		}
	}
    #endregion
}