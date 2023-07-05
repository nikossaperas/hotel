using System;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class TabletController : MultitenantControllerBase
    {
        ITabletService TabletService { get; set; }

        public TabletController(ITabletService tabletService)
        {
            this.TabletService = tabletService;
        }

        [HttpGet]
        [Route("GetImage/{roomCode}.png")]
        public async Task<IActionResult> GetTabletImage(string roomCode)
        {
            try
            {
                byte[] image = await TabletService.GetTabletImage(roomCode);

                return File(image, "image/png", $"{roomCode}.png");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

