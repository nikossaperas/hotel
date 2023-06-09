using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class WelcomeNotificationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public WelcomeNotificationsJob()
        {

        }
        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<WelcomeNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<WelcomeNotificationsJob>>();

            logger.LogInformation("Welcome Notification job triggered..");

            try
            {
                IWelcomeNotificationService welcomeNotificationService = this.ChildLifeTimeScope.Resolve<IWelcomeNotificationService>();
                await welcomeNotificationService.SendWelcomeNotificationToNewCustomers();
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
