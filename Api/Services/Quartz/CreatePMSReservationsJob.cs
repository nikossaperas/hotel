using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
	[DisallowConcurrentExecution]
	public class CreatePMSReservationsJob: IJob, IServiceDependentJob
	{
		public ILifetimeScope ChildLifeTimeScope { get; set; }

		public CreatePMSReservationsJob()
		{

		}

		public async Task Execute(IJobExecutionContext context)
		{
			ILogger<CreatePMSReservationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<CreatePMSReservationsJob>>();

			logger.LogInformation("Create PMS Reservations job triggered..");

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
