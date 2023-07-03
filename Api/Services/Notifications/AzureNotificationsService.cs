using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;
using Microsoft.Azure.NotificationHubs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using static Framework.Common.Enums;

namespace Api.Services.Notifications
{
    public class AzureNotificationsService : MultitenantServiceBase, IAzureNotificationsService
    {
        //https://docs.microsoft.com/en-us/azure/notification-hubs/notification-hubs-aspnet-backend-windows-dotnet-wns-notification

        private ILogger<AzureNotificationsService> Logger { get; set; }

        private NotificationHubClient _hub;
        public NotificationHubClient Hub { get { return _hub ?? NotificationHubClient.CreateClientFromConnectionString(this.ApiConfiguration.Settings.AzureNotificationsHubSettings.FullSharedAccessConnectionString, this.ApiConfiguration.Settings.AzureNotificationsHubSettings.HubName); } set { _hub = value; } }

        public AzureNotificationsService(ILogger<AzureNotificationsService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex)
            : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.Logger = logger;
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

            this.Logger.LogInformation($"{nameof(SendEventNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendEventNotification)} on tag {tag} iOS:{iosOutcome} ");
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
                               "\"eventId\":" + (int)NotificationType.Weather + "," +
                               "\"data\":\"" + data + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                //Weather Notifications with the same apns-collapse-id will be collapse into the latest notification - Not working!
                Dictionary<string, string> apnsHeaders = new Dictionary<string, string> { { "apns-collapse-id", "-98" } };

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
                                             "\"eventId\":" + (int)NotificationType.Weather + "," +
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

            this.Logger.LogInformation($"{nameof(SendWeatherNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendWeatherNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;
        }

