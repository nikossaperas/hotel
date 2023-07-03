using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Api.Filters;
using Framework.Common;
using System.IO;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class ECheckInController : MultitenantControllerBase
    {
        private IECheckInService ECheckInService { get; set; }

        public ECheckInController(IECheckInService eCheckInService, ILogger<ECheckInController> logger)
        {
            this.ECheckInService = eCheckInService;
        }

        [Route("StoreECheckInData")]
        [HttpPost]
        [Authorize(new[] { Enums.Role.MobileClient })]
        //[RequireHttps]
        public IActionResult StoreECheckInData([FromBody] ECheckInModel eCheckInModel)
        {
            try
            {
                this.ECheckInService.StoreECheckInData(eCheckInModel);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


        [Route("HasCustomerECheckedIn/{reservationCode}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(new[] { Enums.Role.MobileClient })]
        public async Task<IActionResult> HasCustomerECheckedIn(string reservationCode)
        {
            try
            {
                bool result = await this.ECheckInService.CheckInFilesExist(reservationCode);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("CheckECheckinDocumentsExist/{reservationCode}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(new[] { Enums.Role.PartnersAdministrator })]
        public async Task<IActionResult> CheckECheckinDocumentsExist(string reservationCode)
        {
            try
            {
                bool result = await this.ECheckInService.CheckInFilesExist(reservationCode);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("GetECheckInData/{reservationCode}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(Enums.Role.PartnersAdministrator)]
        public async Task<IActionResult> GetECheckInData(string reservationCode)
        {
            try
            {
                byte[] eChekciInFiles = await this.ECheckInService.GetECheckInFiles(reservationCode);
                return File(new MemoryStream(eChekciInFiles), "application/octet-stream", $"{reservationCode}.zip");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("DeleteECheckInData/{reservationCode}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(new[] { Enums.Role.MobileClient })]
        public async Task<IActionResult> DeleteECheckInData(string reservationCode)
        {
            try
            {
                await this.ECheckInService.DeleteECheckInData(reservationCode);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
