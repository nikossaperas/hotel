using Framework.Helpers;

namespace Framework.Common
{
	public static class Enums
	{
		public enum Role
		{
			Administrator = 0,
			MobileClient = 1,
			PartnersAdministrator = 2, //Includes all roles below //TODO:Change the appropriate checks on the mobile apps
			Driver = 3,
			Chef = 4
		}

		public enum BasicServiceRequestsStatus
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

		public enum PaymentStatus
		{
			PaymentActionRequired = 99,
			Paid = 3,
			PaymentFailed = 4,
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
			Paid = (int)PaymentStatus.Paid, //Paid by client
			[DisplayText(Value = "Uncompleted (Payment Failed)")]
			PaymentFailed = (int)PaymentStatus.PaymentFailed, //Payment Failed
			[DisplayText(Value = "Uncompleted (Payment Incomplete)")]
			PaymentActionRequired = (int)PaymentStatus.PaymentActionRequired,//Need to Redirect for the payment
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
			Unknown = -1
		}

		public enum BaggageRequestStatus
		{
			Received = 0,
			Accepted = 1,
			Declined = 2,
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
			Paid = (int)PaymentStatus.Paid, //Paid by client
			[DisplayText(Value = "Uncompleted (Payment Incomplete)")]
			PaymentActionRequired = (int)PaymentStatus.PaymentActionRequired,//Need to Redirect for the payment
			[DisplayText(Value = "Uncompleted (Payment Failed)")]
			PaymentFailed = (int)PaymentStatus.PaymentFailed, //Payment Failed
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
			Unknown = -1
		}

		public enum NotificationType
		{
			RequestedService = 0,
			Event = 1,
			Weather = -99,
			//Welcome = -1,
			//Goodbye = -2,
			//Evaluation = -3
		}

		public static class PaymentType
		{
			public const string TransferRequest = nameof(TransferRequest);//TODO:on iOS needs the plural s

			public const string MealRequest = nameof(MealRequest);
		}

		public enum ThingsToDo
		{
			Rizes,
			Vioma,
			HorseLand,
			AroundMykonos
		}

		public enum TransferInProgressMode
		{
			Client,
			Driver
		}

		public enum HotelServices
		{
			Sunbed,
			HotelShop,
			EarlyCheckIn,
			LateCheckOut,
			Baggage,
			Transfer
		}

		public enum RoomServices
		{
			DoNotDisturb,
			BreakfastInBed,
			WineConctailRequest,
			ACOnDemand,
			Amenities,
			Meal //TODO:on iOS its MealRequest
		}

		public enum PaymentNetwork
		{
			Visa = 4,
			Mastercard = 5,
			Amex = 3
		}

		public enum ImageType
		{
			Home,
			Info,
			Norifiacation,
			MealRequest,
			ThingsToDo
		}

		public enum AmenitiesRequest
		{
			Sleepers,
			Towels,
			ToiletPapper,
			ExtraPillow
		}

		public enum TransferRequestMode
		{
			PickUp = 0,
			Destination = 1,
			RequestTransfer = 2
		}
	}
}
