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
	public class MealMenuController : ControllerBase
	{
		private IMealMenuService MealMenuService { get; set; }

		public MealMenuController(IMealMenuService mealMenuService)
		{
			this.MealMenuService = mealMenuService;
		}

		[Route("GetMealMenu")]
		[HttpGet]
		public IActionResult Get()
		{
			try
			{
				return new JsonResult(this.MealMenuService.GetMealMenu());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("PostMealMenu")]
		[Authorize(new []{Enums.Role.Chef,Enums.Role.PartnersAdministrator})]
		public async Task<IActionResult> Post([FromBody] MealMenu mealMenu)
		{
			try
			{
				await this.MealMenuService.Update(mealMenu);

				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("AddMealMenuItem")]
		[Authorize(new []{Enums.Role.Chef,Enums.Role.PartnersAdministrator})]
		public async Task<IActionResult> AddMealMenuItem([FromBody] MealMenuItemModel newMenuItem)
		{
			try
			{
				await this.MealMenuService.AddMealMenuItem(newMenuItem);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
