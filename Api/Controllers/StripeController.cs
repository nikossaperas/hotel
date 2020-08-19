using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
	public class StripeController : ControllerBase
	{
		private IStripeService StripeService { get; set; }

		public StripeController(IStripeService stripeService)
		{
			this.StripeService = stripeService;
		}

		[Route("Checkouts/SubmitPayment/{requestKey}/{requestType}/{installationId}/{paymentId}")]
		[HttpGet]
		//[RequireHttps]
		public async Task<IActionResult> SubmitPayment(string requestKey, string requestType, string installationId, string paymentId)
		{
			try
			{
				bool result = await this.StripeService.SubmitPayment(requestKey, requestType, installationId, paymentId, Request.Headers["FirebaseUserToken"]);
				return result ? (IActionResult)Ok() : Problem();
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
	}
}
