using Framework.Helpers;

namespace Framework.Common
{
	public static class Enums
	{
		public enum Role
		{
			Administrator = 0,
			MobileClient = 1,
			PartnersAdministrator = 2, //Includes all roles below
			Driver = 3,
			Chef = 4
		}

		public enum BasicServiceRequestsStatus
		{
			[DisplayText(Value = "Received")]
			Received = 0,//Received the request
			[DisplayText(Value = "Pending")]
			Keep = 1,//Keep by client
			[DisplayText(Value = "Uncompleted (Canceled)")]
			UserCanceled = 2,//Canceled by client
			[DisplayText(Value = "System Canceled")]
			SystemCanceled = 3,//Canceled by the system(hotel stuff or reconciliation process)
			[DisplayText(Value = "Declined")]
			Declined = 4,//Declined by stuff
			[DisplayText(Value = "Accepted")]
			Accepted = 5,//Accepted by stuff 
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
			PartnerCanceled = 7,//The chef for any reason canceled the request
			[DisplayText(Value = "Auto Canceled")]
			SystemCanceled = 8, // The System Reconciliation Process determined that it should be canceled
			[DisplayText(Value = "Completed")]
			Completed = 9,//Done - The chef prepared the order
			[DisplayText(Value = "System Error")]
			Unknown = -1
		}

		public enum WineRequestStatus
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
			PartnerCanceled = 7,//The bar personel for any reason canceled the request
			[DisplayText(Value = "Auto Canceled")]
			SystemCanceled = 8, // The System Reconciliation Process determined that it should be canceled
			[DisplayText(Value = "Completed")]
			Completed = 9,//Done - The bar personel prepared the order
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
			RequestedServiceStatusUpdate = -1,
			Welcome = -2,
			Goodbye = -3,
			DidYouKnow = -4,
			ECheckIn = -5,
			ComplaintReply = -6,
            SwimmingPoolInfo = -7
        }

		public enum RoomTypes
		{
			Helios = 0,
			Anthos = 1,
			Faethon = 2
		}

		public enum ComplaintStatus
		{
			[DisplayText(Value = "New")]
			New = 0,
			[DisplayText(Value = "Ignored")]
			Ignored = 1,
			[DisplayText(Value = "Replied")]
			Replied = 2
		}

		public static class PaymentType
		{
			public const string TransferRequest = nameof(TransferRequest);

			public const string MealRequest = nameof(MealRequest);

			public const string WineRequest = nameof(WineRequest);
		}

		public enum PaymentMethods
		{
			[DisplayText(Value = "Room Charge")]
			ChargeTheRoom,
			[DisplayText(Value = "Credit Card")]
			CreditCard
		}

		public enum ThingsToDo
		{
            [DisplayText(Value = "Rizes")]
            Rizes,
            [DisplayText(Value = "Vioma")]
            Vioma,
            [DisplayText(Value = "Horse Land")]
            HorseLand,
            [DisplayText(Value = "Around Mykonos")]
            AroundMykonos,
            [DisplayText(Value = "Cruises")]
            Cruises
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
			Breakfast,
			Wine,
			ACOnDemand,
			Amenities,
			Meal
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
			ThingsToDo,
			BarProduct,
			Common
		}

		public enum AmenitiesRequest
		{			
			Towels,
			ToiletPapper,
			ExtraPillow,
			Shampoo,
			ShowerGel
		}

		public enum TransferRequestMode
		{
			PickUp = 0,
			Destination = 1,
			RequestTransfer = 2
		}

		public enum CacheItem
		{
			RoomsModel,
			BreakfastMenu,
			Events,
			InformationItems,
			HotelConfiguration,
			HotelShopProducts
		}

		public enum SunbedRequestTimeInterval
		{
			[DisplayText(Value = "9am-11am")]
			[TimeIntervalMetaData(StartingTime = 9, EndingTime = 11)]
			Zero,
			[DisplayText(Value = "12am-14am")]
			[TimeIntervalMetaData(StartingTime = 12, EndingTime = 14)]
			One,
			[DisplayText(Value = "16am-18am")]
			[TimeIntervalMetaData(StartingTime = 16, EndingTime = 18)]
			Two,
			[DisplayText(Value = "19am-21am")]
			[TimeIntervalMetaData(StartingTime = 19, EndingTime = 21)]
			Three
		}

		public class TimeIntervalMetaData : EnumAttribute
		{
			public int StartingTime { get; set; }
			public int EndingTime { get; set; }
		}

		public enum SunbedReservationStatus
		{
			ReservedFromCurrentRoom,
			Reservable,
			NotReservable,
			Selected,
			PassedTime
		}

		public enum ImageWidthRoundedDimensions
		{		
			W256 = 256,
			W460 = 460,
			W640 = 640,
			W800 = 800,
			W1080 = 1080,
			W1280 = 1280,
			W1400 = 1400,
			W1600 = 1600
		}

		public enum ImageHeightRoundedDimensions
		{			
			H100 = 100,
			H200 = 200,
			H400 = 400,
			H600 = 600,
			H800 = 800,
			H1024 = 1024,
			H1200 = 1200,
			H1400 = 1400
		}

		public enum PartnerNotificationProcessStatus
		{
			UnProcessed,
			Processing,
			Processed,
		}
	}
}
