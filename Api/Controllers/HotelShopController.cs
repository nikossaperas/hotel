using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Api.Filters;
using Framework.Common;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Framework.Helpers;

namespace Api.Controllers
{
	public class HotelShopController: ControllerBase
	{
		private ILogger<HotelShopController> Logger { get; set; }
		private IHotelShopService HotelShopService {get;set;}

		public HotelShopController(ILogger<HotelShopController> logger,IHotelShopService hotelShopService)
		{
			this.Logger = logger;
			this.HotelShopService = hotelShopService;
		}

		[Route("GetHotelShopProducts")]
		[HttpGet]
		public IActionResult Get()
		{
			try
			{
				return new JsonResult(this.HotelShopService.GetHotelShopProducts());
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
