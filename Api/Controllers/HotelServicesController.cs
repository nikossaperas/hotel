using System;
using System.Threading.Tasks;
using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Framework.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class HotelServicesController : MultitenantControllerBase
    {
        private IHotelServices HotelServices { get; set; }
        private ILogger<HotelServicesController> Logger { get; set; }

        public HotelServicesController(IHotelServices hotelServices, ILogger<HotelServicesController> logger)
        {
            this.HotelServices = hotelServices;
            this.Logger = logger;
        }

        [Route("UpdateStatus/BasicService/{serviceType}/{requestKey}/{newStatus}/{partnerInstallationId}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(Enums.Role.MobileClient)]
        public async Task<IActionResult> UpdateBasicServiceRequestStatus(string serviceType, string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateBasicServiceRequestStatus(serviceType, requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("UpdateStatus/MealRequest/{requestKey}/{newStatus}/{partnerInstallationId}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(Enums.Role.MobileClient)]
        public async Task<IActionResult> UpdateMealRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(MealRequest), requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("UpdateStatus/WineRequest/{requestKey}/{newStatus}/{partnerInstallationId}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(Enums.Role.MobileClient)]
        public async Task<IActionResult> UpdateWineRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(WineRequest), requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("UpdateStatus/BreakfastRequest/{requestKey}/{newStatus}/{partnerInstallationId}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(Enums.Role.MobileClient)]
        public async Task<IActionResult> UpdateBreakfastRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(BreakfastRequest), requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("UpdateStatus/TransferRequest/{requestKey}/{newStatus}/{partnerInstallationId}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(Enums.Role.MobileClient)]
        public async Task<IActionResult> UpdateTransferRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(TransferRequest), requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("ChargeTheRoom/{requestKey}/{requestType}")]
        [HttpGet]
        //[RequireHttps]
        [Authorize(Enums.Role.MobileClient)]
        public async Task<IActionResult> ChargeTheRoom(string requestKey, string requestType)
        {
            try
            {
                bool result = await this.HotelServices.ChargeTheRoom(requestKey, requestType, Request.Headers["FirebaseUserToken"]);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        [Route("GetLatestAcceptedBaggageRequestsForRoomNumber")]
        public async Task<IActionResult> GetLatestAcceptedBaggageRequestsForRoomNumber([FromBody] BaggageRequest baggageRequest)
        {
            try
            {
                IRequestModel result = await this.HotelServices.GetLatestAcceptedBaggageRequest(baggageRequest.RoomNumber.ToString());
                return new JsonResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        [Route("CreateInProgressBaggageRequest")]
        public async Task<IActionResult> CreateInProgressBaggageRequest([FromBody] InProgressBaggageRequest inProgressBaggageRequest)
        {
            try
            {
                string result = await this.HotelServices.CreateInProgressRequest<InProgressBaggageRequest>(inProgressBaggageRequest);
                return string.IsNullOrEmpty(result) ? Problem() : Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        [Route("UpdateInProgressBaggageRequest")]
        public async Task<IActionResult> UpdateInProgressBaggageRequest([FromBody] InProgressBaggageRequest baggageRequest)
        {
            try
            {
                bool result = await this.HotelServices.UpdateInProgressRequest<InProgressBaggageRequest>(baggageRequest);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        [Route("HotelServices/Error")]
        public IActionResult UpdateStatusError([FromBody] ApiError error)
        {
            this.Logger.LogInformation(error.Message);
            return Ok();
        }

        [HttpGet]
        [Route("DeleteCollection")]
        //[RequireHttps]
        [Authorize(Enums.Role.Administrator)]
        public async Task<IActionResult> DeleteCollection()
        {
            try
            {
                var result = await this.HotelServices.DeleteCollection<WineRequest>();
                if (result)
                    return Ok();
                else
                    return Problem();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
