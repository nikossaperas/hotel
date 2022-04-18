using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class PartnerNotificationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public PartnerNotificationsJob()
        {

        }

        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<PartnerNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<PartnerNotificationsJob>>();

            logger.LogInformation("Partner Notifications job triggered..");

            try
            {
                IPartnersService partnerService = this.ChildLifeTimeScope.Resolve<IPartnersService>();

                await partnerService.ProcessStoredPartnerNotifications();               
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
