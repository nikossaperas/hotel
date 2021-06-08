using Api.Helpers.Concurrency;
using Api.Interfaces;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Services.Sunbed
{
	public class SunbedService : ISunbedService
	{
		private IThreadSafetyGuard<string, SunbedRequest> ThreadSafetyGuard { get; set; }
		private ILogger<SunbedService> Logger { get; set; }
		private IFirebaseAuthService FirebaseAuthService { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		public SunbedService(IThreadSafetyGuard<string, SunbedRequest> threadSafetyGuard,IFirebaseAuthService firebaseAuthService, IFirebaseRestClientService firebaseRestClientService, ILogger<SunbedService> logger)
		{
			this.ThreadSafetyGuard = threadSafetyGuard;
			this.FirebaseAuthService = firebaseAuthService;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.Logger = logger;
		}

		public async Task<bool> SubmitSunbedRequest(SunbedRequest sundebRequest, string userFirebaseToken)
		{
			bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

			if (!firebaseAuthorized)
				throw new UnauthorizedAccessException();

			bool result = default;

			try
			{
				using IDisposable access = await this.ThreadSafetyGuard.Admit(sundebRequest);
				{
					//Check if for that date there is an existing reservation for that sunbed number/time interval
					string collectionItemUrlPath = Utils.GetFirebaseCollectionItemWithFilterPath<SunbedRequest>(nameof(SunbedRequest.Day),sundebRequest.Day);
					List<SunbedRequest> specificDaySunbedRequests = await this.FirebaseRestClientService.GetCollectionItems<SunbedRequest>(collectionItemUrlPath);
					SunbedRequest existingSunbedRequestForUserInput = specificDaySunbedRequests.FirstOrDefault(request => request.SunbedRequestTimeInterval == sundebRequest.SunbedRequestTimeInterval && request.SunbedNumber == sundebRequest.SunbedNumber);
					if (existingSunbedRequestForUserInput != null)
						result = false;
					
					string jsonString = JsonConvert.SerializeObject(sundebRequest);
					await this.FirebaseRestClientService.CreateCollectionItem<SunbedRequest>(Utils.GetFirebaseCollectionPath<SunbedRequest>(), jsonString);
					result = true;
				}
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			return result;
		}
	}
}
