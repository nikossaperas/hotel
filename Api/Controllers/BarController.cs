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
    [Route("{hotelName}/[controller]")]
    public class BarController : MultitenantControllerBase
    {

        private IBarService BarService { get; set; }

        public BarController(IBarService barService)
        {
            this.BarService = barService;
        }

        [Route("GetBarProducts")]
        [HttpGet]
        public async Task<IActionResult> GetBarProducts()
        {
            try
            {
                return new JsonResult(await this.BarService.GetBarProducts());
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
