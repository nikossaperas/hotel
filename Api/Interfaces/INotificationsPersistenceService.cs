using System;
using System.Threading.Tasks;
using Framework.Common;

namespace Api.Interfaces
{
	public interface INotificationsPersistenceService
	{
		Task SaveNotification(DateTime sentDate,Enums.NotificationType type);

		Task<bool> NotificationExists(DateTime dateTime, Enums.NotificationType type);

        Task SaveClientNotification(string installationId, DateTime sentDate, Enums.NotificationType type);

		Task<bool> ClientNotificationExists(string installationId, Enums.NotificationType type);
    }
}
