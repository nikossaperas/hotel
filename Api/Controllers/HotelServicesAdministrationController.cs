using Api.Filters;
using Framework.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[Route("[controller]")]
	public class HotelServicesAdministrationController : Controller
	{
		[HttpGet]
		[Route("ServicesMonitor")]
		//[Authorize(Enums.Role.PartnersAdministrator)]
		//TODO: Add the line above!
		public IActionResult ServicesMonitor()
		{
			return View();
		}
	}
}
