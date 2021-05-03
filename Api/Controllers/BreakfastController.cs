using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Api.Filters;
using Framework.Common;

namespace Api.Controllers
{
	public class BreakfastController : ControllerBase
	{
		private IBreakfastService BreakfastMenuService { get; set; }

		public BreakfastController(IBreakfastService breakfastMenuService)
		{
			this.BreakfastMenuService = breakfastMenuService;
		}

		[Route("GetBreakfastMenu")]
		[HttpGet]
		public IActionResult Get()
		{
			try
			{
				return new JsonResult(this.BreakfastMenuService.GetBreakfastMenu());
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
		[Route("SubmitBreakfastRequest")]
		[Authorize(new[] { Enums.Role.MobileClient })]
		public async Task<IActionResult> SubmitBreakfastRequest([FromBody] BreakfastRequest breakfastRequest)
		{
			try
			{
				SubmitBreakfastRequestResult submitBreakfastRequestResult = await this.BreakfastMenuService.SubmitBreakfastRequest(breakfastRequest);

				return Ok(submitBreakfastRequestResult);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

	}
}
