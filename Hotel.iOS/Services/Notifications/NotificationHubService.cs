using System;
using Hotel.iOS.Interfaces.Notifications;
using Microsoft.Azure.NotificationHubs;
using Framework.Helpers;
using Framework.Common;
using Microsoft.AppCenter.Crashes;
using Hotel.iOS.Models.Notifications;

namespace Hotel.iOS.Services.Notifications
{
    public class NotificationHubService : INotificationService
    {
        readonly NotificationHubClient _hub;

        public NotificationHubService()
        {
            try
            {
                _hub = NotificationHubClient.CreateClientFromConnectionString(Urls.GetAzureNotificationHubUrl(), Constants.AzureNotificationHubPath);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public async Task<bool> DeleteInstallationByIdAsync(string installationId)
        {

            if (string.IsNullOrWhiteSpace(installationId))
                return false;

            try
            {
                await _hub.DeleteInstallationAsync(installationId, CancellationToken.None);
            }
            catch
            {
                return false;
            }

            return true;

        }

        public async Task<bool> CreateOrUpdateInstallationAsync(DeviceInstallation deviceInstallation)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(deviceInstallation?.InstallationId) ||
                string.IsNullOrWhiteSpace(deviceInstallation?.Platform) ||
                string.IsNullOrWhiteSpace(deviceInstallation?.PushChannel))
                    return false;

                var installation = new Installation()
                {
                    InstallationId = deviceInstallation.InstallationId,
                    PushChannel = deviceInstallation.PushChannel,
                    Tags = deviceInstallation.Tags
                };

                installation.Platform = NotificationPlatform.Apns;

                try
                {
                    await _hub.CreateOrUpdateInstallationAsync(installation, CancellationToken.None);
                }
                catch
                {
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return false;
            }
        }
    }
}

