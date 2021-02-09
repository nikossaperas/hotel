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
				//DateTime greeceLocalDateTime = Utils.GetGreeceLocalDateTime();

				//DateTime greeceLocalDateTimeNoSecs = new DateTime(greeceLocalDateTime.Year, greeceLocalDateTime.Month, greeceLocalDateTime.Day, greeceLocalDateTime.Hour, greeceLocalDateTime.Minute, 0, 0);

				//DateTime originalStartDateTime = DateTime.ParseExact(context.JobDetail.JobDataMap["StartTime"].ToString(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

				//DateTime scheduledRunDateTime = greeceLocalDateTimeNoSecs.Date.AddHours(originalStartDateTime.Hour).AddMinutes(originalStartDateTime.Minute);
					
				//logger.LogInformation("Weather Notification job: after date comparison..");

				//if (scheduledRunDateTime == greeceLocalDateTimeNoSecs)
				//{
				//	//Normal Run
				//	logger.LogInformation("Weather Notification job: Normal Run..");
				//}
				////Fired for past date
				//else if (scheduledRunDateTime < greeceLocalDateTimeNoSecs)
				//{
				//	logger.LogInformation(" Weather Notification job: fired for past date..");
				//	return;
				//}
				//logger.LogInformation("Weather Notification job: NotifyForTodaysWeather");

				IWeatherService weatherService = this.ChildLifeTimeScope.Resolve<IWeatherService>();
				await weatherService.NotifyForTodaysWeather();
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