        public async Task<bool> SendWelcomeNotification(string message, string tag)
        {
            bool iosOutcome = false;
            bool androidOutcome = false;

            // iOS
            try
            {

                string alert = "{\"aps\":{" +
                               "\"content-available\":1," +
                               "\"eventId\":" + (int)NotificationType.Welcome + "," +
                               "\"data\":\"" + string.Empty + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                //Welcome Notifications with the same apns-collapse-id will be collapse into the latest notification - Not working!
                Dictionary<string, string> apnsHeaders = new Dictionary<string, string> { { "apns-collapse-id", "-97" } };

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
                                             "\"eventId\":" + (int)NotificationType.Welcome + "," +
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

            this.Logger.LogInformation($"{nameof(SendWelcomeNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendWelcomeNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;
        }

        public async Task<bool> SendGoodbyeNotification(string message, string tag)
        {
            bool iosOutcome = false;
            bool androidOutcome = false;

            // iOS
            try
            {

                string alert = "{\"aps\":{" +
                               "\"content-available\":1," +
                               "\"eventId\":" + (int)NotificationType.Goodbye + "," +
                               "\"data\":\"" + string.Empty + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                //Welcome Notifications with the same apns-collapse-id will be collapse into the latest notification - Not working!
                Dictionary<string, string> apnsHeaders = new Dictionary<string, string> { { "apns-collapse-id", "-96" } };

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
                                             "\"eventId\":" + (int)NotificationType.Goodbye + "," +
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

            this.Logger.LogInformation($"{nameof(SendGoodbyeNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendGoodbyeNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;
        }

        public async Task<bool> SendNewServiceRequestNotification(string message, string tag)
        {
            bool androidOutcome = false;

            //Android
            try
            {
                string androidNotification = "{\"data\":{" +
                                             "\"eventId\":" + (int)NotificationType.RequestedService + "," +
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

            this.Logger.LogInformation($"{nameof(SendNewServiceRequestNotification)} on tag {tag} Android:{androidOutcome} ");

            return androidOutcome;
        }

        public async Task<bool> SendStatusUpdateServiceRequestNotification(string message, string data, string tag)
        {
            bool iosOutcome = false;
            bool androidOutcome = false;

            // iOS
            try
            {

                string alert = "{\"aps\":{" +
                               "\"content-available\":1," +
                               "\"eventId\":" + (int)NotificationType.RequestedServiceStatusUpdate + "," +
                               "\"data\":\"" + data + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                AppleNotification notification = new AppleNotification(alert);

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
                                             "\"eventId\":" + (int)NotificationType.RequestedServiceStatusUpdate + "," +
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

            this.Logger.LogInformation($"{nameof(SendStatusUpdateServiceRequestNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendStatusUpdateServiceRequestNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;
        }

        public async Task<bool> SendDidYouKnowNotification(string message, string tag)
        {
            bool iosOutcome = false;
            bool androidOutcome = false;

            // iOS
            try
            {
                string alert = "{\"aps\":{" +
                               "\"content-available\":1," +
                               "\"eventId\":" + (int)NotificationType.DidYouKnow + "," +
                               "\"data\":\"" + string.Empty + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                //DidYouKnow Notifications with the same apns-collapse-id will be collapse into the latest notification - Not working!
                Dictionary<string, string> apnsHeaders = new Dictionary<string, string> { { "apns-collapse-id", "-95" } };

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
                                             "\"eventId\":" + (int)NotificationType.DidYouKnow + "," +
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

            this.Logger.LogInformation($"{nameof(SendDidYouKnowNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendDidYouKnowNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;

        }

        public async Task<bool> SendSwimmingPoolInfoNotification(string message, string tag)
        {
            bool iosOutcome = false;
            bool androidOutcome = false;

            // iOS
            try
            {
                string alert = "{\"aps\":{" +
                               "\"content-available\":1," +
                               "\"eventId\":" + (int)NotificationType.SwimmingPoolInfo + "," +
                               "\"data\":\"" + string.Empty + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                //SwimmingPoolInfo Notifications with the same apns-collapse-id will be collapse into the latest notification - Not working!
                Dictionary<string, string> apnsHeaders = new Dictionary<string, string> { { "apns-collapse-id", "-94" } };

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
                                             "\"eventId\":" + (int)NotificationType.SwimmingPoolInfo + "," +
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

            this.Logger.LogInformation($"{nameof(SendSwimmingPoolInfoNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendSwimmingPoolInfoNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;
        }

        public async Task<bool> SendECheckInNotification(string message, string tag)
        {
            bool iosOutcome = false;
            bool androidOutcome = false;

            // iOS
            try
            {

                string alert = "{\"aps\":{" +
                               "\"content-available\":1," +
                               "\"eventId\":" + (int)NotificationType.ECheckIn + "," +
                               "\"data\":\"" + string.Empty + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                //ECheckIn Notifications with the same apns-collapse-id will be collapse into the latest notification - Not working!
                Dictionary<string, string> apnsHeaders = new Dictionary<string, string> { { "apns-collapse-id", "-93" } };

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
                                             "\"eventId\":" + (int)NotificationType.ECheckIn + "," +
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

            this.Logger.LogInformation($"{nameof(SendECheckInNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendECheckInNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;
        }

        public async Task<bool> SendComplaintReplyNotification(string message, string tag)
        {
            bool iosOutcome = false;
            bool androidOutcome = false;

            // iOS
            try
            {

                string alert = "{\"aps\":{" +
                               "\"content-available\":1," +
                               "\"eventId\":" + (int)NotificationType.ComplaintReply + "," +
                               "\"data\":\"" + string.Empty + "\"," +
                               "\"alert\":\"" + message + "\"}}";

                AppleNotification notification = new AppleNotification(alert);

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
                                             "\"eventId\":" + (int)NotificationType.ComplaintReply + "," +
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

            this.Logger.LogInformation($"{nameof(SendComplaintReplyNotification)} on tag {tag} Android:{androidOutcome} ");
            this.Logger.LogInformation($"{nameof(SendComplaintReplyNotification)} on tag {tag} iOS:{iosOutcome} ");

            return iosOutcome && androidOutcome;
        }
    }
}
