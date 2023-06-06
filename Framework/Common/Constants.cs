using System;
using System.Collections.Generic;
using Framework.Interfaces;

namespace Framework.Common
{
    public class ImperialHotelConstants : IConstants
    {
        public string HotelName { get => "Imperial Hotel"; }
        public string HotelAdministrationMail { get => "nikossaperas@gmail.com"; }
        public string MailTo { get => "support@realtimemechanics.com"; }
        public string ContactPhone { get => "+306942487224"; }
        public int CheckInTime { get => 12; }
        public int CheckOutTime { get => 12; }
        public string NonCheckedInRoomNumber { get => "0"; }
        public string GoogleMapsAPIKey { get => "AIzaSyBjD66NJ3e4OPXj-uj007BH1PS9QYu-22A"; }
        public int HotelRoomNumbers { get => 99; }
        public string ApplicationDomain { get => "www.realtimemechanics.com"; }
        public string ApplicationMailerFrom { get => "ImperialHotel@realtimemechanics.com"; }//the domain mail must be verified with SendGrid and the mailer User must be also added to the domain provider.
        public string FirebaseApplicationName { get => "real-time-hotel.firebaseio.com"; }
        public int ThrottleMillisecondsSecondsDuration { get => 1500; }
        public int ThrottleMillisecondsSecondsNormalDuration { get => 500; }
        public int ThrottleMillisecondsSecondsCurrentLocationDuration { get => 1000; }
        public double HotelLatitude { get => 37.459209; }
        public double HotelLongitude { get => 25.400639; }
        public double MykonosCenterLatitude { get => 37.451182; }
        public double MykonosCenterLongitude { get => 25.387066; }
        public int TransferCostPerKilometer { get => 3; }
        public List<string> PaymentKeys { get => new List<string> { "RequestKey", "RequestType" }; }
        public string AzureNotificationHubPath { get => "RTHotelNotificationHub"; }
        public int ImageRetryAttempts { get => 3; }
        public int GetLocationTimeoutMinutes { get => 3; }
        public int AlertShowDurationSecondsShort { get => 4; }
        public int AlertShowDurationSecondsLong { get => 8; }
        public TimeSpan StaticContentExpirationTime { get => new TimeSpan(10, 0, 0); }
        public int MaxSunbedReservationsPerDay { get => 3; } //TODO:On iOS project use this from the configuration returned from the server
    }
}
