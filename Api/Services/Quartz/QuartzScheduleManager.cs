using System;
using System.Threading.Tasks;
using Quartz;
using Quartz.Impl;
using Quartz.Simpl;

namespace Api.Services.Quartz
{
	public interface IQuartzScheduleManager
	{
		Task Init();
		void Shutdown();
		Task AddEventsNotificationsScheduleToQuartz();
	}

	public class QuartzScheduleManager : IQuartzScheduleManager
	{
		private IScheduler _scheduler;

		public QuartzScheduleManager()
		{

		}

		public async Task AddEventsNotificationsScheduleToQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName);

			if (await _scheduler.CheckExists(jobTriggerKey))
			{
				await _scheduler.UnscheduleJob(jobTriggerKey);
			}

			IJobDetail gamesCacheAutoRefreshJob = JobBuilder.Create<EventsNotificationsJob>()
				.WithIdentity(ScheduleConstants.EventsNotificationsJobName + "_" + ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName)
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			SimpleScheduleBuilder everyDaySchedule = SimpleScheduleBuilder.Create()
				.WithIntervalInHours(24)
				.RepeatForever()
				.WithMisfireHandlingInstructionFireNow();
			
			DateTime startDateTime = DateTime.Now.Date.Add(new TimeSpan(16,10,0));

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName)
				.StartAt(startDateTime)
				.WithSchedule(everyDaySchedule)
				.Build();

			await _scheduler.ScheduleJob(gamesCacheAutoRefreshJob, jobTrigger);

			await Task.CompletedTask;
		}

		public async Task Init()
		{
			ISchedulerFactory schedulerFactory = new StdSchedulerFactory();
			_scheduler = await schedulerFactory.GetScheduler();
			_scheduler.JobFactory = new SimpleJobFactory();
			await _scheduler.Start();
		}

		public void Shutdown()
		{
			_scheduler?.Shutdown();
		}

		public class EventsNotificationsJob : IJob
		{
			public EventsNotificationsJob()
			{

			}

			public Task Execute(IJobExecutionContext context)
			{
				//TODO!
				//Use the AzureHubServiceClient Service to Send notifications for all events!
				return Task.CompletedTask;
			}
		}

		private static class ScheduleConstants
		{
			public const string EventsNotificationsTriggerId = "EventsNotificationsTriggerId";
			public const string EventsNotificationsGroupName = "EventsNotificationsGroupName";
			public const string EventsNotificationsJobName = "EventsNotificationsJobName";
		}
	}
}
