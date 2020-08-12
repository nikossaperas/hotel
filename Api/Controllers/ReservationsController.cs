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

		[Route("VerifyReservation/GetReservationCode")]
		[HttpPost]
		//[RequireHttps]
		public async Task<IActionResult> GetReservationCode([FromBody] ReservationRequest model)
		{
			//TODO:Validate Model
			try
			{
				string reservationCode = await this.ReservationService.GetReservationCode(model);

				return Content(reservationCode);
			}
			catch(Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
