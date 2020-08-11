using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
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
 			bool submitPaymentResult = await this.StripeService.SubmitPayment(requestKey, requestType, installationId, paymentId);

			return new ContentResult
			{
				Content = submitPaymentResult.ToString()
			};			
		}
	}
}
