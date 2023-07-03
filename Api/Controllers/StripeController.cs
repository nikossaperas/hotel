using Api.Interfaces;
using Framework.Models.Stripe;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class StripeController : MultitenantControllerBase
    {
        private IStripeService StripeService { get; set; }
        private ILogger<StripeController> Logger { get; set; }

        public StripeController(IStripeService stripeService, ILogger<StripeController> logger)
        {
            this.StripeService = stripeService;
            this.Logger = logger;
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

        [HttpGet]
        [Route("Checkouts/Stripe3DSecureProcessing/{requestKey}")]
        public IActionResult Stripe3DSecureProcessing(string requestKey)
        {
            string sourceId = Request.Query["source"].ToString() ?? Request.Form["source"].ToString() ?? Request.Cookies["source"].ToString() ?? string.Empty;

            this.Logger.LogInformation("Stripe Stripe3DsecureProcessing,SourceId:" + sourceId + " Requestkey:" + requestKey);

            ViewBag.Message = "Processing...";
            return View("Message");
        }

        [Route("Checkouts/StripePaymentWebhook")]
        public async Task<IActionResult> StripePaymentWebhook([FromBody] StripePaymentModel model)
        {
            await this.StripeService.HandlePaymentWebHookCall(model);

            return Ok();
        }

        [Route("Checkouts/ReturnURLHandler/{requestKey}/{requestType}")]
        [HttpGet]
        public IActionResult ReturnURLHandler(string requestKey, string requestType)
        {
            return View("Loading");
        }
    }
}
