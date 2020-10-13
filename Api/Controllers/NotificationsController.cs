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
		private ApiConfiguration ApiConfiguration { get; set; }
		public NotificationsController(IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<NotificationsController> logger, IWeatherService weatherService)
		{
			this.Logger = logger;
			this.WeatherService = weatherService;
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
	}
}
