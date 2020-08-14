using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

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
		public async Task<IActionResult> Post(MealMenu mealMenu)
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
		public Task<IActionResult> AddMealMenuItem(MealMenuItem newMenuItem)
		{
			//TODO: MOVE ON FROM HERE!
			throw new NotImplementedException();
		}
	}
}
