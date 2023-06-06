using System;
using System.Collections.Generic;
using System.Security.Policy;
using Api.Interfaces;

namespace Api.Configuration
{
    public class Settings: ISettings
    {
        public string HotelName { get; set; }

        public ApiSettings ApiSettings { get; set; }

        public ConnectionStrings ConnectionStrings { get; set; }

        public StripeSettings StripeSettings { get; set; }

        public SendGridSettings SendGridSettings { get; set; }

        public AzureNotificationsHubSettings AzureNotificationsHubSettings { get; set; }

        public NotificationResources NotificationResources { get; set; }

        public FirebaseSettings FirebaseSettings { get; set; }

        public CostEvaluationSettings CostEvaluationSettings { get; set; }

        public PMSSettings PmsSettings { get; set; }

        public SmartRoomSettings SmartRoomSettings { get; set; }

        public Settings()
        {
            this.ApiSettings = new ApiSettings();
            this.ConnectionStrings = new ConnectionStrings();
            this.StripeSettings = new StripeSettings();
            this.AzureNotificationsHubSettings = new AzureNotificationsHubSettings();
            this.NotificationResources = new NotificationResources();
            this.FirebaseSettings = new FirebaseSettings();
            this.SendGridSettings = new SendGridSettings();
            this.PmsSettings = new PMSSettings();
            this.CostEvaluationSettings = new CostEvaluationSettings();
            this.SmartRoomSettings = new SmartRoomSettings();
        }
    }

    public class CostEvaluationSettings
    {
        public  Dictionary<string,Dictionary<string,MapCircleArea>> TransferRequestCirclesBasedMapSettings { get; set; }
        public Dictionary<string, MapSquareAreaConfiguration> TransferRequestSquareBasedMapSettings { get; set; }
    }

    public class MapSquareAreaConfiguration
    {
        public string FillColor { get; set; }
    }

