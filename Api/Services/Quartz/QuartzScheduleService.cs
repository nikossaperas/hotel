using System;
using System.Globalization;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Helpers;
using Api.Interfaces;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;
using Quartz.Impl;
using Quartz.Simpl;

namespace Api.Services.Quartz
{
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
				if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Enabled)
					await AddEventsNotificationsScheduleToQuartz();

				if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Enabled)
					await AddWeatherNotificationsScheduleToQuartz();

				await AddBasicServicesCleanUpScheduleToQuartz();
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

			var greeceStartDateTime = Utils.GetGreeceLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			var startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail eventsNotificationsJob = JobBuilder.Create<EventsNotificationsJob>()
				.WithIdentity(ScheduleConstants.EventsNotificationsJobName + "_" + ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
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

			await Scheduler.ScheduleJob(eventsNotificationsJob, jobTrigger);

			await Task.CompletedTask;
		}

		public async Task AddWeatherNotificationsScheduleToQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.WeatherNotificationsTriggerId, ScheduleConstants.WeatherNotificationsGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}

			int hour = this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Minutes;

			var greeceStartDateTime = Utils.GetGreeceLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			var startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail weatherNotificationsJob = JobBuilder.Create<WeatherNotificationsJob>()
				.WithIdentity(ScheduleConstants.WeatherNotificationsJobName + "_" + ScheduleConstants.WeatherNotificationsTriggerId, ScheduleConstants.WeatherNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			SimpleScheduleBuilder everyDaySchedule = SimpleScheduleBuilder.Create()
				.WithIntervalInHours(24)
				.RepeatForever()
				.WithMisfireHandlingInstructionFireNow();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.WeatherNotificationsTriggerId, ScheduleConstants.WeatherNotificationsGroupName)
				.StartAt(startDateTime)
				.WithSchedule(everyDaySchedule)
				.Build();

			await Scheduler.ScheduleJob(weatherNotificationsJob, jobTrigger);

			await Task.CompletedTask;
		}

		public async Task AddBasicServicesCleanUpScheduleToQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.BasicServiceRequestsCleanUpTriggerId, ScheduleConstants.BasicServiceRequestsCleanUpGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}

			int hour = 23;
			int minutes = 59;
			int seconds = 59;

			var greeceStartDateTime = Utils.GetGreeceLocalDateTime().Date.AddHours(hour).AddMinutes(minutes).AddSeconds(seconds);
			var startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail weatherNotificationsJob = JobBuilder.Create<BasicServicesRequestsCleanUpJob>()
				.WithIdentity(ScheduleConstants.BasicServiceRequestsCleanUpJobName + "_" + ScheduleConstants.BasicServiceRequestsCleanUpTriggerId, ScheduleConstants.BasicServiceRequestsCleanUpGroupName)
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			SimpleScheduleBuilder everyDaySchedule = SimpleScheduleBuilder.Create()
				.WithIntervalInHours(24)
				.RepeatForever()
				.WithMisfireHandlingInstructionFireNow();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.BasicServiceRequestsCleanUpTriggerId, ScheduleConstants.BasicServiceRequestsCleanUpGroupName)
				.StartAt(startDateTime)
				.WithSchedule(everyDaySchedule)
				.Build();

			await Scheduler.ScheduleJob(weatherNotificationsJob, jobTrigger);

			await Task.CompletedTask;
		}

		public async Task Start()
		{
			ISchedulerFactory schedulerFactory = new StdSchedulerFactory();
			Scheduler = await schedulerFactory.GetScheduler();
			Scheduler.JobFactory = new SimpleJobFactory();
			await Scheduler.Start();

			if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Enabled)
				await AddEventsNotificationsScheduleToQuartz();

			if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Enabled)
				await AddWeatherNotificationsScheduleToQuartz();

			await AddBasicServicesCleanUpScheduleToQuartz();
		}

		public void Shutdown()
		{
			Scheduler?.Shutdown();
		}

		[DisallowConcurrentExecution]
		public class EventsNotificationsJob : IJob
		{
			public EventsNotificationsJob()
			{

			}

			public Task Execute(IJobExecutionContext context)
			{

				DateTime greeceLocalDateTime = Utils.GetGreeceLocalDateTime();

				DateTime greeceLocalDateTimeNoSecs = new DateTime(greeceLocalDateTime.Year, greeceLocalDateTime.Month, greeceLocalDateTime.Day, greeceLocalDateTime.Hour, greeceLocalDateTime.Minute, 0, 0);

				DateTime originalStartDateTime = DateTime.ParseExact(context.JobDetail.JobDataMap["StartTime"].ToString(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

				DateTime scheduledRunDateTime = greeceLocalDateTimeNoSecs.Date.AddHours(originalStartDateTime.Hour).AddMinutes(originalStartDateTime.Minute);


				if (scheduledRunDateTime == greeceLocalDateTimeNoSecs)
				{
					//Normal Run
				}
				//Fired for past date
				else if (scheduledRunDateTime < greeceLocalDateTimeNoSecs)
				{
					return Task.CompletedTask;
				}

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

		[DisallowConcurrentExecution]
		public class WeatherNotificationsJob : IJob
		{
			public WeatherNotificationsJob()
			{

			}

			public Task Execute(IJobExecutionContext context)
			{
				DateTime greeceLocalDateTime = Utils.GetGreeceLocalDateTime();

				DateTime greeceLocalDateTimeNoSecs = new DateTime(greeceLocalDateTime.Year, greeceLocalDateTime.Month, greeceLocalDateTime.Day, greeceLocalDateTime.Hour, greeceLocalDateTime.Minute, 0, 0);

				DateTime originalStartDateTime = DateTime.ParseExact(context.JobDetail.JobDataMap["StartTime"].ToString(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

				DateTime scheduledRunDateTime = greeceLocalDateTimeNoSecs.Date.AddHours(originalStartDateTime.Hour).AddMinutes(originalStartDateTime.Minute);


				if (scheduledRunDateTime == greeceLocalDateTimeNoSecs)
				{
					//Normal Run
				}
				//Fired for past date
				else if (scheduledRunDateTime < greeceLocalDateTimeNoSecs)
				{
					return Task.CompletedTask;
				}

				Task.Run(async () =>
				{
					using (var scope = AppDependencyResolver.Current.GetScope())
					{
						ILogger<WeatherNotificationsJob> logger = scope.ServiceProvider.GetService<ILogger<WeatherNotificationsJob>>();

						logger.LogInformation("Weather Notification job triggered..");

						IWeatherService eventsService = scope.ServiceProvider.GetService<IWeatherService>();
						await eventsService.NotifyForTodaysWeather();
					}
				});

				return Task.CompletedTask;
			}
		}

		[DisallowConcurrentExecution]
		public class BasicServicesRequestsCleanUpJob : IJob
		{
			public BasicServicesRequestsCleanUpJob()
			{

			}

			public Task Execute(IJobExecutionContext context)
			{
				Task.Run(async () =>
				{
					using (var scope = AppDependencyResolver.Current.GetScope())
					{
						IFirebaseRestClientService firebaseClientService = scope.ServiceProvider.GetService<IFirebaseRestClientService>();
						//TODO: add the rest
						await firebaseClientService.ClearBasicServiceRequests<DoNotDisturbRequest>();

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

			public const string WeatherNotificationsTriggerId = "WeatherNotificationsTriggerId";
			public const string WeatherNotificationsGroupName = "WeatherNotificationsGroupName";
			public const string WeatherNotificationsJobName = "WeatherNotificationsJobName";

			public const string BasicServiceRequestsCleanUpTriggerId = "BasicServiceRequestsCleanUpTriggerId";
			public const string BasicServiceRequestsCleanUpGroupName = "BasicServiceRequestsCleanUpGroupName";
			public const string BasicServiceRequestsCleanUpJobName = "BasicServiceRequestsCleanUpJobName";
		}
	}
}
