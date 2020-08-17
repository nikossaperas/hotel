using System;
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
				DateTime greeceLocalDateTime = Utils.GetGreeceLocalDateTime();

				bool isEventNotificationSentToday = await this.NotificationsService.NotificationExists(greeceLocalDateTime.Date, Enums.NotificationType.Event);
				if (isEventNotificationSentToday)
					return;

				string eventsFileContents = this.FileService.GetEventFileContents();

				Framework.Models.Events events = JsonConvert.DeserializeObject<Framework.Models.Events>(eventsFileContents);
				
				Event eventTakingPlaceToday = events.EventList.FirstOrDefault(e => e.Date == greeceLocalDateTime.ToString("dd/MM/yyyy"));

				if (eventTakingPlaceToday != null)
				{
					await this.NotificationsService.SaveNotification(greeceLocalDateTime.Date, Enums.NotificationType.Event);

					//Sending tag null to include everyone!
					this.Logger.LogInformation($"Sending event notification on {Utils.GetGreeceLocalDateTime():dd/MM/yyyy HH:mm} to everyone");

					//Sending tag null to include everyone!
					await this.AzureNotificationsService.SendEventNotification(this.ApiConfiguration.Settings.NotificationResources.NotificationFrom,
						this.ApiConfiguration.Settings.NotificationResources.NotificationMessage,
						eventTakingPlaceToday.Id,
						null);
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}
	}
}
