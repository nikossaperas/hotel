using System;
using System.Collections.Generic;

namespace Framework.Interfaces
{
    public interface IConstants
    {
        string HotelName { get; }
        string HotelAdministrationMail { get; }
        string MailTo { get; }
        string ContactPhone { get; }
        int CheckInTime { get; }
        int CheckOutTime { get; }
        string NonCheckedInRoomNumber { get; }
        string GoogleMapsAPIKey { get; }
        int HotelRoomNumbers { get; }
        string ApplicationDomain { get; }
        string ApplicationMailerFrom { get; }
        string FirebaseApplicationName { get; }
        int ThrottleMillisecondsSecondsDuration { get; }
        int ThrottleMillisecondsSecondsNormalDuration { get; }
        int ThrottleMillisecondsSecondsCurrentLocationDuration { get; }
        double HotelLatitude { get; }
        double HotelLongitude { get; }
        double MykonosCenterLatitude { get; }
        double MykonosCenterLongitude { get; }
        int TransferCostPerKilometer { get; }
        List<string> PaymentKeys { get; }
        string AzureNotificationHubPath { get; }
        int ImageRetryAttempts { get; }
        int GetLocationTimeoutMinutes { get; }
        int AlertShowDurationSecondsShort { get; }
        int AlertShowDurationSecondsLong { get; }
        TimeSpan StaticContentExpirationTime { get; }
        int MaxSunbedReservationsPerDay { get; }
    }
}

