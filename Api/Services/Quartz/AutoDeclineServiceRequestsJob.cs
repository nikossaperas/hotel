using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
	[DisallowConcurrentExecution]
	public class AutoDeclineServiceRequestsJob : IJob, IServiceDependentJob
	{
		public ILifetimeScope ChildLifeTimeScope { get; set; }

		public AutoDeclineServiceRequestsJob()
		{

		}

		public async Task Execute(IJobExecutionContext context)
		{
			ILogger<AutoDeclineServiceRequestsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<AutoDeclineServiceRequestsJob>>();

			logger.LogInformation("Auto Decline Service Requests job triggered..");

			try
			{
				IHotelServices imageService = this.ChildLifeTimeScope.Resolve<IHotelServices>();

				await Task.WhenAll(new Task[] { imageService.AutoDeclineBasicServiceRequests(), imageService.AutoDeclineServiceRequests() });
				
				logger.LogInformation("Auto Decline Service Requests job ended..");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, ex.Message);
			}
			finally
			{
				ChildLifeTimeScope.Dispose();
			}
		}

	}
}

