using System;
using System.Collections.Generic;

namespace Framework.Common
{
	public static class Constants
	{
		public static string HotelName = "Anatolia Hotel";
		public static string HotelAdministrationMail = "nikossaperas@gmail.com"; 
		public static string MailTo = "info@hotelanatolia.gr";
		public static string ContactPhone = "+306977485013";
        public static int CheckInTime = 15;
        public static int CheckOutTime = 23;
        public static string NonCheckedInRoomNumber = "0";
        public static string GoogleMapsAPIKey = "AIzaSyBjD66NJ3e4OPXj-uj007BH1PS9QYu-22A";//TODO: This is the Google maps api key used on Develop
        public static int HotelRoomNumbers = 99;
		public static string ApplicationDomain = "saperasnikos-002-site1.itempurl.com";
		public static string ApplicationMailerFrom = "AnatoliaHotel@realtimemechanics.com";//the domain mail must be verified with SendGrid and the mailer User must be also added to the domain provider.
		public static string FirebaseApplicationName = "anatolia-hotel-354712-default-rtdb.firebaseio.com";
		public static int ThrottleMillisecondsSecondsDuration = 1500;
		public static int ThrottleMillisecondsSecondsNormalDuration = 500;
		public static int ThrottleMillisecondsSecondsCurrentLocationDuration = 1000;
		public static double HotelLatitude = 37.44642285846638;
		public static double HotelLongitude = 25.394822203698766;
		public static double MykonosCenterLatitude = 37.451182;
		public static double MykonosCenterLongitude = 25.387066;
		public static int TransferCostPerKilometer = 3;
		public static List<string> PaymentKeys = new List<string> { "RequestKey", "RequestType" };
		public static string AzureNotificationHubPath = "anatoliahotelnotificationhub";
		public static int ImageRetryAttempts = 3;
		public static int GetLocationTimeoutMinutes = 3;
		public static int AlertShowDurationSecondsShort = 4;
		public static int AlertShowDurationSecondsLong = 8;
		public static TimeSpan StaticContentExpirationTime = new TimeSpan(10, 0, 0);
		public static int MaxSunbedReservationsPerDay = 3; //TODO:On iOS project use this from the configuration returned from the server
	}
}
