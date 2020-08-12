using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{

	public class ReservationsController : ControllerBase
	{
		IReservationService ReservationService { get; set; }
		public ReservationsController(IReservationService reservationService)
		{
			this.ReservationService = reservationService;
		}

		[Route("VerifyReservation/{code}/{installationId}")]
		[HttpGet]
		[RequireHttps]
		public async Task<IActionResult> VerifyReservationCode(string reservationCode, string installationId)
		{
			try
			{
				AuthorizationModel authorizationModel = await this.ReservationService.VerifyReservationCode(reservationCode, installationId);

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

		[Route("VerifyReservation/GetReservationCode")]
		[HttpPost]
		//[RequireHttps]
		public async Task<IActionResult> CreateReservationCode([FromBody] ReservationRequest model)
		{
			try
			{
				string reservationCode = await this.ReservationService.GetReservationCode(model);

				return Content(reservationCode);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
