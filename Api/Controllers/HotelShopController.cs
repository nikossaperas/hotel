using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class HotelShopController : MultitenantControllerBase
    {
        private ILogger<HotelShopController> Logger { get; set; }
        private IHotelShopService HotelShopService { get; set; }

        public HotelShopController(IHotelShopService hotelShopService, ILogger<HotelShopController> logger)
        {
            this.Logger = logger;
            this.HotelShopService = hotelShopService;
        }

        [Route("GetHotelShopProducts")]
        [HttpGet]
        public async Task<IActionResult> GetHotelShopProducts()
        {
            try
            {
                return new JsonResult(await this.HotelShopService.GetHotelShopProducts());
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
