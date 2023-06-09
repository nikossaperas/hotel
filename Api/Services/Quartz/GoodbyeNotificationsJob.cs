using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class GoodbyeNotificationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public GoodbyeNotificationsJob()
        {

        }

        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<GoodbyeNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<GoodbyeNotificationsJob>>();

            logger.LogInformation("Goodbye Notification job triggered..");

            try
            {
                IGoodbyeNotificationService goodbyeNotificationService = this.ChildLifeTimeScope.Resolve<IGoodbyeNotificationService>();
                await goodbyeNotificationService.SendGoodbyeNotificationToLeavingCustomers();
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
