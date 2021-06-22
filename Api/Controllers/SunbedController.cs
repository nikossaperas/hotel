using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Api.Filters;
using Framework.Common;
using Framework.Models;
using Framework.Helpers;
using System.Diagnostics;
using System;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Api.Controllers
{
	public class SunbedController: ControllerBase
	{
		private ISunbedService SunbedService { get; set; }
		private ILogger<SunbedController> Logger { get; set; }

		public SunbedController(ISunbedService sunbedService,ILogger<SunbedController> logger)
		{
			this.SunbedService = sunbedService;
			this.Logger = logger;
		}

		[HttpPost]
		[Route("SubmitSunbedRequest")]
		[Authorize(new[] { Enums.Role.MobileClient })]
		[RequireHttps]
		public async Task<IActionResult> SubmitSunbedRequest([FromBody] SunbedRequest sunbedRequest)
		{
			try
			{
				this.Logger.LogInformation($"{nameof(SubmitSunbedRequest)} on {Utils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")}" );

				var submitSunbedRequestStopWatch = new Stopwatch();
				submitSunbedRequestStopWatch.Start();

				bool submitSunbedRequestResult = await this.SunbedService.SubmitSunbedRequest(sunbedRequest,Request.Headers["FirebaseUserToken"]);
				
				submitSunbedRequestStopWatch.Stop();

				this.Logger.LogInformation($"{nameof(SubmitSunbedRequest)} took {submitSunbedRequestStopWatch.Elapsed}");

				return Ok(submitSunbedRequestResult);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
