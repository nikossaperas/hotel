using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IAzureNotificationsService
	{
		Task<bool> SendEventNotification(string from, string message, string id, string tag);
		Task<bool> SendWeatherNotification(string from, string message, string data, string tag);
	}
}
