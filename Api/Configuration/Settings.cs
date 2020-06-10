namespace Api.Configuration
{
	public class Settings
	{
		public ApiSettings ApiSettings { get; set; }

		public Settings()
		{
			this.ApiSettings = new ApiSettings();
		}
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
		public string Hour { get; set; }
		public string Minutes { get; set; }
	}
}
