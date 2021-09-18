using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[Route("")]
	public class HomeController : Controller
	{
		[HttpGet]
		public IActionResult Home()
		{
			string host = this.Request.Host.Host;
            if(host == "www.smart-hotel.gr")
				return View("SmartHotelHome");

			return View();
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
