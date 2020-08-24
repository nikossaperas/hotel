using System;
using System.Linq;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Filters;
using Api.Interfaces;
using FluentValidation.Results;
using Framework.Common;
using Framework.Models.Administration.ReceptionRequest;
using Framework.Models.Administration.ReceptionResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Controllers
{
	[Route("[controller]")]
	public class ReceptionController : Controller
	{
		private IIdentityService IdentityService { get; set; }

		private ApiConfiguration ApiConfiguration { get; set; }

		public ReceptionController(IIdentityService identityService, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
		{
			this.IdentityService = identityService;
			this.ApiConfiguration = apiConfiguration.Value;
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
				ReceptionLogInRequestValidator validator = new ReceptionLogInRequestValidator();
				ValidationResult validationResult = validator.Validate(logInRequest);

				if (validationResult.Errors.Any())
				{
					ReceptionLogInResponse loginResult = new ReceptionLogInResponse
					{
						Success = false,
						LogInId = string.Empty,
						ErrorMessage = validationResult.Errors.First().ErrorMessage
					};

					return Json(loginResult);
				}
				else
				{
					ReceptionLogInResponse loginResult = await this.IdentityService.Login(logInRequest.Email, logInRequest.Password);
					return Json(loginResult);
				}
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

				this.Response.Cookies.Append("LogInId", logInId, new CookieOptions { Expires = DateTime.Now.AddYears(50) });
				this.Response.Cookies.Append("PartnerToken", this.ApiConfiguration.Settings.ApiSettings.PartnerToken, new CookieOptions { Expires = DateTime.Now.AddYears(50) });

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
			//Get from cookies the LogInId, Check that LoginCache for that cookie 
			//if exists - you just refreshed the cache!(by doing the Get you made a sliding expiration update)
			//if not - send Unothorizes result - this should be handled from the ajax call!

			if (!this.Request.Cookies.ContainsKey("LogInId"))
				return new UnauthorizedResult();

			string logInId = this.Request.Cookies["LogInId"];

			if (!this.IdentityService.VerifyLogIn(logInId))
				return new UnauthorizedResult();

			//TODO: Move on from here!

			return Ok();
		}
	}
}
