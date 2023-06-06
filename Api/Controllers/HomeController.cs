using Api.Configuration;
using Api.Interfaces;
using Autofac;
using Autofac.Multitenant;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class HomeController : Controller
    {
        private IKeyGenerator KeyGenerator;
        private IHotelServicesConfigurationService HotelServicesConfigurationService;
        private IReservationService ReservationService;

        public HomeController(IKeyGenerator keyGenerator, IHotelServicesConfigurationService hotelServicesConfigurationService, IReservationService reservationService)
        {
            this.KeyGenerator = keyGenerator;
            this.HotelServicesConfigurationService = hotelServicesConfigurationService;
            this.ReservationService = reservationService;
        }

        [HttpGet]
        public IActionResult Home(string hotelName)
        {
            if (this.HotelServicesConfigurationService.GetHotelApiConfiguration().Settings.ApiSettings.ClientMode)
                return new JsonResult(this.HotelServicesConfigurationService.GetHotelConstants().HotelName);

            ViewBag.GoogleMapsAPIKey = this.HotelServicesConfigurationService.GetHotelConstants().GoogleMapsAPIKey; //TODO:Fix the constants and the jobs!!
            return View($"{hotelName}/{nameof(Home)}");
        }

        [HttpGet]
        [Route("smarthotel")]
        public async Task<IActionResult> SmartHotelHome(string hotelName)
        {
            if (this.HotelServicesConfigurationService.GetHotelApiConfiguration().Settings.ApiSettings.ClientMode)
                return new JsonResult(this.HotelServicesConfigurationService.GetHotelConstants().HotelName);

            ViewBag.GoogleMapsAPIKey = this.HotelServicesConfigurationService.GetHotelConstants().GoogleMapsAPIKey;
            string demolink = string.Empty;

            try
            {
                DateTime checkInDate = Utils.GetCurrentLocalDateTime();
                DateTime checkOutDate = Utils.GetCurrentLocalDateTime().AddDays(6);

                //Generate Reservation Code and Adding dash en every 6 chars
                string reservationCode = Regex.Replace(this.KeyGenerator.GetUniqueId(), ".{6}(?!$)", "$0-");
                Reservation mockReservation = new Reservation { CheckInDate = checkInDate, CheckOutDate = checkOutDate, EMail = "test@gmail.com", RoomNumber = "23", ReservationCode = reservationCode };

                await this.ReservationService.CreateReservations(new List<Reservation>() { mockReservation }, sendEmail: true);

                demolink = Utils.GetPlatformSelectorPath(this.HotelServicesConfigurationService.GetHotelConstants(),mockReservation.ReservationCode);
            }
            catch (Exception)
            {

            }

            ViewBag.demoLink = demolink;
            return View($"{hotelName}/{nameof(SmartHotelHome)}");
        }

        [HttpGet]
        [Route("smarthoteldemo")]
        public async Task<IActionResult> SmartHotelHomeDemo(string hotelName)
        {
            if (this.HotelServicesConfigurationService.GetHotelApiConfiguration().Settings.ApiSettings.ClientMode)
                return new JsonResult(this.HotelServicesConfigurationService.GetHotelConstants().HotelName);

            string demolink = string.Empty;

            try
            {
                DateTime checkInDate = Utils.GetCurrentLocalDateTime();
                DateTime checkOutDate = Utils.GetCurrentLocalDateTime().AddDays(6);

                //Generate Reservation Code and Adding dash en every 6 chars								
                string reservationCode = Regex.Replace(this.KeyGenerator.GetUniqueId(), ".{6}(?!$)", "$0-");
                Reservation mockReservation = new Reservation { CheckInDate = checkInDate, CheckOutDate = checkOutDate, EMail = "test@gmail.com", RoomNumber = "23", ReservationCode = reservationCode };

                await this.ReservationService.CreateReservations(new List<Reservation>() { mockReservation }, sendEmail: true);

                demolink = Utils.GetPlatformSelectorPath(this.HotelServicesConfigurationService.GetHotelConstants(),mockReservation.ReservationCode);
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(SmartHotelHome), $"{hotelName}/HomeController");
            }

            ViewBag.demoLink = demolink;
            return View($"{hotelName}/{nameof(SmartHotelHomeDemo)}");
        }

        [HttpGet]
        [Route("privacy_policy")]
        public ActionResult PrivacyPolicy(string hotelName)
        {
            return View($"{hotelName}/privacy_policy_android");
        }

        [HttpGet]
        [Route("privacy_policy_ios")]
        public ActionResult PrivacyPolicyiOS(string hotelName)
        {
            return View($"{hotelName}/privacy_policy_ios");
        }
    }
}
