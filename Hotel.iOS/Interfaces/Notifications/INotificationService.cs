using System;
using Hotel.iOS.Models.Notifications;

namespace Hotel.iOS.Interfaces.Notifications
{
	public interface INotificationService
	{
        Task<bool> DeleteInstallationByIdAsync(string installationId);
        Task<bool> CreateOrUpdateInstallationAsync(DeviceInstallation deviceInstallation);
    }
}

