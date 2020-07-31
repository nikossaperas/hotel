using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[Route("")]
	public class HomeController : Controller
	{
		[HttpGet]
		public IActionResult Home()
		{
			return View();
		}
	}
}
