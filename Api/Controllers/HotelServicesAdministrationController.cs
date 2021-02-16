using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
	[Route("[controller]")]
	public class HotelServicesAdministrationController : Controller
	{
		private IFirebaseAuthService FirebaseAuthService { get; set; }

		public HotelServicesAdministrationController(IFirebaseAuthService firebaseAuthService)
		{
			this.FirebaseAuthService = firebaseAuthService;
		}

		[HttpGet]
		[Route("ServicesMonitor")]
		//[Authorize(Enums.Role.PartnersAdministrator)]
		//TODO: Add the line above!
		public IActionResult ServicesMonitor()
		{
			return View();
		}

		[HttpGet]
		[Route("GetFirebaseCustomToken")]
		//[Authorize(Enums.Role.PartnersAdministrator)]
		//TODO: Add the line above!
		public async Task<IActionResult> GetFirebaseCustomToken()
		{
			try
			{
				string token = await this.FirebaseAuthService.GetCustomToken();
				
				if (string.IsNullOrEmpty(token))
					return Problem();
				
				return Content(token);
			}
			catch (UnauthorizedAccessException)
			{
				return StatusCode(StatusCodes.Status401Unauthorized);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
