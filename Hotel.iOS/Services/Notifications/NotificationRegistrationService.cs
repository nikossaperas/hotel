using System;
using Hotel.iOS.Interfaces.Notifications;
using Hotel.iOS.Models.Notifications;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;
using System.ComponentModel.Design;
using System.Text;
using Microsoft.AppCenter.Crashes;

namespace Hotel.iOS.Services.Notifications
{
    public class NotificationRegistrationService : INotificationRegistrationService
    {        
        const string CachedDeviceTokenKey = "cached_device_token";
        const string CachedTagsKey = "cached_tags";

        public NotificationRegistrationService()
        {
            
        }

        public async Task DeregisterDeviceAsync()
        {
            try
            {
                var cachedToken = await SecureStorage.GetAsync(CachedDeviceTokenKey);

                if (cachedToken == null)
                    return;

                var deviceId = ServicesProvider.DeviceInstallationService.GetDeviceId();

                if (string.IsNullOrWhiteSpace(deviceId))
                    throw new Exception("Unable to resolve an ID for the device.");

                await ServicesProvider.NotificationHubService.DeleteInstallationByIdAsync(deviceId);

                SecureStorage.Remove(CachedDeviceTokenKey);
                SecureStorage.Remove(CachedTagsKey);
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        //TODO: This is callede from line 84 below
        public async Task RegisterDeviceAsync(params string[] tags)
        {
            try
            {
                var deviceInstallation = ServicesProvider.DeviceInstallationService.GetDeviceInstallation(tags);

                if (deviceInstallation == null)
                    return;

                await ServicesProvider.NotificationHubService.CreateOrUpdateInstallationAsync(deviceInstallation);

                await SecureStorage.SetAsync(CachedDeviceTokenKey, deviceInstallation.PushChannel);

                await SecureStorage.SetAsync(CachedTagsKey, JsonConvert.SerializeObject(tags));
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public async Task RefreshRegistrationAsync()
        {
            try
            {
                var cachedToken = await SecureStorage.GetAsync(CachedDeviceTokenKey);

                var serializedTags = await SecureStorage.GetAsync(CachedTagsKey);

                if (string.IsNullOrWhiteSpace(cachedToken) ||
                    string.IsNullOrWhiteSpace(serializedTags) ||
                    string.IsNullOrWhiteSpace(ServicesProvider.DeviceInstallationService.Token) ||
                    cachedToken == ServicesProvider.DeviceInstallationService.Token)
                    return;

                var tags = JsonConvert.DeserializeObject<string[]>(serializedTags);

                await RegisterDeviceAsync(tags);
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}

