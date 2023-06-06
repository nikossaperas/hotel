using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class PlatformSelectorController : Controller
	{
		[HttpGet]
		public IActionResult PlatformSelector()
		{
			return View("PlatformSelector");
		}
	}
}
