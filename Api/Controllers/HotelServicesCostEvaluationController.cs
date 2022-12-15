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
    public class HotelServicesCostEvaluationController : Controller
    {
        private ILogger<HotelServicesCostEvaluationController> Logger { get; set; }
        private IHotelServicesCostEvaluationService HotelServicesCostEvaluationService { get; set; }

        public HotelServicesCostEvaluationController(ILogger<HotelServicesCostEvaluationController> logger, IHotelServicesCostEvaluationService hotelServicesCostEvaluationService)
        {
            this.Logger = logger;
            this.HotelServicesCostEvaluationService = hotelServicesCostEvaluationService;
        }


        [HttpPost]
        [Route("GetTransferRequestCost")]
        //[RequireHttps]
        public IActionResult GetTransferRequestCost([FromBody] TransferRequestCostRequest transferRequestCostRequest)
        {
            try
            {
                TransferRequestCostResponse result = this.HotelServicesCostEvaluationService.EvaluateTransferRequestCost(transferRequestCostRequest.FromLat, transferRequestCostRequest.FromLng, transferRequestCostRequest.ToLat, transferRequestCostRequest.ToLng);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("ShowMapSquareAreas")]
        public IActionResult ShowMapSquareAreas()
        {
            try
            {
                string iFrameUrl = this.HotelServicesCostEvaluationService.GetShowMapAreasUrl();
                ViewBag.GoogleMapsAPIKey = Constants.GoogleMapsAPIKey;
                return View();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("GetMapSquaresAreasPolygons")]
        public IActionResult GetMapSquaresAreasPolygons()
        {
            try
            {
                var mapSquareAreasPolygons = this.HotelServicesCostEvaluationService.GetMapSquareAreasPolygons();
                return Json(mapSquareAreasPolygons);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

