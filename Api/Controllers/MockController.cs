using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class MockController : MultitenantControllerBase
    {
        private ILogger<MockController> Logger { get; set; }
        private IWeatherService WeatherService { get; set; }
        private IReservationService ReservationService { get; set; }
        private IDidYouKnowNotificationService DidYouKnowNotificationService { get; set; }
        private ISwimmingPoolInfoNotificationService SwimmingPoolInfoService { get; set; }
        private IKeyGenerator KeyGenerator { get; set; }

        public MockController(ILogger<MockController> logger, IWeatherService weatherService, IDidYouKnowNotificationService didYouKnowNotificationService, IReservationService reservationService, ISwimmingPoolInfoNotificationService swimmingPoolInfoService, IKeyGenerator keyGenerator)
        {
            this.Logger = logger;
            this.WeatherService = weatherService;
            this.ReservationService = reservationService;
            this.KeyGenerator = keyGenerator;
            this.DidYouKnowNotificationService = didYouKnowNotificationService;
            this.SwimmingPoolInfoService = swimmingPoolInfoService;
        }

        [Route("SendWeatherNotification/{serverApiToken}")]
        [HttpGet]
        public async Task<IActionResult> SendWeatherNotification(string serverApiToken)
        {
            try
            {
                await this.WeatherService.NotifyForTodaysWeather();
                return Ok();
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

        [Route("SendDidYouKnowNotification/{email}")]
        [HttpGet]
        public async Task<IActionResult> SendDidYouKnowNotification(string email)
        {
            try
            {
                await this.DidYouKnowNotificationService.SendDidYouKnowNotificationToEmail(email);
                return Ok();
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

        [Route("SendSwimmingPoolInfoNotification/{email}")]
        [HttpGet]
        public async Task<IActionResult> SendSwimmingPoolInfoNotification(string email)
        {
            try
            {
                await this.SwimmingPoolInfoService.SendSwimmingPoolInfoNotificationToEmail(email);
                return Ok();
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


        [Route("CreateReservation/{email}/{roomnumber}/{checkindate}/{checkoutdate}/{serverApiToken}")]
        [HttpGet]
        public async Task<IActionResult> CreateReservation(string email, string roomnumber, string checkindate, string checkoutdate)
        {
            try
            {
                DateTime checkInDate = DateTime.ParseExact(checkindate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                DateTime checkOutDate = DateTime.ParseExact(checkoutdate, "dd-MM-yyyy", CultureInfo.InvariantCulture);

                //Generate Reservation Code and Adding dash en every 6 chars
                string reservationCode = Regex.Replace(this.KeyGenerator.GetUniqueId(), ".{6}(?!$)", "$0-");
                List<Reservation> mockReservationsList = new List<Reservation> { new Reservation { CheckInDate = checkInDate, CheckOutDate = checkOutDate, EMail = email, RoomNumber = roomnumber, ReservationCode = reservationCode } };

                await this.ReservationService.CreateReservations(mockReservationsList, sendEmail: true);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
