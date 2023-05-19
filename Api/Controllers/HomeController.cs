using Api.Configuration;
using Api.Interfaces;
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
        private IKeyGenerator KeyGenerator { get; set; }
        private IReservationService ReservationService { get; set; }
        private ApiConfiguration ApiConfiguration { get; set; }

        public HomeController(IKeyGenerator keyGenerator, IReservationService reservationService, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
        {
            this.KeyGenerator = keyGenerator;
            this.ReservationService = reservationService;
            this.ApiConfiguration = apiConfiguration.Value;
        }

        [HttpGet]
        public IActionResult Home(string hotelName)
        {
            if (this.ApiConfiguration.Settings.ApiSettings.ClientMode)
                return new JsonResult(Constants.HotelName);

            ViewBag.GoogleMapsAPIKey = Constants.GoogleMapsAPIKey; //TODO:Fix the constants and the jobs!!
            return View($"{hotelName}/{nameof(Home)}");
        }

        [HttpGet]
        [Route("smarthotel")]
        public async Task<IActionResult> SmartHotelHome(string hotelName)
        {
            if (this.ApiConfiguration.Settings.ApiSettings.ClientMode)
                return new JsonResult(Constants.HotelName);

            ViewBag.GoogleMapsAPIKey = Constants.GoogleMapsAPIKey;
            string demolink = string.Empty;

            try
            {
                DateTime checkInDate = Utils.GetCurrentLocalDateTime();
                DateTime checkOutDate = Utils.GetCurrentLocalDateTime().AddDays(6);

                //Generate Reservation Code and Adding dash en every 6 chars
                string reservationCode = Regex.Replace(this.KeyGenerator.GetUniqueId(), ".{6}(?!$)", "$0-");
                Reservation mockReservation = new Reservation { CheckInDate = checkInDate, CheckOutDate = checkOutDate, EMail = "test@gmail.com", RoomNumber = "23", ReservationCode = reservationCode };

                await this.ReservationService.CreateReservations(new List<Reservation>() { mockReservation }, sendEmail: true);

                demolink = Utils.GetPlatformSelectorPath(mockReservation.ReservationCode);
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
            if (this.ApiConfiguration.Settings.ApiSettings.ClientMode)
                return new JsonResult(Constants.HotelName);

            string demolink = string.Empty;

            try
            {
                DateTime checkInDate = Utils.GetCurrentLocalDateTime();
                DateTime checkOutDate = Utils.GetCurrentLocalDateTime().AddDays(6);

                //Generate Reservation Code and Adding dash en every 6 chars								
                string reservationCode = Regex.Replace(this.KeyGenerator.GetUniqueId(), ".{6}(?!$)", "$0-");
                Reservation mockReservation = new Reservation { CheckInDate = checkInDate, CheckOutDate = checkOutDate, EMail = "test@gmail.com", RoomNumber = "23", ReservationCode = reservationCode };

                await this.ReservationService.CreateReservations(new List<Reservation>() { mockReservation }, sendEmail: true);

                demolink = Utils.GetPlatformSelectorPath(mockReservation.ReservationCode);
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
