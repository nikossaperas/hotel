using System;
using Hotel.iOS.Models.Notifications;

namespace Hotel.iOS.Interfaces.Notifications
{
	public interface IDeviceInstallationService
	{
        string Token { get; set; }
        bool NotificationsSupported { get; }
        string GetDeviceId();
        DeviceInstallation GetDeviceInstallation(params string[] tags);
    }
}

