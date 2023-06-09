using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class EventsNotificationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public EventsNotificationsJob()
        {

        }

        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<EventsNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<EventsNotificationsJob>>();

            logger.LogInformation("Event Notification job triggered..");

            try
            {
                IEventsService eventsService = this.ChildLifeTimeScope.Resolve<IEventsService>();
                await eventsService.NotifyForTodayEvents();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
            finally
            {
                this.ChildLifeTimeScope.Dispose();
            }
        }
    }
}
