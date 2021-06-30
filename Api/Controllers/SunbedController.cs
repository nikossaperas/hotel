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
using System.Collections.Generic;
using System.Linq;

namespace Api.Controllers
{
	public class SunbedController : ControllerBase
	{
		private ISunbedService SunbedService { get; set; }
		private ILogger<SunbedController> Logger { get; set; }

		public SunbedController(ISunbedService sunbedService, ILogger<SunbedController> logger)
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
				this.Logger.LogInformation($"{nameof(SubmitSunbedRequest)} on {Utils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")}");

				var submitSunbedRequestStopWatch = new Stopwatch();
				submitSunbedRequestStopWatch.Start();

				bool submitSunbedRequestResult = await this.SunbedService.SubmitSunbedRequest(sunbedRequest, Request.Headers["FirebaseUserToken"]);

				submitSunbedRequestStopWatch.Stop();

				this.Logger.LogInformation($"{nameof(SubmitSunbedRequest)} took {submitSunbedRequestStopWatch.Elapsed}");

				return Ok(submitSunbedRequestResult);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("SubmitSunbedRequests")]
		[Authorize(new[] { Enums.Role.MobileClient })]
		[RequireHttps]
		public async Task<IActionResult> SubmitSunbedRequest([FromBody] SunbedRequest[] sunbedRequests)
		{
			try
			{
				List<bool> results = new List<bool>();
				foreach (var sunbedRequest in sunbedRequests)
				{
					bool submitSunbedRequestResult = await this.SunbedService.SubmitSunbedRequest(sunbedRequest, Request.Headers["FirebaseUserToken"]);
					results.Add(submitSunbedRequestResult);
				}

				if (results.Any(r => r == false))
					return Problem();

				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
