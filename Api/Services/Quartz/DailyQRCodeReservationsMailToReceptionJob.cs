using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    public class DailyQRCodeReservationsMailToReceptionJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public DailyQRCodeReservationsMailToReceptionJob()
        {

        }

        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<DailyQRCodeReservationsMailToReceptionJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<DailyQRCodeReservationsMailToReceptionJob>>();

            logger.LogInformation("Daily QRCode Reservations Mail to Reception job triggered..");

            try
            {
                IReservationService reservationService = this.ChildLifeTimeScope.Resolve<IReservationService>();
                await reservationService.SendDailyQRCodeReservationMailToReception();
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
