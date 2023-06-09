using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class DidYouKnowNotificationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public DidYouKnowNotificationsJob()
        {

        }
        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<WelcomeNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<WelcomeNotificationsJob>>();

            logger.LogInformation("DidYouKnow Notification Notification job triggered..");

            try
            {
                IDidYouKnowNotificationService didYouKnowNotificationService = this.ChildLifeTimeScope.Resolve<IDidYouKnowNotificationService>();
                await didYouKnowNotificationService.SendDidYouKnowNotificationToCustomers();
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
