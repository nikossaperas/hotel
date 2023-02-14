using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class SwimmingPoolInfoNotificationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public SwimmingPoolInfoNotificationsJob()
        {

        }
        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<SwimmingPoolInfoNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<SwimmingPoolInfoNotificationsJob>>();

            logger.LogInformation("Swimming Pool Info Notification job triggered..");

            try
            {
                ISwimmingPoolInfoNotificationService swimmingPoolInfoNotificationService = this.ChildLifeTimeScope.Resolve<ISwimmingPoolInfoNotificationService>();
                await swimmingPoolInfoNotificationService.SendSwimmingPoolInfoNotificationToCustomers();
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
