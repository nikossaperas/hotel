using System;

namespace Hotel.iOS.Interfaces.Notifications
{
	public interface INotificationRegistrationService
	{
        Task DeregisterDeviceAsync();
        Task RegisterDeviceAsync(params string[] tags);
        Task RefreshRegistrationAsync();
    }
}

