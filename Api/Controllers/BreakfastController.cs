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
    [Route("{hotelName}/[controller]")]
    public class BreakfastController : ControllerBase
	{
		private IBreakfastService BreakfastMenuService { get; set; }
		private ILogger<BreakfastController> Logger { get; set; }

		public BreakfastController(IBreakfastService breakfastMenuService, ILogger<BreakfastController> logger)
		{
			this.BreakfastMenuService = breakfastMenuService;
			this.Logger = logger;
		}

		[Route("GetBreakfastMenu")]
		[HttpGet]
		public async Task<IActionResult> Get()
		{
			try
			{
				return new JsonResult(await this.BreakfastMenuService.GetBreakfastMenu());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("PostBreakfastMenu")]
		[Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
		public async Task<IActionResult> Post([FromBody] BreakfastMenu BreakfastMenu)
		{
			try
			{
				await this.BreakfastMenuService.Update(BreakfastMenu);

				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("AddBreakfastMenuItem")]
		[Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
		public async Task<IActionResult> AddBreakfastMenuItem([FromBody] BreakfastMenuItemModel newMenuItem)
		{
			try
			{
				await this.BreakfastMenuService.AddBreakfastMenuItem(newMenuItem);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("AddBreakfastCategoryPhoto")]
		[Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
		public async Task<IActionResult> AddBreakfastCategoryPhoto([FromBody] BreakfastMenuCategoryModel categoryModel)
		{
			try
			{
				await this.BreakfastMenuService.AddBreakfastCategoryPhoto(categoryModel);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}



		[HttpPost]
		[Route("UpdateBreakfastMenuCategories")]
		[Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
		public async Task<IActionResult> UpdateMealMenuCategories([FromBody] IEnumerable<BreakfastMenuCategoryModel> updatedMenuCategories)
		{
			try
			{
				await this.BreakfastMenuService.UpdateBreakfastMenuCategories(updatedMenuCategories);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("SubmitBreakfastRequest")]
		[Authorize(new[] { Enums.Role.MobileClient })]
		public async Task<IActionResult> SubmitBreakfastRequest([FromBody] BreakfastRequest breakfastRequest)
		{
			try
			{
				this.Logger.LogInformation($"{nameof(SubmitBreakfastRequest)} on {Utils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")}" );

				var submitBreakfastRequestStopWatch = new Stopwatch();
				submitBreakfastRequestStopWatch.Start();

				SubmitBreakfastRequestResult submitBreakfastRequestResult = await this.BreakfastMenuService.SubmitBreakfastRequest(breakfastRequest);
				
				submitBreakfastRequestStopWatch.Stop();

				this.Logger.LogInformation($"{nameof(SubmitBreakfastRequest)} took {submitBreakfastRequestStopWatch.Elapsed}");

				return Ok(submitBreakfastRequestResult);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
