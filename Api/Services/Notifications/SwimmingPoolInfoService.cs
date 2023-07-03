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
    public class SwimmingPoolInfoNotificationService : MultitenantServiceBase, ISwimmingPoolInfoNotificationService
    {
        private ILogger<SwimmingPoolInfoNotificationService> Logger { get; set; }
        private IAzureNotificationsService AzureNotificationsService { get; set; }
        private INotificationsPersistenceService NotificationsService { get; set; }
        private IReservationService ReservationsService { get; set; }

        public SwimmingPoolInfoNotificationService(ILogger<SwimmingPoolInfoNotificationService> logger, IAzureNotificationsService azureNotificationsService, INotificationsPersistenceService notificationsService, IReservationService reservationsService, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            Logger = logger;
            AzureNotificationsService = azureNotificationsService;
            NotificationsService = notificationsService;
            ReservationsService = reservationsService;
        }

        public async Task SendSwimmingPoolInfoNotificationToCustomers()
        {
            try
            {
                IList<Reservation> runningReservations = (await this.ReservationsService.GetRunningReservations()).ToList();

                foreach (Reservation runningReservation in runningReservations)
                {
                    //Sending the notification the first day of stay
                    //if (runningReservation.CheckInDate.Date == Utils.GetCurrentLocalDateTime().Date)
                    //{
                        //InstallationIds for every ReservationCode
                        IList<ClientInstallation> clientInstallations = (await ReservationsService.GetInstallationsForReservationCode(runningReservation.ReservationCode)).ToList();

                        foreach (string tag in clientInstallations.Select(ci => ci.InstallationId))
                        {
                            bool isSwimmingPoolInfoNotificationSent = await this.NotificationsService.ClientNotificationExists(tag, Enums.NotificationType.SwimmingPoolInfo);
                            if (isSwimmingPoolInfoNotificationSent)
                                continue;

                            //Sending notification to specific instalationId(tag)!
                            this.Logger.LogInformation($"Sending Swimming Pool Info notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {tag}");
                            await this.AzureNotificationsService.SendSwimmingPoolInfoNotification("Swimming Pool Information", tag);

                            await this.NotificationsService.SaveClientNotification(tag, Utils.GetCurrentLocalDateTime().Date, Enums.NotificationType.SwimmingPoolInfo);
                        }
                    //}
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
        }

        public async Task SendSwimmingPoolInfoNotificationToEmail(string email)
        {
            try
            {
                IList<Reservation> reservationsForEmail = (await ReservationsService.GetReservationsForEmail(email)).ToList();

                foreach (Reservation reservationForEmail in reservationsForEmail)
                {
                    //InstallationIds for every ReservationCode
                    IList<ClientInstallation> clientInstallations = (await this.ReservationsService.GetInstallationsForReservationCode(reservationForEmail.ReservationCode)).ToList();

                    foreach (string tag in clientInstallations.Select(ci => ci.InstallationId))
                    {
                        //Sending notification to specific instalationId(tag)!
                        this.Logger.LogInformation($"Sending Swimming Pool Info notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {tag}");
                        await this.AzureNotificationsService.SendSwimmingPoolInfoNotification("Swimming Pool Information", tag);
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
