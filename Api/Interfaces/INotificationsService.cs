using System;
using System.Threading.Tasks;
using Framework.Common;

namespace Api.Interfaces
{
	public interface INotificationsService
	{
		Task SaveNotification(DateTime sentDate,Enums.NotificationType type);

		Task<bool> NotificationExists(DateTime dateTime, Enums.NotificationType type);
	}
}
