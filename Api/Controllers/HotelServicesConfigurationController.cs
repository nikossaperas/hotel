using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Framework.Models;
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
		private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }
		private ILogger<HotelServicesController> Logger { get; set; }

		public HotelServicesConfigurationController(IHotelServicesConfigurationService hotelServicesConfigurationService, ILogger<HotelServicesController> logger)
		{
			this.HotelServicesConfigurationService = hotelServicesConfigurationService;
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
				bool result = await this.HotelServicesConfigurationService.IsRealTimeService(serviceName);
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
				HotelConfiguration result = await this.HotelServicesConfigurationService.GetConfiguration();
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

		//TODO: Remove the method above and use the one below after removing V2
		[HttpGet, Route("GetConfigurationV2")]
		[RequireHttps]
		public async Task<IActionResult> GetConfigurationV2()
		{
			try
			{
				HotelConfiguration hotelconfiguration = await this.HotelServicesConfigurationService.GetConfigurationV2();				
				return Ok(hotelconfiguration);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
