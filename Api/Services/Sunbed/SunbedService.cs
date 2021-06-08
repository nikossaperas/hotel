using Api.Helpers.Concurrency;
using Api.Interfaces;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;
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
					//string collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<SunbedRequest>(requestKey);
					//https://firebase.google.com/docs/database/rest/retrieve-data
					//https://firebase.google.com/docs/reference/rest/database
					//await this.FirebaseRestClientService.GetCollectionItem<SunbedRequest>(collectionItemUrlPath);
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
