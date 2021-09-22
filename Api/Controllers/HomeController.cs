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
		
		[HttpGet]
		[Route("smarthotel")]
		public ActionResult HomeSmartHotel()
		{
			return View("SmartHotelHome");
		}

		[HttpGet]
		[Route("privacy_policy")]
		public ActionResult PrivacyPolicy()
		{
			return View("privacy_policy_android");
		}
		
		[HttpGet]
		[Route("privacy_policy_ios")]
		public ActionResult PrivacyPolicyiOS()
		{
			return View("privacy_policy_ios");
		}
	}
}
