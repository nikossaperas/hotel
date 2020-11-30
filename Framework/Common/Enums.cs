using System;
using System.Reflection;

namespace Framework.Common
{
	public static class Enums
	{
		public enum Role
		{
			Administrator = 0,
			Partner = -1,//Includes all roles below //TODO:Change the appropriate checks on the mobile apps
			Driver = 1,
			Chef = 2
		}
		public enum BasicServiceRequestsStatus
		{
			Received = 0,//Received the request
			Accepted = 1,//Accepted by stuff to fulfill the request
			Declined = 2,//Declined by stuff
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
			Received = 0,//Received the request
			Accepted = 1,//Accepted by chef to fulfill the request
			Declined = 2,//Declined by chef
			PaymentActionRequired = (int)PaymentStatus.PaymentActionRequired,//Need to Redirect for the payment
			Paid = (int)PaymentStatus.Paid, //Paid by client
			PaymentFailed = (int)PaymentStatus.PaymentFailed, //Payment Failed
			Pending = 5,//Chef saw the payment and set request as Pending 
			UserCanceled = 6,//Canceled by client
			DriverCanceled = 7,//The chef for any reason canceled the request
			SystemCanceled = 8, // The System Reconciliation Process determined that it should be canceled
			Completed = 9,//Done - The chef prepared the order
			Unknown = -1,			
		}

		public enum BaggageRequestStatus
		{
			Received = 0, 
			Accepted = 1,
			Declined = 2,
		}

		public enum TransferRequestStatus
		{
			Received = 0,//Received the request
			Accepted = 1,//Accepted by driver to fulfill the request
			Declined = 2,//Declined by driver
			PaymentActionRequired = (int)PaymentStatus.PaymentActionRequired,//Need to Redirect for the payment
			Paid = (int)PaymentStatus.Paid, //Paid by client
			PaymentFailed = (int)PaymentStatus.PaymentFailed, //Payment Failed
			Pending = 5,//Driver saw the payment and set request as Pending 
			InProgress = 6, //Driver started driving -> InProgress	- before the client entered the car
			UserCanceled = 7,//Canceled by client
			DriverCanceled = 8,//The driver for any reason canceled the request
			SystemCanceled = 9, // The System Reconciliation Process determined that it should be canceled
			Completed = 10,//Done - The client entered the car - show mesagge 'have a nice ride'
			Unknown = -1
		}

		public enum NotificationType
		{
			Event,
			Weather
		}

		public static class PaymentType
		{
			public const string TransferRequest = nameof(TransferRequest);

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
			EnumAttribute[] atts = (EnumAttribute[])fieldInfo.GetCustomAttributes(typeof(EnumAttribute), false);
			return atts.Length > 0 ? (atts[0] as DisplayText)?.Value : value.ToString();
		}
	}

	#endregion
}
