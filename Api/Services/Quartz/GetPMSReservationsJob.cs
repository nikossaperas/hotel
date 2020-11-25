using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
	[DisallowConcurrentExecution]
	public class GetPMSReservationsJob: IJob, IServiceDependentJob
	{
		public ILifetimeScope ChildLifeTimeScope { get; set; }

		public GetPMSReservationsJob()
		{

		}

		public async Task Execute(IJobExecutionContext context)
		{
			ILogger<GetPMSReservationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<GetPMSReservationsJob>>();

			logger.LogInformation("Get PMS Reservations job triggered..");

			try
			{
				IReservationService reservationsService = this.ChildLifeTimeScope.Resolve<IReservationService>();
				await reservationsService.CreatePMSReservations();
			}
			catch (Exception ex)
			{
				logger.LogError(ex,ex.Message);
			}
			finally
			{
				ChildLifeTimeScope.Dispose();
			}
		}
	}
}
