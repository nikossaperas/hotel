using System;
using System.Collections.Generic;

namespace Framework.Common
{
	public static class Constants
	{
		public static string HotelName = "Imperial Hotel";
		public static string HotelAdministrationMail = "nikossaperas@gmail.com";
		public static string MailTo = "support@realtimemechanics.com";
		public static string ContactPhone = "+306942487224";
		public static int CheckInTime = 12;
		public static int CheckOutTime = 12;
		public static string NonCheckedInRoomNumber = "0";
		public static string GoogleMapsAPIKey = "AIzaSyBjD66NJ3e4OPXj-uj007BH1PS9QYu-22A";
		public static int HotelRoomNumbers = 99;
		public static string ApplicationDomain = "www.realtimemechanics.com";
		public static string ApplicationMailerFrom = "ImperialHotel@realtimemechanics.com";//the domain mail must be verified with SendGrid and the mailer User must be also added to the domain provider.
		public static string FirebaseApplicationName = "real-time-hotel.firebaseio.com";
		public static int ThrottleMillisecondsSecondsDuration = 1500;
		public static int ThrottleMillisecondsSecondsNormalDuration = 500;
		public static int ThrottleMillisecondsSecondsCurrentLocationDuration = 1000;
		public static double HotelLatitude = 37.459209;
		public static double HotelLongitude = 25.400639;
		public static double MykonosCenterLatitude = 37.451182;
		public static double MykonosCenterLongitude = 25.387066;
		public static int TransferCostPerKilometer = 3;
		public static List<string> PaymentKeys = new List<string> { "RequestKey", "RequestType" };
		public static string AzureNotificationHubPath = "RTHotelNotificationHub";
		public static int ImageRetryAttempts = 3;
		public static int GetLocationTimeoutMinutes = 3;
		public static int AlertShowDurationSecondsShort = 4;
		public static int AlertShowDurationSecondsLong = 8;
		public static TimeSpan StaticContentExpirationTime = new TimeSpan(10, 0, 0);
		public static int MaxSunbedReservationsPerDay = 3; //TODO:On iOS project use this from the configuration returned from the server
	}
}
