namespace Api.Configuration
{
	public class ApiConfiguration
	{
		public Settings Settings { get; set; }

		public ApiConfiguration()
		{
			this.Settings = new Settings();
		}
	}

	public class ImperialHotelSettings : Settings
	{

	}
}
