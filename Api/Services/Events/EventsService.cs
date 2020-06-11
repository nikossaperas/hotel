using System;
using System.Threading.Tasks;
using Api.Services.Notifications;
using Microsoft.Extensions.Logging;

namespace Api.Services.Events
{
	public interface IEventsService
	{
		Task NotifyForTodayEvents();
	}

	public class EventsService : IEventsService
	{
		private IAzureNotificationsService AzureNotificationsService { get; set; }
		private ILogger<AzureNotificationsService> Logger { get; set; }

		public EventsService(IAzureNotificationsService azureNotificationsService, ILogger<AzureNotificationsService> logger)
		{
			this.AzureNotificationsService = azureNotificationsService;
			this.Logger = logger;
		}

		public async Task NotifyForTodayEvents()
		{
			try
			{
				//TODO:!! Read events from disk and send notifications!
				await this.AzureNotificationsService.SendNotification("Ilianthos Houses","Don't' miss today's event!", "Nikos");
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
			}
		}
	}
}
