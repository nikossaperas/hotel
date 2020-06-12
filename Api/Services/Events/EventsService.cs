using System;
using System.Linq;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Helpers;
using Api.Models;
using Api.Services.Files;
using Api.Services.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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
		private ApiConfiguration ApiConfiguration { get; set; }

		public EventsService(IAzureNotificationsService azureNotificationsService, IFileService fileService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<AzureNotificationsService> logger)
		{
			this.ApiConfiguration = applicationConfiguration.Value;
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

				Event eventTakingPlaceToday = events.EventList.FirstOrDefault(e => e.Date == localDateTime.ToString("dd/MM/yyyy"));

				if (eventTakingPlaceToday != null)
				{
					await this.AzureNotificationsService.SendNotification(this.ApiConfiguration.Settings.NotificationResources.NotificationFrom,
						this.ApiConfiguration.Settings.NotificationResources.NotificationMessage,
						eventTakingPlaceToday.Id,
						Notifications.AzureNotificationsService.NotificationTags.Everyone.ToString());
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}
	}
}
