using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class SmartRoomController : Controller
    {
        private ISmartRoomService SmartRoomService { get; set; }
        public SmartRoomController(ISmartRoomService smartRoomService)
        {
            this.SmartRoomService = smartRoomService;
        }

        [HttpGet]
        [Route("/SmartRoom/ACC/Off/{roomNumber}")]
        public async Task<IActionResult> ACOff(string roomNumber)
        {
            try
            {
                bool result = await this.SmartRoomService.TurnACOff(roomNumber);
                return result ? Ok() : Problem();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

