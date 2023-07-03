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
    public class DidYouKnowNotificationService : MultitenantServiceBase, IDidYouKnowNotificationService
    {
        private ILogger<DidYouKnowNotificationService> Logger { get; set; }

        private IAzureNotificationsService AzureNotificationsService { get; set; }
        private INotificationsPersistenceService NotificationsService { get; set; }
        private IReservationService ReservationsService { get; set; }

        public DidYouKnowNotificationService(IAzureNotificationsService azureNotificationsService, IReservationService reservationsService, INotificationsPersistenceService notificationsService, ILogger<DidYouKnowNotificationService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            Logger = logger;
            AzureNotificationsService = azureNotificationsService;
            NotificationsService = notificationsService;
            ReservationsService = reservationsService;
        }

        public async Task SendDidYouKnowNotificationToCustomers()
        {
            try
            {
                IList<Reservation> runningReservations = (await this.ReservationsService.GetRunningReservations()).ToList();

                foreach (Reservation runningReservation in runningReservations)
                {
                    int daysofStay = (runningReservation.CheckOutDate.Date - runningReservation.CheckInDate.Date).Days;

                    //Sending the notification in the middle of the reservation in case of even days and one day before in case of odd!
                    int daysToAdd = (int)Math.Floor((daysofStay / 2.0));

                    var shouldSendDate = runningReservation.CheckInDate.Date.AddDays(daysToAdd);

                    if (shouldSendDate.Date == Utils.GetCurrentLocalDateTime().Date)
                    {
                        //InstallationIds for every ReservationCode
                        IList<ClientInstallation> clientInstallations = (await ReservationsService.GetInstallationsForReservationCode(runningReservation.ReservationCode)).ToList();

                        foreach (string tag in clientInstallations.Select(ci => ci.InstallationId))
                        {
                            bool isDidYouKnowNotificationSent = await this.NotificationsService.ClientNotificationExists(tag, Enums.NotificationType.DidYouKnow);
                            if (isDidYouKnowNotificationSent)
                                continue;

                            //Sending notification to specific instalationId(tag)!
                            this.Logger.LogInformation($"Sending DidYouKnow notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {tag}");
                            await this.AzureNotificationsService.SendDidYouKnowNotification("Did you know?", tag);

                            await this.NotificationsService.SaveClientNotification(tag, Utils.GetCurrentLocalDateTime().Date, Enums.NotificationType.DidYouKnow);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
        }

        public async Task SendDidYouKnowNotificationToEmail(string email)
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
                        this.Logger.LogInformation($"Sending DidYouKnow notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {tag}");
                        await this.AzureNotificationsService.SendDidYouKnowNotification("Did you know?", tag);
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
