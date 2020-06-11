namespace Api.Configuration
{
	public class Settings
	{
		public ApiSettings ApiSettings { get; set; }

		public AzureNotificationsHubSettings AzureNotificationsHubSettings { get; set; }

		public Settings()
		{
			this.ApiSettings = new ApiSettings();
			this.AzureNotificationsHubSettings = new AzureNotificationsHubSettings();
		}
	}

	public class AzureNotificationsHubSettings
	{
		public string FullSharedAccessConnectionString { get; set; }
		public string HubName { get; set; }
	}

	public class ApiSettings
	{
		public ApiSettings()
		{
			this.EventsNotificationsTime = new EventsNotificationsTime();
		}

		public EventsNotificationsTime EventsNotificationsTime { get; set; }
	}

	public class EventsNotificationsTime
	{
		public int Hour { get; set; }
		public int Minutes { get; set; }
	}
}
