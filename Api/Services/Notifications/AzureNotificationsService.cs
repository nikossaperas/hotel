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
		Task<bool> SendWeatherNotification(string from, string message,string tag);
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
			try
			{
				NotificationOutcome result = null;

				//TODO:Pass the notification Id!!

				// iOS
				var alert = "{\"aps\":{" +
							"\"content-available\":1," +
							"\"eventId\":" + id + "," +
							"\"alert\":\"" + message + "\"}}";

				result = await this.Hub.SendAppleNativeNotificationAsync(alert, tag);

				//TODO:Android!

				if (result != null)
				{
					if (!(result.State == NotificationOutcomeState.Abandoned ||
						  result.State == NotificationOutcomeState.Unknown))
					{
						return true;
					}
				}

				return false;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return false;
			}
		}

		public async Task<bool> SendWeatherNotification(string from, string message, string tag)
		{
			try
			{
				NotificationOutcome result = null;

				// iOS
				var alert = "{\"aps\":{" +
							"\"content-available\":1," +							
							"\"alert\":\"" + message + "\"}}";

				result = await this.Hub.SendAppleNativeNotificationAsync(alert, tag);

				//TODO:Android!

				if (result != null)
				{
					if (!(result.State == NotificationOutcomeState.Abandoned ||
						  result.State == NotificationOutcomeState.Unknown))
					{
						return true;
					}
				}

				return false;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return false;
			}
		}
	}
}
