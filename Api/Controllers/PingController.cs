using System;
using Api.Configuration;
using Framework.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class PingController : MultitenantControllerBase
    {
        private ILogger<PingController> Logger { get; set; }

        public PingController(ILogger<PingController> logger)
        {
            this.Logger = logger;
        }

        [HttpGet]
        public IActionResult Ping()
        {
            try
            {
                string currentDateTimeString = "Ping on: " + Utils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm");
                this.Logger.LogInformation(currentDateTimeString);
                return Ok(currentDateTimeString);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
