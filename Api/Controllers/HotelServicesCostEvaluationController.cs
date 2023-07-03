using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Api.Configuration;
using Api.Interfaces;
using Framework.Common;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Api.Services.HotelServices;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class HotelServicesCostEvaluationController : MultitenantControllerBase
    {
        private ILogger<HotelServicesCostEvaluationController> Logger { get; set; }
        private IHotelServicesCostEvaluationService HotelServicesCostEvaluationService { get; set; }
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

        public HotelServicesCostEvaluationController(ILogger<HotelServicesCostEvaluationController> logger, IHotelServicesCostEvaluationService hotelServicesCostEvaluationService, IHotelServicesConfigurationService hotelServicesConfigurationService)
        {
            this.Logger = logger;
            this.HotelServicesCostEvaluationService = hotelServicesCostEvaluationService;
            this.HotelServicesConfigurationService = hotelServicesConfigurationService;
        }

        [HttpPost]
        [Route("HotelServicesCostEvaluation/GetTransferRequestCost")]
        //[RequireHttps]
        public async Task<IActionResult> GetTransferRequestCost([FromBody] TransferRequestCostRequest transferRequestCostRequest)
        {
            try
            {
                TransferRequestCostResponse result = await this.HotelServicesCostEvaluationService.EvaluateTransferRequestCost(transferRequestCostRequest.FromLat, transferRequestCostRequest.FromLng, transferRequestCostRequest.ToLat, transferRequestCostRequest.ToLng);
                return Ok(result.Cost);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("TransferRequestsCostSettings")]
        //[RequireHttps]
        public IActionResult TransferRequestsCostSettings()
        {
            try
            {
                ViewBag.GoogleMapsAPIKey = this.HotelServicesConfigurationService.GetHotelConstants().GoogleMapsAPIKey;
                ViewBag.Areas = this.HotelServicesCostEvaluationService.GetTransferRequestSquareBasedMapSettings();
                return View();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("GetMapSquaresAreasPolygons")]
        //[RequireHttps]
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

        [HttpGet]
        [Route("ClearMapSquaresAreasPolygons")]
        //[RequireHttps]
        public async Task<IActionResult> ClearMapSquaresAreasPolygons()
        {
            try
            {
                bool success = await this.HotelServicesCostEvaluationService.ClearMapSquareAreasPolygons();
                return success ? Ok(success) : Problem();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        [Route("SaveMapSquareAreasPolygons")]
        //[RequireHttps]
        public async Task<IActionResult> SaveMapSquareAreasPolygons([FromBody] List<MapSquareArea> mapSquareAreasPolygons)
        {
            try
            {
                await this.HotelServicesCostEvaluationService.SaveMapSquareAreas(mapSquareAreasPolygons);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("GetMapAreasCost")]
        //[RequireHttps]
        public async Task<IActionResult> GetMapAreasCost(string areaA, string areaB)
        {
            try
            {
                var mapAreasCost = await this.HotelServicesCostEvaluationService.GetMapAreasCost(areaA, areaB);
                return Ok(mapAreasCost);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        [Route("SaveMapAreasCosts")]
        //[RequireHttps]
        public async Task<IActionResult> SaveMapAreasCosts([FromBody] MapAreasCostItem mapAreaCostItem)
        {
            try
            {
                await this.HotelServicesCostEvaluationService.SaveMapAreasCost(mapAreaCostItem);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

