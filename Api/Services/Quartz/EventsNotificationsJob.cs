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
				//DateTime greeceLocalDateTime = Utils.GetGreeceLocalDateTime();

				//DateTime greeceLocalDateTimeNoSecs = new DateTime(greeceLocalDateTime.Year, greeceLocalDateTime.Month, greeceLocalDateTime.Day, greeceLocalDateTime.Hour, greeceLocalDateTime.Minute, 0, 0);

				//DateTime originalStartDateTime = DateTime.ParseExact(context.JobDetail.JobDataMap["StartTime"].ToString(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

				//DateTime scheduledRunDateTime = greeceLocalDateTimeNoSecs.Date.AddHours(originalStartDateTime.Hour).AddMinutes(originalStartDateTime.Minute);


				//if (scheduledRunDateTime == greeceLocalDateTimeNoSecs)
				//{
				//	//Normal Run
				//}
				////Fired for past date
				//else if (scheduledRunDateTime < greeceLocalDateTimeNoSecs)
				//{
				//	return;
				//}

				logger.LogInformation("Event Notification job: NotifyForTodayEvents");

				IEventsService eventsService = this.ChildLifeTimeScope.Resolve<IEventsService>();
				await eventsService.NotifyForTodayEvents();
			}
			catch (Exception ex)
			{
				logger.LogError(ex,ex.Message);
			}
			finally
			{
				this.ChildLifeTimeScope.Dispose();
			}
		}
	}
}
