using Api.Helpers.Concurrency;
using Api.Interfaces;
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
		public SunbedService(IThreadSafetyGuard<string, SunbedRequest> threadSafetyGuard,IFirebaseAuthService firebaseAuthService, ILogger<SunbedService> logger)
		{
			this.ThreadSafetyGuard = threadSafetyGuard;
			this.FirebaseAuthService = firebaseAuthService;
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
