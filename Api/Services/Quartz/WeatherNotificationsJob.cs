using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac;
using Microsoft.Extensions.Logging;
using Quartz;


namespace Api.Services.Quartz
{
    [DisallowConcurrentExecution]
    public class WeatherNotificationsJob : IJob, IServiceDependentJob
    {
        public ILifetimeScope ChildLifeTimeScope { get; set; }

        public WeatherNotificationsJob()
        {

        }

        public async Task Execute(IJobExecutionContext context)
        {
            ILogger<WeatherNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<WeatherNotificationsJob>>();

            logger.LogInformation("Weather Notification job triggered..");

            try
            {
                IWeatherService weatherService = this.ChildLifeTimeScope.Resolve<IWeatherService>();
                await weatherService.NotifyForTodaysWeather();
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
