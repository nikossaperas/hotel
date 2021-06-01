using Api.Configuration;
using Api.Interfaces;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Services.Notifications
{
	public class GoodbyeNotificationService : IGoodbyeNotificationService
	{
		private ILogger<WelcomeNotificationService> Logger { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IAzureNotificationsService AzureNotificationsService { get; set; }
		private INotificationsPersistenceService NotificationsService { get; set; }
		private IReservationService ReservationsService { get; set; }

		public GoodbyeNotificationService(IAzureNotificationsService azureNotificationsService, IReservationService reservationsService, INotificationsPersistenceService notificationsService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<WelcomeNotificationService> logger)
		{
			ApiConfiguration = applicationConfiguration.Value;
			Logger = logger;
			AzureNotificationsService = azureNotificationsService;
			NotificationsService = notificationsService;
			ReservationsService = reservationsService;
		}

		public async Task SendGoodbyeNotificationToLeavingCustomers()
		{
			try
			{
				bool isGoodbyeNotificationSentToday = await this.NotificationsService.NotificationExists(Utils.GetCurrentLocalDateTime().Date, Enums.NotificationType.Goodbye);
				if (isGoodbyeNotificationSentToday)
					return;

				await this.NotificationsService.SaveNotification(Utils.GetCurrentLocalDateTime().Date, Enums.NotificationType.Goodbye);

				//Get all Reservations that checkout Today!
				IList<Reservation> todaysCheckOuts = (await ReservationsService.GetReservationsForCheckOutDate(Utils.GetCurrentLocalDateTime().Date)).ToList();

				foreach (string reservationCode in todaysCheckOuts.Select(ci => ci.ReservationCode))
				{
					//InstallationIds for every ReservationCode
					IList<ClientInstallation> clientInstallations = (await ReservationsService.GetInstallationsForReservationCode(reservationCode)).ToList();

					foreach (string tag in clientInstallations.Select(ci => ci.InstallationId))
					{
						//Sending notification to specific instalationId(tag)!
						this.Logger.LogInformation($"Sending Goodbye notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {tag}");
						await this.AzureNotificationsService.SendGoodbyeNotification($"Thank you for staying with us!", tag);
					}
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, ex.Message);
			}

			await Task.CompletedTask;
		}
	}
}
