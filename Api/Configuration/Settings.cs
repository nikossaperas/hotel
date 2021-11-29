using System;

namespace Api.Configuration
{
	public class Settings
	{
		public ApiSettings ApiSettings { get; set; }

		public ConnectionStrings ConnectionStrings { get; set; }

		public StripeSettings StripeSettings { get; set; }

		public SendGridSettings SendGridSettings { get; set; }

		public AzureNotificationsHubSettings AzureNotificationsHubSettings { get; set; }

		public NotificationResources NotificationResources { get; set; }

		public FirebaseSettings FirebaseSettings { get; set; }

		public ProtelSettings ProtelSettings { get; set; }

		public PMSSettings PmsSettings { get; set; }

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
			this.ProtelSettings = new ProtelSettings();
		}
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
			this.EventsNotificationsTime = new EventsNotificationsTime();
			this.WeatherNotificationsTime = new WeatherNotificationsTime();
			this.WelcomeNotificationsTime = new WelcomeNotificationsTime();
			this.GoodbyeNotificationsTime = new GoodbyeNotificationsTime();
			this.InProgressRequestsReconciliation = new InProgressRequestsReconciliation();
			this.DidYouKnowNotifications = new DidYouKnowNotifications();
		}

		public EventsNotificationsTime EventsNotificationsTime { get; set; }
		public WeatherNotificationsTime WeatherNotificationsTime { get; set; }
		public WelcomeNotificationsTime WelcomeNotificationsTime { get; set; }
		public GoodbyeNotificationsTime GoodbyeNotificationsTime { get; set; }

		public InProgressRequestsReconciliation InProgressRequestsReconciliation { get;set;}

		public DidYouKnowNotifications DidYouKnowNotifications { get; set;}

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

	public class EventsNotificationsTime
	{
		public bool Enabled { get; set; }
		public int Hour { get; set; }
		public int Minutes { get; set; }
	}

	public class WeatherNotificationsTime
	{
		public bool Enabled { get; set; }
		public int Hour { get; set; }
		public int Minutes { get; set; }
	}

	public class GoodbyeNotificationsTime
	{
		public bool Enabled { get; set; }
		public int Hour { get; set; }
		public int Minutes { get; set; }
	}

	public class InProgressRequestsReconciliation
	{
		public bool Enabled { get; set; }
		public int Hour { get; set; }
		public int Minutes { get; set; }
	}

	public class DidYouKnowNotifications
	{
		public bool Enabled { get; set; }
		public int Hour { get; set; }
		public int Minutes { get; set; }
	}

	public class WelcomeNotificationsTime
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

		public bool CreatePMSReservationsEnabled { get; set; }
		public int CreatePMSReservationsSecondsInterval { get; set; }
	}

	public class ProtelSettings
	{
		public string AuthorizationToken { get; set; }

		public string HotelId { get; set; }
	}
}
