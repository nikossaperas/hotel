using System.Collections.Generic;

namespace Framework.Common
{
	public static class Constants
	{
		public static string HotelName = "Ilianthos Houses";
		public static string MailTo = "support@realtimemechanics.com";
		public static string ContactPhone = "+306942487224";
		public static int HotelRoomNumbers = 99;
		public static string ApplicationDomain = "www.realtimemechanics.com";
		public static string ApplicationMailerFrom = "services@realtimemechanics.com";
		public static string FirebaseApplicationName = "real-time-hotel.firebaseio.com";
		public static int ThrottleMillisecondsSecondsDuration = 1500;
		public static int ThrottleMillisecondsSecondsCurrentLocationDuration = 1000;
		public static double HotelLatitude = 37.459209;
		public static double HotelLongitude = 25.400639;
		public static double MykonosCenterLatitude = 37.451182;
		public static double MykonosCenterLongitude = 25.387066;
		public static int TransferCostPerKilometer = 3;
		public static List<string> PaymentKeys = new List<string> { "RequestKey", "RequestType", "FirebaseUserToken", "ClosePaymentAfterResponse" };
		public static string AzureNotificationHubPath = "RTHotelNotificationHub";

		//TODO: Check these: They are used in iOS but not in Android
		public static int GetLocationTimeoutMinutes = 3;
		public static int ImageRetryAttempts = 3;
		public static int AlertShowDurationSeconds = 4;
	}
}
