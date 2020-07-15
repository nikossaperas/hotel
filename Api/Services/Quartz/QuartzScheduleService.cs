using System;
using System.Globalization;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Helpers;
using Api.Services.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Quartz;
using Quartz.Impl;
using Quartz.Simpl;

namespace Api.Services.Quartz
{
	public interface IQuartzScheduleService
	{
		Task Init();
		void Shutdown();
		Task AddEventsNotificationsScheduleToQuartz();
	}

	public class QuartzScheduleService : IQuartzScheduleService
	{
		private IScheduler Scheduler { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IOptionsMonitor<ApiConfiguration> ApiConfigurationMonitor { get; set; }

		public QuartzScheduleService()
		{
			using (var scope = AppDependencyResolver.Current.GetScope())
			{
				this.ApiConfiguration = (scope.ServiceProvider.GetService<IOptionsSnapshot<ApiConfiguration>>()).Value;
				this.ApiConfigurationMonitor = scope.ServiceProvider.GetService<IOptionsMonitor<ApiConfiguration>>();
				this.ApiConfigurationMonitor.OnChange(ConfigurationChanged);
			}
		}

		private void ConfigurationChanged(ApiConfiguration apiConfiguration)
		{
			this.ApiConfiguration = apiConfiguration;
			Task.Run(async () =>
			{
				await AddEventsNotificationsScheduleToQuartz();
			});
		}

		public async Task AddEventsNotificationsScheduleToQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}

			int hour = this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Minutes;
			DateTime startDateTime = DateTime.Now.Date.Add(new TimeSpan(hour, minutes, 0));

			IJobDetail gamesCacheAutoRefreshJob = JobBuilder.Create<EventsNotificationsJob>()
				.WithIdentity(ScheduleConstants.EventsNotificationsJobName + "_" + ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm"))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			SimpleScheduleBuilder everyDaySchedule = SimpleScheduleBuilder.Create()
				.WithIntervalInHours(24)
				.RepeatForever()
				.WithMisfireHandlingInstructionFireNow();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName)
				.StartAt(startDateTime)
				.WithSchedule(everyDaySchedule)
				.Build();

			await Scheduler.ScheduleJob(gamesCacheAutoRefreshJob, jobTrigger);

			await Task.CompletedTask;
		}

		public async Task Init()
		{
			ISchedulerFactory schedulerFactory = new StdSchedulerFactory();
			Scheduler = await schedulerFactory.GetScheduler();
			Scheduler.JobFactory = new SimpleJobFactory();
			await Scheduler.Start();
		}

		public void Shutdown()
		{
			Scheduler?.Shutdown();
		}

		public class EventsNotificationsJob : IJob
		{
			public EventsNotificationsJob()
			{

			}

			public Task Execute(IJobExecutionContext context)
			{
				DateTime startDateTime = DateTime.ParseExact(context.JobDetail.JobDataMap["StartTime"].ToString(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
				DateTime currentDateTime = DateTime.Now;

				var startDateTimeNoSeconds = new DateTime(startDateTime.Year, startDateTime.Month, startDateTime.Day, startDateTime.Hour, startDateTime.Minute, 0);
				var currentDateTimeNoSeconds = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day, currentDateTime.Hour, currentDateTime.Minute, 0);

				var result = DateTime.Compare(startDateTimeNoSeconds, currentDateTimeNoSeconds);

				//Fired in the past
				if (result < 0)
					return Task.CompletedTask;

				Task.Run(async () =>
				{
					using (var scope = AppDependencyResolver.Current.GetScope())
					{
						IEventsService eventsService = scope.ServiceProvider.GetService<IEventsService>();
						await eventsService.NotifyForTodayEvents();
					}
				});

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
