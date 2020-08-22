using System;
using System.Threading.Tasks;
using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Framework.Models.Administration.ReceptionRequest;
using Framework.Models.Administration.ReceptionResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace Api.Controllers
{
	[Route("[controller]")]
	public class ReceptionController : Controller
	{
		private IIdentityService IdentityService { get; set; }

		public ReceptionController(IIdentityService identityService)
		{
			this.IdentityService = identityService;
		}

		[HttpGet]
		[Route("LogIn")]
		//[RequireHttps]
		public IActionResult LogIn()
		{
			return View();
		}

		[HttpPost]
		[Route("RequestLogIn")]
		//[RequireHttps]
		public async Task<IActionResult> LogIn([FromBody] ReceptionLogInRequest logInRequest)
		{
			try
			{
				ReceptionLogInResponse loginResult = await this.IdentityService.Login(logInRequest.Email, logInRequest.Password);
				return Json(loginResult);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpGet]
		[Route("Reservations/{logInId}")]
		//[RequireHttps]
		public IActionResult Reservations(string logInId)
		{
			try
			{
				if (string.IsNullOrEmpty(logInId))
					return View("LogIn");

				bool logedIn = this.IdentityService.VerifyLogIn(logInId);
				
				if (!logedIn)
				{
					return View("LogIn");
				}

				this.Response.Cookies.Append("PartnerToken", "0Ndj=#Kjd/q7LaPEyl;Q/=Lt`RS%?%",
					new CookieOptions{ Expires = DateTime.Now.AddMinutes(20d)});
				
				return View();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("GetQRCode")]
		//[RequireHttps]
		[Authorize(Enums.Role.Partner)]
		public IActionResult GetQRCode([FromBody] object input)
		{
			return Ok();
		}
	}
}
