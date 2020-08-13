using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Api.Controllers
{
	public class InformationsController : ControllerBase
	{
		public IInformationsService InformationsService { get; set; }

		public InformationsController(IInformationsService informationsService)
		{
			this.InformationsService = informationsService;
		}

		[HttpGet]
		[Route("InfoItems/Restaurants")]
		[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "InformationItemsCacheProfile")]
		public IActionResult InfosRestaurants()
		{
			try
			{
				return new JsonResult(this.InformationsService.GetRestaurantItems());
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
				return new JsonResult(this.InformationsService.GetMuseumItems());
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
				return new JsonResult(this.InformationsService.GetSouvenirItems());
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
				return new JsonResult(this.InformationsService.GetTransportationItems());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
