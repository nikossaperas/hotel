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
	public class QuartzController : ControllerBase
	{
		private ILogger<QuartzController> Logger { get; set; }
		private IQuartzScheduleService QuartzScheduleService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public QuartzController(IQuartzScheduleService quartzScheduleService, IOptionsSnapshot<ApiConfiguration> applicationConfiguration, ILogger<QuartzController> logger)
		{
			this.Logger = logger;
			this.QuartzScheduleService = quartzScheduleService;
			this.ApiConfiguration = applicationConfiguration.Value;
		}
		[Route("Reset/{serverApiToken}")]
		[HttpGet]
		
		public async Task<IActionResult> Reset(string serverApiToken)
		{
			try
			{
				this.Logger.LogInformation("Reset Quartz triggered..");

				if (this.ApiConfiguration.Settings.ApiSettings.ServerApiToken != serverApiToken)
					throw new UnauthorizedAccessException();

				await this.QuartzScheduleService.Reset();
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
