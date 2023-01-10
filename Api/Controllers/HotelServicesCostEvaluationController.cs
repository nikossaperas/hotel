using System;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Framework.Common;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Controllers
{
    public class HotelServicesCostEvaluationController : Controller
    {
        private ILogger<HotelServicesCostEvaluationController> Logger { get; set; }
        private IHotelServicesCostEvaluationService HotelServicesCostEvaluationService { get; set; }
        private ApiConfiguration ApiConfiguration { get; set; }

        public HotelServicesCostEvaluationController(IOptionsSnapshot<ApiConfiguration> applicationConfiguration,ILogger<HotelServicesCostEvaluationController> logger, IHotelServicesCostEvaluationService hotelServicesCostEvaluationService)
        {
            this.Logger = logger;
            this.HotelServicesCostEvaluationService = hotelServicesCostEvaluationService;
            this.ApiConfiguration = applicationConfiguration.Value;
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
        [Route("TransferRequestsCostSettings")]
        public IActionResult TransferRequestsCostSettings()
        {
            try
            {
                ViewBag.GoogleMapsAPIKey = Constants.GoogleMapsAPIKey;
                ViewBag.Areas = this.ApiConfiguration.Settings.CostEvaluationSettings.TransferRequestSquareBasedMapSettings;
                return View();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("GetMapSquaresAreasPolygons")]
        public async Task<IActionResult> GetMapSquaresAreasPolygons()
        {
            try
            {
                var mapSquareAreasPolygons = await this.HotelServicesCostEvaluationService.GetMapSquareAreasPolygons();
                return Json(mapSquareAreasPolygons);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

