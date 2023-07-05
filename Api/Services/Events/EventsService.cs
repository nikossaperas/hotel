using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Api.Services.Notifications;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Api.Services.Events
{
    public class EventsService : MultitenantServiceBase, IEventsService
    {
        private IAzureNotificationsService AzureNotificationsService { get; set; }
        private ILogger<AzureNotificationsService> Logger { get; set; }
        private IFileService FileService { get; set; }
        private INotificationsPersistenceService NotificationsService { get; set; }

        public EventsService(IAzureNotificationsService azureNotificationsService, INotificationsPersistenceService notificationsService, IFileService fileService, ILogger<AzureNotificationsService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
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

                    this.Logger.LogInformation($"Sending event notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to everyone");

                    //Sending tag null to include everyone!
                    await this.AzureNotificationsService.SendEventNotification(
                        this.GetApiConfiguration().Settings.NotificationResources.NotificationMessage,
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
                this.Logger.LogError(ex, ex.Message);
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
