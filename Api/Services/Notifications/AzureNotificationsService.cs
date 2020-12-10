using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Controllers;
using Api.Interfaces;
using Framework.Interfaces;
using Framework.Models;
using Microsoft.Azure.NotificationHubs;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Services.Notifications
{
	public class AzureNotificationsService : IAzureNotificationsService
	{
		//https://docs.microsoft.com/en-us/azure/notification-hubs/notification-hubs-aspnet-backend-windows-dotnet-wns-notification

		private ApiConfiguration ApiConfiguration { get; set; }

		private IStringLocalizer<HotelController> Localizer { get; set; }

		private ILogger<AzureNotificationsService> Logger { get; set; }

		public NotificationHubClient Hub { get; set; }

		public AzureNotificationsService(IOptionsSnapshot<ApiConfiguration> applicationConfiguration,IStringLocalizer<HotelController> localizer, ILogger<AzureNotificationsService> logger)
		{
			this.ApiConfiguration = applicationConfiguration.Value;
			this.Localizer = localizer;
			this.Logger = logger;
			this.Hub = NotificationHubClient.CreateClientFromConnectionString(this.ApiConfiguration.Settings.AzureNotificationsHubSettings.FullSharedAccessConnectionString, this.ApiConfiguration.Settings.AzureNotificationsHubSettings.HubName);
		}

		public async Task<bool> SendEventNotification(string message, string id, string tag)
		{
			bool iosOutcome = false;
			bool androidOutcome = false;

			// iOS
			try
			{
				string alert = "{\"aps\":{" +
							   "\"content-available\":1," +
							   "\"eventId\":" + id + "," +
							   "\"alert\":\"" + message + "\"}}";

				NotificationOutcome iosResult = await this.Hub.SendAppleNativeNotificationAsync(alert, tag);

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
				string androidNotification = "{\"data\":{" +
											 "\"eventId\":" + id + "," +
											 "\"alert\":\"" + message + "\"}}";

				NotificationOutcome androidResult = await this.Hub.SendFcmNativeNotificationAsync(androidNotification, tag);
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

		public async Task<bool> SendWeatherNotification(string message, string data, string tag)
		{
			bool iosOutcome = false;
			bool androidOutcome = false;

			// iOS
			try
			{

				string alert = "{\"aps\":{" +
							   "\"content-available\":1," +
							   "\"eventId\":" + -99 + "," +
							   "\"data\":\"" + data + "\"," +
							   "\"alert\":\"" + message + "\"}}";

				//Weather Notifications with the same apns-collapse-id will be collapse into the latest notification - Not working!
				Dictionary<string, string> apnsHeaders = new Dictionary<string, string> { { "apns-collapse-id", "-99" } };

				AppleNotification notification = new AppleNotification(alert, apnsHeaders);

				NotificationOutcome iosResult = await this.Hub.SendNotificationAsync(notification, tag);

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
				string androidNotification = "{\"data\":{" +
											 "\"eventId\":" + -99 + "," +
											 "\"data\":\"" + data + "\"," +
											 "\"alert\":\"" + message + "\"}}";
				NotificationOutcome androidResult = await this.Hub.SendFcmNativeNotificationAsync(androidNotification, tag);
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

		public async Task<bool> SendNewServiceRequestNotification<T>(string tag) where T: IRequestModel
		{
			bool androidOutcome = false;

			//Android
			try
			{
				string message;

				if (typeof(T) == typeof(TransferRequest))
				{
					message = Localizer["New_Transfer_Request_Message"];
				}
				else if (typeof(T) == typeof(MealRequest))
				{
					message = Localizer["New_Meal_Request_Message"];
				}
				else
				{
					return false;
				}

				string androidNotification = "{\"data\":{" +
											 "\"eventId\":" + 0 + "," +
											 "\"data\":\"" + string.Empty + "\"," +
											 "\"alert\":\"" + message + "\"}}";

				NotificationOutcome androidResult = await this.Hub.SendFcmNativeNotificationAsync(androidNotification, tag);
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

			return androidOutcome;
		}
	}
}
