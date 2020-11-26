using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Quartz;


namespace Api.Services.Quartz
{
	
	[DisallowConcurrentExecution]
	public class BasicServicesRequestsCleanUpJob : IJob, IServiceDependentJob
	{
		public ILifetimeScope ChildLifeTimeScope { get; set; }

		public BasicServicesRequestsCleanUpJob()
		{

		}

		public async Task Execute(IJobExecutionContext context)
		{
			ILogger<BasicServicesRequestsCleanUpJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<BasicServicesRequestsCleanUpJob>>();

			try
			{
				IFirebaseRestClientService firebaseClientService = this.ChildLifeTimeScope.Resolve<IFirebaseRestClientService>();
					
				List<Task> tasks = new List<Task>
				{
					firebaseClientService.ClearBasicServiceRequests<DoNotDisturbRequest>(),
					firebaseClientService.ClearBasicServiceRequests<AmenitiesRequest>(),
					firebaseClientService.ClearBasicServiceRequests<EarlyCheckInRequest>(),
					firebaseClientService.ClearBasicServiceRequests<LateCheckOutRequest>(),
					firebaseClientService.ClearBasicServiceRequests<MealRequest>(),
				};

				await Task.WhenAll(tasks);
			}
			catch (Exception ex)
			{
				logger.LogError(ex, ex.Message);
			}
			finally
			{
				this.ChildLifeTimeScope.Dispose();
			}
		}
	}

}