    public class MapCircleArea
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
        public double Radius { get; set; }
    }

    public class MapSquareArea
    {
        public double TopLeftCornerLat { get; set; }
        public double TopLeftCornerLng { get; set; }

        public double TopRightCornerLat { get; set; }
        public double TopRightCornerLng { get; set; }

        public double BottomLeftCornerLat { get; set; }
        public double BottomLeftCornerLng { get; set; }

        public double BottomRightCornerLat { get; set; }
        public double BottomRightCornerLng { get; set; }

        public int X { get; set; }
        public int Y { get; set; }

        public string Color { get; set; }
        public string Area { get; set; }

        public static MapSquareArea Clone(MapSquareArea mapSquareArea)
        {
            return new MapSquareArea
            {
                X = mapSquareArea.X,

                Y = mapSquareArea.Y,

                TopLeftCornerLat = mapSquareArea.TopLeftCornerLat,
                TopLeftCornerLng = mapSquareArea.TopLeftCornerLng,

                TopRightCornerLat = mapSquareArea.TopRightCornerLat,
                TopRightCornerLng = mapSquareArea.TopRightCornerLng,

                BottomLeftCornerLat = mapSquareArea.BottomLeftCornerLat,
                BottomLeftCornerLng = mapSquareArea.BottomLeftCornerLng,

                BottomRightCornerLat = mapSquareArea.BottomRightCornerLat,
                BottomRightCornerLng = mapSquareArea.BottomRightCornerLng
            };
        }
    }

    public class MapSquareCorner
    {
        public double CornerLat { get; set; }
        public double CornerLng { get; set; }
    }

    public class FirebaseSettings
    {
        public string AuthEmail { get; set; }
        public string AuthPassword { get; set; }
    }

    public class AzureNotificationsHubSettings
    {
        public string FullSharedAccessConnectionString { get; set; }
        public string HubName { get; set; }
    }

    public class NotificationResources
    {
        public string NotificationFrom { get; set; }
        public string NotificationMessage { get; set; }
    }

    public class StripeSettings
    {
        public string StripePublicToken { get; set; }
        public string StripePrivateToken { get; set; }
    }

    public class SendGridSettings
    {
        public string ApiKey { get; set; }

        public string PostUrl { get; set; }
    }

    public class ConnectionStrings
    {
        public string RTHotelConnectionString { get; set; }
    }

    public class ApiSettings
    {
        public ApiSettings()
        {
            this.EventsNotificationsJobSettings = new EventsNotificationsJobSettings();
            this.WeatherNotificationsJobSettings = new WeatherNotificationsJobSettings();
            this.CDNImageCacheJobSettings = new CDNImageCacheJobSettings();
            this.AutoDeclineServiceRequestsJobSettings = new AutoDeclineServiceRequestsJobSettings();
            this.WelcomeNotificationsJobSettings = new WelcomeNotificationsJobSettings();
            this.GoodbyeNotificationsJobSettings = new GoodbyeNotificationsJobSettings();
            this.InProgressRequestsReconciliationJobSettings = new InProgressRequestsReconciliationJobSettings();
            this.DidYouKnowNotificationsJobSettings = new DidYouKnowNotificationsJobSettings();
            this.SwimmingPoolInfoNotificationsJobSettings = new SwimmingPoolInfoNotificationsJobSettings();
            this.SmartRoomLoginSessionUpdateJobSettings = new SmartRoomLoginSessionUpdateJobSettings();
            this.DailyQRCodeReservationsMailToReceptionJobSettings = new DailyQRCodeReservationsMailToReceptionJobSettings();
            this.PartnerNotificationsJobSettings = new PartnerNotificationsJobSettings();
        }

        public EventsNotificationsJobSettings EventsNotificationsJobSettings { get; set; }
        public WeatherNotificationsJobSettings WeatherNotificationsJobSettings { get; set; }
        public CDNImageCacheJobSettings CDNImageCacheJobSettings { get; set; }
        public AutoDeclineServiceRequestsJobSettings AutoDeclineServiceRequestsJobSettings { get; set; }
        public PartnerNotificationsJobSettings PartnerNotificationsJobSettings { get; set; }
        public WelcomeNotificationsJobSettings WelcomeNotificationsJobSettings { get; set; }
        public GoodbyeNotificationsJobSettings GoodbyeNotificationsJobSettings { get; set; }
        public InProgressRequestsReconciliationJobSettings InProgressRequestsReconciliationJobSettings { get; set; }
        public DidYouKnowNotificationsJobSettings DidYouKnowNotificationsJobSettings { get; set; }
        public SmartRoomLoginSessionUpdateJobSettings SmartRoomLoginSessionUpdateJobSettings { get; set; }
        public SwimmingPoolInfoNotificationsJobSettings SwimmingPoolInfoNotificationsJobSettings { get;set;}
        public DailyQRCodeReservationsMailToReceptionJobSettings DailyQRCodeReservationsMailToReceptionJobSettings { get; set; }

        public bool ClientMode { get; set; }
        public string BeachBarConnectionString { get; set; }
        public int PollyRetryCount { get; set; }
        public string ServerApiToken { get; set; }
        public string AdministrationToken { get; set; }
        public string PartnerToken { get; set; }
        public string AdministratorEmail { get; set; }
        public string AdministratorPassword { get; set; }
        public int LoginTimeoutInMinutes { get; set; }
        public string PollyMaxRetryDurationInSeconds { get; set; }
        public int PollyRetryDurationInMinutes { get; set; }
        public int[] PollyMaxRetryDurationInSecondsArray { get { return Array.ConvertAll(PollyMaxRetryDurationInSeconds.Split(','), int.Parse); } }
    }

    public class EventsNotificationsJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class WeatherNotificationsJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class CDNImageCacheJobSettings
    {
        public bool Enabled { get; set; }
        public int Minutes { get; set; }
    }

    public class AutoDeclineServiceRequestsJobSettings
    {
        public bool Enabled { get; set; }
        public string Hours { get; set; }
        public int Minutes { get; set; }
        public int RequestMadeBeforeMinutes { get; set; }
    }

    public class PartnerNotificationsJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class GoodbyeNotificationsJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class InProgressRequestsReconciliationJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class DidYouKnowNotificationsJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class SwimmingPoolInfoNotificationsJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class SmartRoomLoginSessionUpdateJobSettings
    {
        public bool Enabled { get; set; }
        public int Minutes { get; set; }
    }

    public class WelcomeNotificationsJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class DailyQRCodeReservationsMailToReceptionJobSettings
    {
        public bool Enabled { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
    }

    public class PMSSettings
    {
        public PMSSettings()
        {

        }

        public bool PMSReservationsEnabled { get; set; }
        public int PMSReservationsSecondsInterval { get; set; }
        public string PMSUserName { get; set; }
        public string PMSPassword { get; set; }
        public string PMSDomain { get; set; }
        public int SendEmailBeforeCheckInDays { get; set; }
        public bool SendEmailsEnabled { get; set; }
        public string SendEmailMock { get; set; }
    }

    public class SmartRoomSettings
    {
        public Dictionary<string,string> LoginSessionPerRoomNumber { get; set; }
        public Dictionary<string, string> UserIdPerRoomNumber { get; set; }
    }
}
