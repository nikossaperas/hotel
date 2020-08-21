using System;
using Api.Interfaces;
using Framework.Helpers;
using Framework.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Models;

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

		public async Task<bool> SubmitPayment(string requestKey, string requestType, string installationId, string paymentId,string userFirebaseToken)
		{
			bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);
			
			if (!firebaseAuthorized)
				throw new UnauthorizedAccessException();

			string collectionItemUrlPath;

			switch (requestType)
			{
				case nameof(MealRequest):
				{
					collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<MealRequest>(requestKey);
					break;
				}
				case nameof(TransferRequest):
				{
					collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<TransferRequest>(requestKey);
						break;
				}
				default:
					throw new InvalidOperationException();
			}

			//TODO:Use the FirebaseRestClient Service below!
		    
			string operationResult = await this.HttpRequestService.GetAsync(collectionItemUrlPath, userFirebaseToken);

			Dictionary<string, IRequestModel> entriesDictionary = operationResult != null ? JsonConvert.DeserializeObject<Dictionary<string, IRequestModel>>(operationResult) : null;

			if (entriesDictionary == null || entriesDictionary.Count == 0)
			{
				this.Logger.LogInformation($"{nameof(SubmitPayment)} for {requestKey} had no requests");
				return false;				
			}

			//TODO:Move on from here!

			return true;
		}
	}
}
