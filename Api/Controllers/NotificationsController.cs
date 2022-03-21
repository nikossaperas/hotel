using System;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Framework.Models;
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
		private IPartnersService PartnerService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public NotificationsController(IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<NotificationsController> logger, IPartnersService partnerService, IWeatherService weatherService)
		{
			this.Logger = logger;
			this.WeatherService = weatherService;
			this.PartnerService = partnerService;
			this.ApiConfiguration = applicationConfiguration.Value;
		}

		[Route("SendTransferRequestNotificationToPartners/{key}")]
		[HttpGet]
		[RequireHttps]
		[Authorize(Enums.Role.MobileClient)]
		public async Task<IActionResult> SendTransferRequestNotificationToPartners(string key)
		{
			try
			{
				await this.PartnerService.SendServiceRequestNotification<TransferRequest>(key);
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

		[Route("SendMealRequestNotificationToPartners/{key}")]
		[HttpGet]
		[RequireHttps]
		[Authorize(Enums.Role.MobileClient)]
		public async Task<IActionResult> SendMealRequestNotificationToPartners(string key)
		{
			try
			{
				await this.PartnerService.SendServiceRequestNotification<MealRequest>(key);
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

		[Route("SendWineRequestNotificationToPartners/{key}")]
		[HttpGet]
		[RequireHttps]
		[Authorize(Enums.Role.MobileClient)]
		public async Task<IActionResult> SendWineRequestNotificationToPartners(string key)
		{
			try
			{
				await this.PartnerService.SendServiceRequestNotification<WineRequest>(key);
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

		[Route("SendBreakfastRequestNotificationToPartners/{key}")]
		[HttpGet]
		[RequireHttps]
		[Authorize(Enums.Role.MobileClient)]
		public async Task<IActionResult> SendBreakfastServiceRequestToPartners(string key)
		{
			try
			{
				await this.PartnerService.SendServiceRequestNotification<BreakfastRequest>(key);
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
		

		[Route("SendBasicServiceRequestToPartners/{serviceType}/{key}")]
		[HttpGet]
		[RequireHttps]
		[Authorize(Enums.Role.MobileClient)]
		public async Task<IActionResult> SendBasicServiceRequestToPartners(string serviceType, string key)
		{
			try
			{
				switch (serviceType)
				{
					case nameof(AmenitiesRequest):
						{
							await this.PartnerService.SendServiceRequestNotification<AmenitiesRequest>(key);
							break;
						}
					case nameof(DoNotDisturbRequest):
						{
							await this.PartnerService.SendServiceRequestNotification<DoNotDisturbRequest>(key);
							break;
						}
					case nameof(EarlyCheckInRequest):
						{
							await this.PartnerService.SendServiceRequestNotification<EarlyCheckInRequest>(key);
							break;
						}
					case nameof(LateCheckOutRequest):
						{
							await this.PartnerService.SendServiceRequestNotification<LateCheckOutRequest>(key);
							break;
						}
					case nameof(BaggageRequest):
						{
							await this.PartnerService.SendServiceRequestNotification<BaggageRequest>(key);
							break;
						}					
					default:
						{
							throw new InvalidOperationException();
						}
				}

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
