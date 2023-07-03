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
    [Route("{hotelName}/[controller]")]
    public class HotelConfigurationController : MultitenantControllerBase
    {
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }
        private ILogger<HotelConfigurationController> Logger { get; set; }

        public HotelConfigurationController(IHotelServicesConfigurationService hotelServicesConfigurationService, ILogger<HotelConfigurationController> logger)
        {
            this.HotelServicesConfigurationService = hotelServicesConfigurationService;
            this.Logger = logger;
        }

        [Route("/HotelServicesConfiguration/IsServiceRealTime/{serviceName}")]
        [Route("IsServiceRealTime/{serviceName}")]
        [HttpGet]
        //[RequireHttps]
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

        [HttpGet, Route("/HotelServicesConfiguration/GetConfiguration")]
        [HttpGet, Route("GetConfiguration")]
        //[RequireHttps]
        public async Task<IActionResult> GetConfiguration()
        {
            try
            {
                Framework.Models.HotelConfiguration hotelconfiguration = await this.HotelServicesConfigurationService.GetConfiguration();
                return Ok(hotelconfiguration);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
