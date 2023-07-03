using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class EventsController : ControllerBase
    {
        private IEventsService EventsService { get; set; }

        public EventsController(IEventsService eventsService)
        {
            this.EventsService = eventsService;
        }

        [Route("Events/{id}")]
        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                return new JsonResult(await this.EventsService.GetEvent(id));
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("Events/All")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                return new JsonResult(await this.EventsService.GetEvents());
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
