using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Api.Filters;
using Framework.Common;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Framework.Helpers;
using System.Collections.Generic;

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

		 
		[HttpPost]
		[Route("PostBarMenu")]
		[Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
		public async Task<IActionResult> Post([FromBody] BarProducts barProducts)
		{
			try
			{
				await this.BarService.Update(barProducts);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("AddBarMenuItem")]
		[Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
		public async Task<IActionResult> Post([FromBody] BarProduct barProduct)
		{
			try
			{
				await this.BarService.AddBarMenuMenuItem(barProduct);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
