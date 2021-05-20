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

namespace Api.Services.Welcome
{
	public class WelcomeService : IWelcomeService
	{
		private ILogger<WelcomeService> Logger { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IAzureNotificationsService AzureNotificationsService { get; set; }
		private INotificationsService NotificationsService { get; set; }
		private IReservationService ReservationsService { get; set; }
		public WelcomeService(IAzureNotificationsService azureNotificationsService, IReservationService reservationsService, INotificationsService notificationsService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<WelcomeService> logger)
		{
			ApiConfiguration = applicationConfiguration.Value;
			Logger = logger;
			AzureNotificationsService = azureNotificationsService;
			NotificationsService = notificationsService;
			ReservationsService = reservationsService;
		}

		public async Task SendWelcomeNotificationTowNewCustomers()
		{
			try
			{
				bool isWelcomeNotificationSentToday = await this.NotificationsService.NotificationExists(Utils.GetCurrentLocalDateTime().Date, Enums.NotificationType.Welcome);
				if (isWelcomeNotificationSentToday)
					return;

				await this.NotificationsService.SaveNotification(Utils.GetCurrentLocalDateTime().Date, Enums.NotificationType.Welcome);

				//Get all Reservations that checkin Today!
				IList<Framework.Models.Reservation> todaysCheckIns = (await ReservationsService.GetReservationsForCheckInDate(Utils.GetCurrentLocalDateTime().Date)).ToList();

				foreach (string tag in todaysCheckIns.Select(ci => ci.InstallationId).Where(intallationId => !string.IsNullOrEmpty(intallationId)))
				{
					//Sending notification to specific instalationId(tag)!
					this.Logger.LogInformation($"Sending Welcome notification on {Utils.GetCurrentLocalDateTime():dd/MM/yyyy HH:mm} to tag: {tag}");
					await this.AzureNotificationsService.SendWelcomeNotification($"Welcome to {Constants.HotelName}!", tag);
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
