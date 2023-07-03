using Api.Configuration;
using Api.Interfaces;
using Framework.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Framework.Common;
using Framework.Models;
using Autofac.Features.Indexed;
using Framework.Interfaces;

namespace Api.Services.Notifications
{
    public class WelcomeNotificationService : MultitenantServiceBase, IWelcomeNotificationService
    {
        private ILogger<WelcomeNotificationService> Logger { get; set; }
        private IAzureNotificationsService AzureNotificationsService { get; set; }
        private INotificationsPersistenceService NotificationsService { get; set; }
        private IReservationService ReservationsService { get; set; }
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

        public WelcomeNotificationService(IHotelServicesConfigurationService hotelServicesConfigurationService, IAzureNotificationsService azureNotificationsService, IReservationService reservationsService, INotificationsPersistenceService notificationsService, ILogger<WelcomeNotificationService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            Logger = logger;
            AzureNotificationsService = azureNotificationsService;
            NotificationsService = notificationsService;
            ReservationsService = reservationsService;
            HotelServicesConfigurationService = hotelServicesConfigurationService;
        }

        public async Task SendWelcomeNotificationToNewCustomers()
        {
            try
            {
                //Get all Reservations that checkin Today!
                IList<Reservation> todaysCheckIns = (await ReservationsService.GetReservationsForCheckInDate(Utils.GetCurrentLocalDateTime().Date)).ToList();

                foreach (string reservationCode in todaysCheckIns.Select(ci => ci.ReservationCode))
                {
                    //InstallationIds for every ReservationCode
                    IList<ClientInstallation> clientInstallations = (await ReservationsService.GetInstallationsForReservationCode(reservationCode)).ToList();

                    foreach (string tag in clientInstallations.Select(ci => ci.InstallationId))
                    {
                        //Sending notification to specific instalationId(tag)!
                        this.Logger.LogInformation($"Sending Welcome notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {tag}");
                        await this.AzureNotificationsService.SendWelcomeNotification($"Welcome to {HotelServicesConfigurationService.GetHotelConstants().HotelName}!", tag);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
        }
    }
}
