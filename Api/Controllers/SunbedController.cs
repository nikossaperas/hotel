using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Api.Filters;
using Framework.Common;
using Framework.Models;
using System;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class SunbedController : MultitenantControllerBase
    {
        private ISunbedService SunbedService { get; set; }

        public SunbedController(ISunbedService sunbedService)
        {
            this.SunbedService = sunbedService;
        }

        [HttpPost]
        [Route("SubmitSunbedRequests")]
        [Authorize(new[] { Enums.Role.MobileClient })]
        //[RequireHttps]
        public async Task<IActionResult> SubmitSunbedRequest([FromBody] SunbedRequest[] sunbedRequests)
        {
            try
            {
                SubmitSunbedRequestResult submitSunbedRequestResult = await this.SunbedService.SubmitSunbedRequests(sunbedRequests, Request.Headers["FirebaseUserToken"]);

                if (submitSunbedRequestResult.Success == false)
                    return new JsonResult(submitSunbedRequestResult) { StatusCode = StatusCodes.Status500InternalServerError };

                return Ok(submitSunbedRequestResult);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
