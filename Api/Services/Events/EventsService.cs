using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Api.Services.Notifications;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Api.Services.Events
{
	public class EventsService : IEventsService
	{
		private IAzureNotificationsService AzureNotificationsService { get; set; }
		private ILogger<AzureNotificationsService> Logger { get; set; }
		private IFileService FileService { get; set; }
		private INotificationsService NotificationsService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public EventsService(IAzureNotificationsService azureNotificationsService, INotificationsService notificationsService, IFileService fileService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<AzureNotificationsService> logger)
		{
			this.ApiConfiguration = applicationConfiguration.Value;
			this.AzureNotificationsService = azureNotificationsService;
			this.NotificationsService = notificationsService;
			this.FileService = fileService;
			this.Logger = logger;
		}

		public async Task NotifyForTodayEvents()
		{
			try
			{
				DateTime greeceLocalDateTime = Utils.GetCurrentLocalDateTime();

				bool isEventNotificationSentToday = await this.NotificationsService.NotificationExists(greeceLocalDateTime.Date, Enums.NotificationType.Event);
				if (isEventNotificationSentToday)
					return;

				string eventsFileContents = await this.FileService.GetEventFileContents();

				Framework.Models.Events events = JsonConvert.DeserializeObject<Framework.Models.Events>(eventsFileContents);
				
				Event eventTakingPlaceToday = events.EventList.FirstOrDefault(e => e.Date == greeceLocalDateTime.ToString("dd/MM/yyyy"));

				if (eventTakingPlaceToday != null)
				{
					await this.NotificationsService.SaveNotification(greeceLocalDateTime.Date, Enums.NotificationType.Event);

					//Sending tag null to include everyone!
					this.Logger.LogInformation($"Sending event notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to everyone");

					//Sending tag null to include everyone!
					await this.AzureNotificationsService.SendEventNotification(this.ApiConfiguration.Settings.NotificationResources.NotificationFrom,
						this.ApiConfiguration.Settings.NotificationResources.NotificationMessage,
						eventTakingPlaceToday.Id.ToString(),
						null);
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public async Task<Event> GetEvent(int id)
		{
			try
			{
				string eventsFileContents = await this.FileService.GetEventFileContents();
				Framework.Models.Events events = JsonConvert.DeserializeObject<Framework.Models.Events>(eventsFileContents);
				return events.EventList.FirstOrDefault(e => e.Id == id);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}

		public async Task<List<Event>> GetEvents()
		{
			try
			{
				string eventsFileContents = await this.FileService.GetEventFileContents();
				Framework.Models.Events events = JsonConvert.DeserializeObject<Framework.Models.Events>(eventsFileContents);

				return events.EventList.ToList();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
