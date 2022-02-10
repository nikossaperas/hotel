using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.Extensions.Logging;
using System;

namespace Api.Controllers
{
	public class BarController : ControllerBase
	{
		private ILogger<BarController> Logger { get; set; }
		private IBarService BarService {get;set;}

		public BarController(ILogger<BarController> logger, IBarService barService)
		{
			this.Logger = logger;
			this.BarService = barService;
		}
		
		[Route("GetBarProducts")]
		[HttpGet]
		public IActionResult GetBarProducts()
		{
			try
			{
				return new JsonResult(this.BarService.GetBarProducts());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		//TODO:Add the two methods - PostBarMenu and AddBarMenuItem
	}
}
