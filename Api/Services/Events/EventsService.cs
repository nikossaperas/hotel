using System;
using System.Threading.Tasks;
using Api.Services.Files;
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
		private IFileService FileService { get; set; }

		public EventsService(IAzureNotificationsService azureNotificationsService,IFileService fileService, ILogger<AzureNotificationsService> logger)
		{
			this.AzureNotificationsService = azureNotificationsService;
			this.FileService = fileService;
			this.Logger = logger;
		}

		public async Task NotifyForTodayEvents()
		{
			try
			{
				string eventsFileContents = this.FileService.GetEventFileContents();
				//TODO:!! Read events from disk and send notifications for the one that is today!!
				//PARSE THE JSON TO Object!


				await this.AzureNotificationsService.SendNotification("Ilianthos Houses","Don't' miss today's event!", "Nikos");
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
			}
		}
	}
}
