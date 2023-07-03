using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Api.Filters;
using Framework.Common;
using System.Collections.Generic;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class MealMenuController : MultitenantControllerBase
    {
        private IMealMenuService MealMenuService { get; set; }

        public MealMenuController(IMealMenuService mealMenuService)
        {
            this.MealMenuService = mealMenuService;
        }

        [Route("GetMealMenu")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                return new JsonResult(await this.MealMenuService.GetMealMenu());
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        [Route("PostMealMenu")]
        [Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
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
        [Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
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

        [HttpPost]
        [Route("UpdateMealMenuCategories")]
        [Authorize(new[] { Enums.Role.Chef, Enums.Role.PartnersAdministrator })]
        public async Task<IActionResult> UpdateMealMenuCategories([FromBody] IEnumerable<MealMenuCategoryModel> updatedMenuCategories)
        {
            try
            {
                await this.MealMenuService.UpdateMealMenuCategories(updatedMenuCategories);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
