using System.Collections.Generic;

namespace Framework.Common
{
	public static class Constants
	{
		public static string HotelName = "Ilianthos Houses";
		public static string MailTo = "ilianthoshouses@gmail.com";
		public static string ContactPhone = "+306942487224";
		public static int ThrottleMillisecondsSecondsDuration = 1500;
		public static int ThrottleMillisecondsSecondsCurrentLocationDuration = 1000;
		public static double HotelLatitude = 37.459209;
		public static double HotelLongitude = 25.400639;
		public static int TransferCostPerKilometer = 3;
		public static List<string> PaymentKeys = new List<string> { "RequestKey", "RequestType", "FirebaseUserToken", "ClosePaymentAfterResponse" };
	}
}
