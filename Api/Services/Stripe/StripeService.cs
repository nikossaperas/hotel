using Api.Interfaces;
using Framework.Helpers;
using Framework.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Threading.Tasks;

namespace Api.Services.Stripe
{
	public class StripeService : IStripeService
	{
		private IFirebaseAuthService FirebaseAuthService { get; set; }
		private IHttpRequestService HttpRequestService { get; set; }
		private ILogger<StripeService> Logger { get; set; }

		public StripeService(IFirebaseAuthService firebaseAuthService, IHttpRequestService httpRequestService,ILogger<StripeService> logger)
		{
			this.FirebaseAuthService = firebaseAuthService;
			this.HttpRequestService = httpRequestService;
			this.Logger = logger;
		}

		public async Task<bool> SubmitPayment(string requestKey, string requestType, string installationId, string paymentId,string userfirebasetoken)
		{
			bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userfirebasetoken);
			
			if (!firebaseAuthorized)
				throw new AuthenticationException();

			string url = Utils.GetFirebaseCollectionItemPathWithAuthToken(requestType,requestKey,userfirebasetoken);

			string operationResult = await this.HttpRequestService.GetAsync(url);

			Dictionary<string, IRequestModel> entriesDictionary = operationResult != null ? JsonConvert.DeserializeObject<Dictionary<string, IRequestModel>>(operationResult) : null;

			if (entriesDictionary == null || entriesDictionary?.Count == 0)
			{
				this.Logger.LogInformation($"{nameof(SubmitPayment)} for {requestKey} had no requests");
				return false;				
			}

			//TODO:Move on from here!

			return true;
		}
	}
}
