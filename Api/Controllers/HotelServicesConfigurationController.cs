using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
	[Route("[controller]")]
	public class HotelServicesConfigurationController : ControllerBase
	{
		private IHotelServicesConfiguration HotelServicesConfiguration { get; set; }
		private ILogger<HotelServicesController> Logger { get; set; }

		public HotelServicesConfigurationController(IHotelServicesConfiguration hotelServicesConfiguration, ILogger<HotelServicesController> logger)
		{
			this.HotelServicesConfiguration = hotelServicesConfiguration;
			this.Logger = logger;
		}

		[Route("IsServiceRealTime/{serviceName}")]
		[HttpGet]
		[RequireHttps]
		[Authorize(Enums.Role.MobileClient)]
		public async Task<IActionResult> IsServiceRealTime(string serviceName)
		{
			try
			{
				bool result = await this.HotelServicesConfiguration.IsRealTimeService(serviceName);
				return Ok(result);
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

		[Route("GetConfiguration")]
		[HttpGet]
		[RequireHttps]
		[Authorize(Enums.Role.MobileClient)]
		public async Task<IActionResult> GetConfiguration()
		{
			try
			{
				Framework.Models.HotelConfiguration result = await this.HotelServicesConfiguration.GetConfiguration();
				return Ok(result);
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
