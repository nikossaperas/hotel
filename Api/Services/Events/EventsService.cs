using System;
using System.Linq;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Api.Services.Notifications;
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

				Framework.Models.Events events = JsonConvert.DeserializeObject<Framework.Models.Events>(eventsFileContents);

				DateTime localDateTime = Utils.GetGreeceLocalDateTime();

				Event eventTakingPlaceToday = events.EventList.FirstOrDefault(e => e.Date == localDateTime.ToString("dd/MM/yyyy"));

				if (eventTakingPlaceToday != null)
				{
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
