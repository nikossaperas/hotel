using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Api.Controllers
{
	public class InformationController : ControllerBase
	{
		public IInformationService InformationService { get; set; }

		public InformationController(IInformationService informationService)
		{
			this.InformationService = informationService;
		}

		[HttpGet]
		[Route("InfoItems/Restaurants")]
		[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "InformationItemsCacheProfile")]
		public IActionResult InfosRestaurants()
		{
			try
			{
				return new JsonResult(this.InformationService.GetRestaurantItems());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpGet]
		[Route("InfoItems/Museums")]
		[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "InformationItemsCacheProfile")]
		public IActionResult InfoMuseums()
		{
			try
			{
				return new JsonResult(this.InformationService.GetMuseumItems());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpGet]
		[Route("InfoItems/Souvenirs")]
		[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "InformationItemsCacheProfile")]
		public IActionResult InfoSouvenirs()
		{
			try
			{
				return new JsonResult(this.InformationService.GetSouvenirItems());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpGet]
		[Route("InfoItems/Transportation")]
		[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "InformationItemsCacheProfile")]
		public IActionResult InfoTransportation()
		{
			try
			{
				return new JsonResult(this.InformationService.GetTransportationItems());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
