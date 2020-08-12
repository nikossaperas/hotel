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
				Microsoft.Extensions.Primitives.StringValues userfirebasetoken = Request.Headers["FirebaseUserToken"];

				bool submitPaymentResult = await this.StripeService.SubmitPayment(requestKey, requestType, installationId, paymentId, userfirebasetoken);

				return new ContentResult
				{
					Content = submitPaymentResult.ToString()
				};
			}
			catch(Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}		
		}
	}
}
