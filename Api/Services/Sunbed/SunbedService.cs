using Api.Configuration;
using Api.Helpers.Concurrency;
using Api.Interfaces;
using System.Data.SqlClient;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using static Framework.Common.Enums;

namespace Api.Services.Sunbed
{
	public class SunbedService : ISunbedService
	{
		private IThreadSafetyGuard<string, SunbedRequest> ThreadSafetyGuard { get; set; }
		private ILogger<SunbedService> Logger { get; set; }
		private IFirebaseAuthService FirebaseAuthService { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		public SunbedService(IOptionsSnapshot<ApiConfiguration> apiConfiguration, IThreadSafetyGuard<string, SunbedRequest> threadSafetyGuard, IFirebaseAuthService firebaseAuthService, IFirebaseRestClientService firebaseRestClientService, ILogger<SunbedService> logger)
		{
			this.ThreadSafetyGuard = threadSafetyGuard;
			this.FirebaseAuthService = firebaseAuthService;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.ApiConfiguration = apiConfiguration.Value;
			this.Logger = logger;
		}

		public async Task<SunbedsConfiguration> GetSunbedsConfiguration()
		{

			try
			{
				List<SunbedConfiguration> sunbeds;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();
					string sqlStatement = @"Select * from SunbedsConfiguration;";
					sunbeds = connection.QueryAsync<SunbedConfiguration>(sqlStatement).Result.ToList();
				}

				return new SunbedsConfiguration
				{
					Sunbeds = sunbeds,
					SunbedRequestTimeIntervals = Enum.GetValues(typeof(SunbedRequestTimeInterval)).Cast<SunbedRequestTimeInterval>().ToDictionary(t => (int)t, t => t.ToString())
				};
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task SetSunbedConfiguration(SunbedConfiguration sunbedConfiguration)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.ExecuteAsync("Update SunbedsConfiguration " +
							"SET IsReservable = @IsReservable" +
							" WHERE Number = @Number",
							new
							{
								@IsReservable = sunbedConfiguration.IsReservable,
								@Number = sunbedConfiguration.Number
							});
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task<SubmitSunbedRequestResult> SubmitSunbedRequest(SunbedRequest sundebRequest, string userFirebaseToken)
		{
			bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

			if (!firebaseAuthorized)
				throw new UnauthorizedAccessException();

			SubmitSunbedRequestResult result = new SubmitSunbedRequestResult();

			try
			{
				//TODO:Check that there are no more of MaxSunbedReservation Requests already 

				using IDisposable access = await this.ThreadSafetyGuard.Admit(sundebRequest);
				{
					//Check if for that date there is an existing reservation for that sunbed number/time interval
					string collectionItemUrlPath = Utils.GetFirebaseCollectionItemWithFilterPath<SunbedRequest>(nameof(SunbedRequest.Day), sundebRequest.Day);
					List<SunbedRequest> specificDaySunbedRequests = await this.FirebaseRestClientService.GetCollectionItems<SunbedRequest>(collectionItemUrlPath);
					SunbedRequest existingSunbedRequestForUserInput = specificDaySunbedRequests.FirstOrDefault(request => request.TimeInterval == sundebRequest.TimeInterval && request.SunbedNumber == sundebRequest.SunbedNumber);
					if (existingSunbedRequestForUserInput != null)
						result.Success = false;

					string jsonString = JsonConvert.SerializeObject(sundebRequest);
					await this.FirebaseRestClientService.CreateCollectionItem<SunbedRequest>(Utils.GetFirebaseCollectionPath<SunbedRequest>(), jsonString);
					result.Success = true;
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			return new SubmitSunbedRequestResult { Success = true };
		}
	}
}
