using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Autofac;
using Framework.Helpers;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;
using Quartz.Impl;
using Quartz.Simpl;
using Quartz.Spi;

namespace Api.Services.Quartz
{
	public class QuartzScheduleService : IQuartzScheduleService
	{
		private IScheduler Scheduler { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IOptionsMonitor<ApiConfiguration> ApiConfigurationMonitor { get; set; }
		private ICustomJobFactory Factory { get; set; }
		private ILogger<QuartzScheduleService> Logger { get; set; }
		private object UpdateLocker { get; set; }
		public QuartzScheduleService(ILogger<QuartzScheduleService> logger,IOptionsSnapshot<ApiConfiguration> apiConfiguration, IOptionsMonitor<ApiConfiguration> optionsMonitor,ICustomJobFactory factory)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.ApiConfigurationMonitor = optionsMonitor;
			this.Logger = logger;
			this.ApiConfigurationMonitor.OnChange(ConfigurationChanged);
			this.Factory = factory;
			this.UpdateLocker = new object();
		}

		private void ConfigurationChanged(ApiConfiguration apiConfiguration)
		{
			lock (this.UpdateLocker)
			{
				this.ApiConfiguration = apiConfiguration;
				Task.Run(async () =>
				{
					//Events Notifications
					if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Enabled)
					{
						await AddEventsNotificationsScheduleToQuartz();
					}
					else
					{
						await RemoveEventsNotificationsScheduleFromQuartz();
					}

					//Weather Notifications
					if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Enabled)
					{
						await AddWeatherNotificationsScheduleToQuartz();
					}
					else
					{
						await RemoveWeatherNotificationsScheduleFromQuartz();
					}

					//await AddBasicServicesCleanUpScheduleToQuartz();
				});
			}
		}

		public async Task RemoveEventsNotificationsScheduleFromQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}
		}


		public async Task RemoveWeatherNotificationsScheduleFromQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.WeatherNotificationsTriggerId, ScheduleConstants.WeatherNotificationsGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}
		}

		public async Task AddEventsNotificationsScheduleToQuartz()
		{
			await RemoveEventsNotificationsScheduleFromQuartz();

			int hour = this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Minutes;

			DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail eventsNotificationsJob = JobBuilder.Create<EventsNotificationsJob>()
				.WithIdentity(ScheduleConstants.EventsNotificationsJobName + "_" + ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.EventsNotificationsTriggerId, ScheduleConstants.EventsNotificationsGroupName)
				.StartAt(startDateTime)
				.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
				.Build();

			await Scheduler.ScheduleJob(eventsNotificationsJob, jobTrigger);

			await Task.CompletedTask;
		}

		public async Task AddWeatherNotificationsScheduleToQuartz()
		{
			await RemoveWeatherNotificationsScheduleFromQuartz();

			int hour = this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Minutes;

			DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail weatherNotificationsJob = JobBuilder.Create<WeatherNotificationsJob>()
				.WithIdentity(ScheduleConstants.WeatherNotificationsJobName + "_" + ScheduleConstants.WeatherNotificationsTriggerId, ScheduleConstants.WeatherNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.WeatherNotificationsTriggerId, ScheduleConstants.WeatherNotificationsGroupName)
			    .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))				
				.Build();

			await Scheduler.ScheduleJob(weatherNotificationsJob, jobTrigger);

			this.Logger.LogInformation("Added Weather Job to quartz..");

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

			DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes).AddSeconds(seconds);
			DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail BasicServicesCleanUpJob = JobBuilder.Create<BasicServicesRequestsCleanUpJob>()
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

			await Scheduler.ScheduleJob(BasicServicesCleanUpJob, jobTrigger);

			await Task.CompletedTask;
		}

		public async Task Start()
		{
			Scheduler = await StdSchedulerFactory.GetDefaultScheduler();
			Scheduler.JobFactory = (IJobFactory)this.Factory;

			if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Enabled)
				await AddEventsNotificationsScheduleToQuartz();

			if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Enabled)
				await AddWeatherNotificationsScheduleToQuartz();

			//await AddBasicServicesCleanUpScheduleToQuartz();

			await Scheduler.Start();
		}

		public void Shutdown()
		{
			Scheduler?.Shutdown();
		}

		public Task Reset()
		{
			lock (this.UpdateLocker)
			{
				_= Task.Run(async () =>
				{
					if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Enabled)
						await AddEventsNotificationsScheduleToQuartz();

					if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Enabled)
						await AddWeatherNotificationsScheduleToQuartz();

					await AddBasicServicesCleanUpScheduleToQuartz();
				});
			}

			return Task.CompletedTask;
		}

		[DisallowConcurrentExecution]
		public class EventsNotificationsJob : IJob, IServiceDependentJob
		{
			public ILifetimeScope ChildLifeTimeScope { get; set; }

			public EventsNotificationsJob()
			{

			}

			public async Task Execute(IJobExecutionContext context)
			{
				ILogger<WeatherNotificationsJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<WeatherNotificationsJob>>();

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

					logger.LogInformation("Weather Notification job: NotifyForTodaysWeather");

					IWeatherService eventsService = this.ChildLifeTimeScope.Resolve<IWeatherService>();
					await eventsService.NotifyForTodaysWeather();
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

		[DisallowConcurrentExecution]
		public class BasicServicesRequestsCleanUpJob : IJob, IServiceDependentJob
		{
			public ILifetimeScope ChildLifeTimeScope { get; set; }

			public BasicServicesRequestsCleanUpJob()
			{

			}

			public async Task Execute(IJobExecutionContext context)
			{
				ILogger<BasicServicesRequestsCleanUpJob> logger = this.ChildLifeTimeScope.Resolve<ILogger<BasicServicesRequestsCleanUpJob>>();

				try
				{
					IFirebaseRestClientService firebaseClientService = this.ChildLifeTimeScope.Resolve<IFirebaseRestClientService>();
					
					List<Task> tasks = new List<Task>
					{
						firebaseClientService.ClearBasicServiceRequests<DoNotDisturbRequest>(),
						firebaseClientService.ClearBasicServiceRequests<AmenitiesRequest>(),
						firebaseClientService.ClearBasicServiceRequests<EarlyCheckInRequest>(),
						firebaseClientService.ClearBasicServiceRequests<LateCheckOutRequest>(),
						firebaseClientService.ClearBasicServiceRequests<MealRequest>(),
					};

					await Task.WhenAll(tasks);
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

	public class CustomJobFactory : SimpleJobFactory, ICustomJobFactory
	{
		private ILifetimeScope LifetimeScope { get; set; }

		public CustomJobFactory(ILifetimeScope lifetimeScope)
		{
			LifetimeScope = lifetimeScope;
		}

		public override IJob NewJob(TriggerFiredBundle bundle, IScheduler scheduler)
		{
			IJob newJob = base.NewJob(bundle, scheduler);

			if (newJob is IServiceDependentJob serviceDependentJob)
			{
				serviceDependentJob.ChildLifeTimeScope = LifetimeScope.BeginLifetimeScope();
			}

			return newJob;
		}
	}
}
