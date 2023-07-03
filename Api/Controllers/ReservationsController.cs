using System;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Azure.NotificationHubs;
using Microsoft.Extensions.Options;

namespace Api.Controllers
{
    [Route("[controller]")]
    public class ReservationsController : MultitenantControllerBase
    {
        IReservationService ReservationService { get; set; }

        public ReservationsController(IReservationService reservationService)
        {
            this.ReservationService = reservationService;
        }


        [Route("GetRoomNumberForReservation/{reservationCode}/")]
        [HttpGet]
        [Authorize(Enums.Role.MobileClient)]
        //[RequireHttps]
        public async Task<IActionResult> GetRoomNumberForReservation(string reservationCode)
        {
            try
            {
                string roomNumber = await this.ReservationService.GetRoomNumberForReservation(reservationCode);

                return Ok(roomNumber);
            }
            catch (UnauthorizedAccessException)
            {
                return new ContentResult { Content = null, StatusCode = StatusCodes.Status401Unauthorized };
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Used by all clients (mobile apps) to verify a reservation Code
        /// </summary>
        /// <param name="reservationCode"></param>
        /// <param name="installationId"></param>
        /// <returns></returns>
        [Route("VerifyReservation/{reservationCode}/{installationId}")]
        [HttpGet]
        //[RequireHttps]
        public async Task<IActionResult> VerifyReservationCode(string reservationCode, string installationId)
        {
            try
            {
                Authorization authorizationModel = await this.ReservationService.VerifyReservationCode(reservationCode, installationId);

                return new JsonResult(authorizationModel);
            }
            catch (UnauthorizedAccessException)
            {
                return new ContentResult { Content = null, StatusCode = StatusCodes.Status401Unauthorized };
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Called on the Web to create a new Reservation Code
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [Route("GetQRCode")]
        [HttpPost]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public async Task<IActionResult> GetQRCode([FromBody] CreateReservationRequest model)
        {
            try
            {
                CreateReservationResponse createReservationResponse = await this.ReservationService.GetReservationCode(model);

                return new JsonResult(createReservationResponse);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("GetCurrentReservationsForRoomNumber/{roomNumber}")]
        //[RequireHttps]
        [Authorize(Enums.Role.PartnersAdministrator)]
        public async Task<IActionResult> GetCurrentReservationsForRoomNumber(string roomNumber)
        {
            try
            {
                var result = await this.ReservationService.GetCurrentReservationsForRoomNumber(roomNumber);
                return new JsonResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("GetAllReservationsForRoomNumber/{roomNumber}")]
        //[RequireHttps]
        [Authorize(Enums.Role.PartnersAdministrator)]
        public async Task<IActionResult> GetAllReservationsForRoomNumber(string roomNumber)
        {
            try
            {
                var result = await this.ReservationService.GetAllReservationsForRoomNumber(roomNumber);
                return new JsonResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
