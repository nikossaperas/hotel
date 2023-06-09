using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class PMSReservationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public PMSReservationsJob()
        {

        }

        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<PMSReservationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<PMSReservationsJob>>();

            logger.LogInformation("PMS Reservations job triggered..");

            try
            {
                IReservationService reservationsService = this.ChildLifeTimeScope.Resolve<IReservationService>();
                try
                {
                    await reservationsService.CreatePMSReservations();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, ex.Message);
                }

                try
                {
                    await reservationsService.CompletePMSRoomNumberForCheckedInReservations();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, ex.Message);
                }

                try
                {
                    await reservationsService.SendMailToPMSReservations();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, ex.Message);
                }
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
