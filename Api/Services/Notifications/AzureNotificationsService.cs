using System;
using System.Threading.Tasks;
using Api.Configuration;
using Microsoft.Azure.NotificationHubs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Services.Notifications
{
	public interface IAzureNotificationsService
	{
		Task<bool> SendEventNotification(string from, string message, string id, string tag);
		Task<bool> SendWeatherNotification(string from, string message,string data,string tag);
	}

	public class AzureNotificationsService : IAzureNotificationsService
	{
		//https://docs.microsoft.com/en-us/azure/notification-hubs/notification-hubs-aspnet-backend-windows-dotnet-wns-notification

		public enum NotificationTags
		{
			Everyone,//Everyone that has downloaded the app
			RegisteredClients //Everyone that has downloaded the app and verified the reservation
		}

		private ApiConfiguration ApiConfiguration { get; set; }

		private ILogger<AzureNotificationsService> Logger { get; set; }

		public NotificationHubClient Hub { get; set; }

		public AzureNotificationsService(IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<AzureNotificationsService> logger)
		{
			this.ApiConfiguration = applicationConfiguration.Value;
			this.Logger = logger;
			this.Hub = NotificationHubClient.CreateClientFromConnectionString(this.ApiConfiguration.Settings.AzureNotificationsHubSettings.FullSharedAccessConnectionString, this.ApiConfiguration.Settings.AzureNotificationsHubSettings.HubName);
		}

		public async Task<bool> SendEventNotification(string from, string message, string id, string tag)
		{
			NotificationOutcome iosResult = null;
			NotificationOutcome androidResult = null;

			bool iosOutcome = false;
			bool androidOutcome = false;

			// iOS
			try
			{
				var alert = "{\"aps\":{" +
							"\"content-available\":1," +
							"\"eventId\":" + id + "," +
							"\"alert\":\"" + message + "\"}}";

				iosResult = await this.Hub.SendAppleNativeNotificationAsync(alert, tag);

				if (iosResult != null)
				{
					if (!(iosResult.State == NotificationOutcomeState.Abandoned ||
						  iosResult.State == NotificationOutcomeState.Unknown))
					{
						iosOutcome = true;
					}
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			//Android
			try
			{
				var androidNotification = "{\"data\":{" +
										  "\"eventId\":" + id + "," +
										  "\"alert\":\"" + message + "\"}}";

				androidResult = await this.Hub.SendFcmNativeNotificationAsync(androidNotification, tag);
				if (androidResult != null)
				{
					if (!(androidResult.State == NotificationOutcomeState.Abandoned ||
						  androidResult.State == NotificationOutcomeState.Unknown))
					{
						androidOutcome = true;
					}
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			return iosOutcome && androidOutcome;
		}

		public async Task<bool> SendWeatherNotification(string from, string message,string data,string tag)
		{

			NotificationOutcome iosResult = null;
			NotificationOutcome androidResult = null;

			bool iosOutcome = false;
			bool androidOutcome = false;

			// iOS
			try
			{
				var alert = "{\"aps\":{" +
							"\"content-available\":1," +
							"\"eventId\":" + -99 + "," +
							"\"data\":\"" + data + "\"," +
							"\"alert\":\"" + message + "\"}}";

				iosResult = await this.Hub.SendAppleNativeNotificationAsync(alert, tag);

				if (iosResult != null)
				{
					if (!(iosResult.State == NotificationOutcomeState.Abandoned ||
						  iosResult.State == NotificationOutcomeState.Unknown))
					{
						iosOutcome = true;
					}
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			//Android
			try
			{
				var androidNotification = "{\"data\":{" +
										  "\"eventId\":" + -99 + "," +
										  "\"data\":\"" + data + "\"," +
										  "\"alert\":\"" + message + "\"}}";
				androidResult = await this.Hub.SendFcmNativeNotificationAsync(androidNotification, tag);
				if (androidResult != null)
				{
					if (!(androidResult.State == NotificationOutcomeState.Abandoned ||
						  androidResult.State == NotificationOutcomeState.Unknown))
					{
						androidOutcome = true;
					}
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			return iosOutcome && androidOutcome;
		}
	}
}
