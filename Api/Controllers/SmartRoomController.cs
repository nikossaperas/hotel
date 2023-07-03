using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class SmartRoomController : MultitenantControllerBase
    {
        private ISmartRoomService SmartRoomService { get; set; }
        public SmartRoomController(ISmartRoomService smartRoomService)
        {
            this.SmartRoomService = smartRoomService;
        }

        [HttpGet]
        [Route("/SmartRoom/AC/Off/{roomNumber}")]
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

        [HttpGet]
        [Route("/SmartRoom/AC/On/{roomNumber}/{temprature}/{wind}")]
        public async Task<IActionResult> ACOn(string roomNumber, string temprature, string wind)
        {
            try
            {
                bool result = await this.SmartRoomService.TurnACOn(roomNumber, temprature, wind);
                return result ? Ok() : Problem();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

