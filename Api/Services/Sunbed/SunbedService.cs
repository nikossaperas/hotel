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
using Framework.Common;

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
					MaxSunbedReservationsPerDay = 3,
					Sunbeds = sunbeds,
					SunbedRequestTimeIntervals = Enum.GetValues(typeof(Enums.SunbedRequestTimeInterval)).Cast<Enums.SunbedRequestTimeInterval>().ToDictionary(t => (int)t, t => t.ToString())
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

		public async Task<SubmitSunbedRequestResult> SubmitSunbedRequests(SunbedRequest[] sundebRequests, string userFirebaseToken)
		{
			bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

			if (!firebaseAuthorized)
				throw new UnauthorizedAccessException();

			SubmitSunbedRequestResult result = new SubmitSunbedRequestResult();

			try
			{
				//Locking on the day
				using IDisposable access = await this.ThreadSafetyGuard.Admit(sundebRequests.FirstOrDefault());
				{
					string collectionItemUrlPath = Utils.GetFirebaseCollectionItemWithFilterPath<SunbedRequest>(nameof(SunbedRequest.Day), sundebRequests.FirstOrDefault().Day);

					List<SunbedRequest> specificDaySunbedRequests = await this.FirebaseRestClientService.GetCollectionItems<SunbedRequest>(collectionItemUrlPath);
					List<SunbedRequest> existingSunbedRequestsByUser = specificDaySunbedRequests.Where(r => r.RoomNumber == sundebRequests.FirstOrDefault().RoomNumber).ToList();

					if (existingSunbedRequestsByUser.Count > Constants.MaxSunbedReservationsPerDay)
					{
						result.Success = false;
						result.Message = $"Maximum sunbed reservations per day is {Constants.MaxSunbedReservationsPerDay}.";
						return result;
					}
					else
					{
						//Check if for that date there is an existing reservation for that sunbed number/time interval
						foreach (var sundebRequest in sundebRequests)
						{
							SunbedRequest existingSunbedRequestForUserInput = specificDaySunbedRequests.FirstOrDefault(request => request.TimeInterval == sundebRequest.TimeInterval && request.SunbedNumber == sundebRequest.SunbedNumber);
							if (existingSunbedRequestForUserInput != null)
							{
								result.Success = false;
								result.Message = $"Reservation already exists for Sunbed {existingSunbedRequestForUserInput.SunbedNumber}";
								break;
							}
						}

						if (!string.IsNullOrEmpty(result.Message))
						{
							return result;
						}
						else
						{
							foreach (var sundebRequest in sundebRequests)
							{
								string jsonString = JsonConvert.SerializeObject(sundebRequest);
								await this.FirebaseRestClientService.CreateCollectionItem<SunbedRequest>(Utils.GetFirebaseCollectionPath<SunbedRequest>(), jsonString);								
							}
							result.Success = true;
						}
					}
				}

			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}

			return result;
		}
	}
}
