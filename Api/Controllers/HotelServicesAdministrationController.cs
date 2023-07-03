using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class HotelServicesAdministrationController : MultitenantControllerBase
    {
        private IFirebaseAuthService FirebaseAuthService { get; set; }
        private IHotelServices HotelServices { get; set; }
        private IComplaintsService ComplaintsService { get; set; }
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

        public HotelServicesAdministrationController(IHotelServicesConfigurationService hotelServicesConfigurationService, IHotelServices hotelServices, IFirebaseAuthService firebaseAuthService, IComplaintsService complaintsService)
        {
            this.HotelServices = hotelServices;
            this.FirebaseAuthService = firebaseAuthService;
            this.ComplaintsService = complaintsService;
            this.HotelServicesConfigurationService = hotelServicesConfigurationService;
        }

        [HttpGet]
        [Route("Complaints")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult Complaints()
        {
            return View();
        }

        [HttpGet]
        [Route("ECheckInMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult ECheckInMonitor()
        {
            return View();
        }

        [HttpGet]
        [Route("PaymentsMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult PaymentsMonitor()
        {
            return View();
        }

        [HttpGet]
        [Route("CreatePass")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult CreatePass()
        {
            return View();
        }

        [HttpGet]
        [Route("ServicesMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult ServicesMonitor()
        {
            return View();
        }

        [HttpGet]
        [Route("BasicServiceReuqestMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult BasicServiceReuqestMonitor()
        {
            string requestType = Request.Query["requestType"].ToString();

            string requestTypeTitle;

            switch (requestType)
            {
                case "DoNotDisturbRequests":
                    requestTypeTitle = "Do Not Disturb Requests";
                    break;
                case "AmenitiesRequests":
                    requestTypeTitle = "Amenities Requests";
                    break;
                case "EarlyCheckInRequests":
                    requestTypeTitle = "Early CheckIn Requests";
                    break;
                case "LateCheckOutRequests":
                    requestTypeTitle = "Late CheckOut Requests";
                    break;
                case "BaggageRequests":
                    requestTypeTitle = "Baggage Requests";
                    break;
                default:
                    requestTypeTitle = string.Empty;
                    break;
            }

            ViewBag.RequestType = requestTypeTitle;
            return View();
        }

        [Route("UpdateStatus/BasicService/{serviceType}/{requestKey}/{newStatus}/{partnerInstallationId}")]
        [HttpGet]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public async Task<IActionResult> UpdateBasicServiceRequestStatus(string serviceType, string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateBasicServiceRequestStatus(Utils.GetServiceType(serviceType), requestKey, newStatus, partnerInstallationId, null, false);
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

        [HttpGet]
        [Route("TransferReuqestsMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult TransferReuqestsMonitor()
        {
            ViewBag.RequestType = "Transfer Requests";
            ViewBag.GoogleMapsAPIKey = this.HotelServicesConfigurationService.GetHotelConstants().GoogleMapsAPIKey;
            return View();
        }

        [HttpGet]
        [Route("WineReuqestsMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult WineReuqestsMonitor()
        {
            ViewBag.RequestType = "Bar Requests";
            return View();
        }

        [Route("UpdateStatus/TransferRequest/{requestKey}/{newStatus}/{partnerInstallationId}")]
        [HttpGet]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public async Task<IActionResult> UpdateTransferRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(TransferRequest), requestKey, newStatus, partnerInstallationId, null, false);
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
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public async Task<IActionResult> UpdateWineRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
        {
            try
            {
                bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(WineRequest), requestKey, newStatus, partnerInstallationId, null, false);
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

        [HttpGet]
        [Route("BreakfastRequestsMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult BreakfastRequestsMonitor()
        {
            ViewBag.RequestType = "Breakfast Requests";
            return View();
        }

        [HttpGet]
        [Route("GetFirebaseCustomToken")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public async Task<IActionResult> GetFirebaseCustomToken()
        {
            try
            {
                string token = await this.FirebaseAuthService.GetCustomToken();

                if (string.IsNullOrEmpty(token))
                    return Problem();

                return Content(token);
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

        [Route("ReplyToComplaint/{id}")]
        [HttpGet]
        [Authorize(new[] { Enums.Role.PartnersAdministrator })]
        //[RequireHttps]
        public async Task<IActionResult> ReplyToComplaint(int id)
        {
            try
            {
                Complaint complaint = await this.ComplaintsService.GetComplaint(id);
                return View(complaint);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
