using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
	public class BookController : ControllerBase
	{
		private IBookService BookService { get; set; }

		public BookController(IBookService bookService)
		{
			this.BookService = bookService;
		}

		[HttpPost]
		[Route("Book/SubmitForAvailiability")]
		public async Task<IActionResult> RequestAvailiability(AvailiabilityRequest model)
		{
			try
			{
				await this.BookService.RequestAvailiability(model);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}


		[HttpPost]
		[Route("Book/SubmitForReservationRequest")]
		public async Task<IActionResult> RequestReservation(ReservationRequest model)
		{
			try
			{
				await this.BookService.RequestReservation(model);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
