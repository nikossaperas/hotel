using System;
using System.Threading.Tasks;
using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class QuartzController : ControllerBase
	{
		private ILogger<QuartzController> Logger { get; set; }
		private IQuartzScheduleService QuartzScheduleService { get; set; }
		
		public QuartzController(IQuartzScheduleService quartzScheduleService, ILogger<QuartzController> logger)
		{
			this.Logger = logger;
			this.QuartzScheduleService = quartzScheduleService;
		}

		[Route("Reset")]
		[HttpGet]
		[Authorize(Enums.Role.Administrator)]
		public async Task<IActionResult> Reset()
		{
			try
			{
				this.Logger.LogInformation("Reset Quartz triggered..");
				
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
