using System;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;


namespace Api.Controllers
{
	[Route("[controller]")]
	public class ReservationsController : Controller
	{
		IReservationService ReservationService { get; set; }
		private IIdentityService IdentityService { get; set; }

		private ApiConfiguration ApiConfiguration { get; set; }
		public ReservationsController(IIdentityService identityService, IReservationService reservationService, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
		{
			this.IdentityService = identityService;
			this.ReservationService = reservationService;
			this.ApiConfiguration = apiConfiguration.Value;
		}

		/// <summary>
		/// Used by all clients (mobile apps) to verify a reservation Code
		/// </summary>
		/// <param name="reservationCode"></param>
		/// <param name="installationId"></param>
		/// <returns></returns>
		[Route("VerifyReservation/{reservationCode}/{installationId}")]
		[HttpGet]
		[RequireHttps]
		public async Task<IActionResult> VerifyReservationCode(string reservationCode, string installationId)
		{
			try
			{
				Authorization authorizationModel = await this.ReservationService.VerifyReservationCode(reservationCode, installationId);

				return new JsonResult(authorizationModel);
			}
			catch (UnauthorizedAccessException)
			{
				return new ContentResult { Content = null, StatusCode = StatusCodes.Status401Unauthorized };
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpGet]
		[Route("New/{logInId}")]
		[RequireHttps]
		public IActionResult New(string logInId)
		{
			try
			{
				if (string.IsNullOrEmpty(logInId))
					RedirectToAction("LogIn", "Reception");

				bool logedIn = this.IdentityService.VerifyLogIn(logInId);

				if (!logedIn)
				{
					RedirectToAction("LogIn", "Reception");
				}

				this.Response.Cookies.Append("LogInId", logInId, new CookieOptions { Expires = DateTime.Now.AddYears(50),Secure = true});
				this.Response.Cookies.Append("PartnerToken", this.ApiConfiguration.Settings.ApiSettings.PartnerToken, new CookieOptions { Expires = DateTime.Now.AddYears(50),Secure = true});

				return View();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		/// <summary>
		/// Called on the Web to create a new Reservation Code
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		[Route("GetQRCode")]
		[HttpPost]
		[Authorize(Enums.Role.PartnersAdministrator)]
		[RequireHttps]
		public async Task<IActionResult> GetQRCode([FromBody] CreateReservationRequest model)
		{
			try
			{
				//Get from cookies the LogInId, Check the LoginCache for that cookie 
				//if exists - you just refreshed the cache!(by doing the Get you made a sliding expiration update)
				//if not - send Unauthorized result - this should be handled from the ajax call!

				if (!this.Request.Cookies.ContainsKey("LogInId"))
					return new UnauthorizedResult();

				string logInId = this.Request.Cookies["LogInId"];

				if (!this.IdentityService.VerifyLogIn(logInId))
					return new UnauthorizedResult();

				CreateReservationResponse createReservationResponse = await this.ReservationService.GetReservationCode(model);

				return Json(createReservationResponse);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
