using System;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Api.Interfaces;
using System.Linq;
using Framework.Models;
using Microsoft.AspNetCore.Http;

namespace Api.Controllers
{
    [Route("[controller]")]
    public class TabletController : ControllerBase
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

        [HttpGet]
        [Route("GetRoomQRCodeImage/{roomCode}.png")]
        public async Task<IActionResult> GetRoomQRCodeImage(string roomCode)
        {
            try
            {
                byte[] image = await TabletService.GetRoomQRCodeImage(roomCode);

                return File(image, "image/png", $"{roomCode}.png");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}