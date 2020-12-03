using System;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Controllers
{
	[Route("[controller]")]
	public class NotificationsController : ControllerBase
	{
		private ILogger<NotificationsController> Logger { get; set; }
		private IWeatherService WeatherService { get; set; }
		private IAzureNotificationsService AzureNotificationsService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		public NotificationsController(IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<NotificationsController> logger, IWeatherService weatherService,IAzureNotificationsService azureNotificationsService)
		{
			this.Logger = logger;
			this.WeatherService = weatherService;
			this.AzureNotificationsService = azureNotificationsService;
			this.ApiConfiguration = applicationConfiguration.Value;
		}

		[Route("SendWeatherNotification/{serverApiToken}")]
		[HttpGet]
		public async Task<IActionResult> SendWeatherNotification(string serverApiToken)
		{
			try
			{
				this.Logger.LogInformation("Weather Notification Controller triggered..");

				if (this.ApiConfiguration.Settings.ApiSettings.ServerApiToken != serverApiToken)
					throw new UnauthorizedAccessException();

				await this.WeatherService.NotifyForTodaysWeather();
				return Ok();
			}
			catch (UnauthorizedAccessException)
			{
				return StatusCode(StatusCodes.Status401Unauthorized);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[Route("SendNotificationToTag/{tag}/{serverApiToken}")]
		[HttpGet]
		public async Task<IActionResult> SendNotificationToTag(string tag,string serverApiToken)
		{
			try
			{
				this.Logger.LogInformation("Notification Controller triggered..");

				if (this.ApiConfiguration.Settings.ApiSettings.ServerApiToken != serverApiToken)
					throw new UnauthorizedAccessException();

				string weekTemperaturesString = "19-12-13-24-23-12";
				string windDirection = "ne";
				string notificationDate = "03/12/2020";

				string data = $"{weekTemperaturesString}${windDirection}${notificationDate}";
				await this.AzureNotificationsService.SendWeatherNotification(this.ApiConfiguration.Settings.NotificationResources.NotificationFrom, "todayNotificationMessage", data, tag);

				return Ok();
			}
			catch (UnauthorizedAccessException)
			{
				return StatusCode(StatusCodes.Status401Unauthorized);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

	}
}
