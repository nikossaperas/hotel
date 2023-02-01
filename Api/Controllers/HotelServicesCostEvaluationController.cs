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
                return success?Ok(success) :Problem();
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
		public async Task<IActionResult> GetMapAreasCost(string areaA,string areaB)
        {
            try
            {
				var mapAreasCost = await this.HotelServicesCostEvaluationService.GetMapAreasCost(areaA,areaB);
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

