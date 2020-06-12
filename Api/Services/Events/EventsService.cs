using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Helpers;
using Api.Models;
using Api.Services.Files;
using Api.Services.Notifications;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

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
				
				Models.Events events = JsonConvert.DeserializeObject<Models.Events>(eventsFileContents);

				DateTime localDateTime = Utils.GetCurrentLocalDateTime();

				List<Event> eventsTakingPlaceToday = events.EventList
					.Where(e => e.Date == localDateTime.ToString("dd/MM/yyyy"))
					.ToList();

				foreach (var eventTakingPlaceToday in eventsTakingPlaceToday)
				{
					await this.AzureNotificationsService.SendNotification("Ilianthos Houses", 
						"Don't' miss today's event!",
						eventTakingPlaceToday.Id ,
						Notifications.AzureNotificationsService.NotificationTags.Everyone.ToString());
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
			}
		}
	}
}
