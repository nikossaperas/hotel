using System;
using System.Globalization;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Autofac;
using Framework.Helpers;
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
		public QuartzScheduleService(ILogger<QuartzScheduleService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration, IOptionsMonitor<ApiConfiguration> optionsMonitor, ICustomJobFactory factory)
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

					//Welcome Notifications
					if (this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsTime.Enabled)
					{
						await AddWelcomeNotificationsScheduleToQuartz();
					}
					else
					{
						await RemoveWelcomeNotificationsScheduleFromQuartz();
					}

					//Goodbye Notifications
					if (this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsTime.Enabled)
					{
						await AddGoodbyeNotificationsScheduleToQuartz();
					}
					else
					{
						await RemoveGoodbyeNotificationsScheduleFromQuartz();
					}

					//Create PMS Reservations
					if (this.ApiConfiguration.Settings.PmsSettings.CreatePMSReservationsEnabled)
					{
						await AddCreatePMSReservationsScheduleToQuartz();
					}
					else
					{
						await RemoveCreatePMSReservationsScheduleFromQuartz();
					}

					//InProgress Requests Reconciliation
					if (this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliation.Enabled)
					{
						await AddInProgressRequestsReconciliationScheduleToQuartz();
					}
					else
					{
						await RemoveInProgressRequestsReconciliationScheduleFromQuartz();
					}

					//DidYouKnow Notifications
					if (this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotifications.Enabled)
					{
						await AddDidYouKnowScheduleToQuartz();
					}
					else
					{
						await RemoveDidYouKnowNotificationsScheduleFromQuartz();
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

		public async Task RemoveWelcomeNotificationsScheduleFromQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.WelcomeNotificationsTriggerId, ScheduleConstants.WelcomeNotificationsGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}
		}

		public async Task RemoveDidYouKnowNotificationsScheduleFromQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.DidYouKnowNotificationsTriggerId, ScheduleConstants.DidYouKnowNotificationsGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}
		}

		public async Task RemoveGoodbyeNotificationsScheduleFromQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.GoodbyeNotificationsTriggerId, ScheduleConstants.GoodbyeNotificationsGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}
		}

		public async Task RemoveInProgressRequestsReconciliationScheduleFromQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.InProgressRequestsReconciliationTriggerId, ScheduleConstants.InProgressRequestsReconciliationGroupName);

			if (await Scheduler.CheckExists(jobTriggerKey))
			{
				await Scheduler.UnscheduleJob(jobTriggerKey);
			}
		}

		public async Task RemoveCreatePMSReservationsScheduleFromQuartz()
		{
			TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.CreatePMSReservationsTriggerId, ScheduleConstants.CreatePMSReservationsGroupName);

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

		public async Task AddWelcomeNotificationsScheduleToQuartz()
		{
			await RemoveWelcomeNotificationsScheduleFromQuartz();

			int hour = this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsTime.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsTime.Minutes;

			DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail welcomeNotificationsJob = JobBuilder.Create<WelcomeNotificationsJob>()
				.WithIdentity(ScheduleConstants.WelcomeNotificationsJobName + "_" + ScheduleConstants.WelcomeNotificationsTriggerId, ScheduleConstants.WelcomeNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.WelcomeNotificationsTriggerId, ScheduleConstants.WelcomeNotificationsGroupName)
				.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
				.Build();

			await Scheduler.ScheduleJob(welcomeNotificationsJob, jobTrigger);

			this.Logger.LogInformation("Added Welcome Job to quartz..");

			await Task.CompletedTask;
		}

		public async Task AddDidYouKnowScheduleToQuartz()
		{
			await RemoveDidYouKnowNotificationsScheduleFromQuartz();

			int hour = this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotifications.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotifications.Minutes;

			DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail welcomeNotificationsJob = JobBuilder.Create<DidYouKnowNotificationsJob>()
				.WithIdentity(ScheduleConstants.DidYouKnowNotificationsJobName + "_" + ScheduleConstants.DidYouKnowNotificationsTriggerId, ScheduleConstants.DidYouKnowNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.DidYouKnowNotificationsTriggerId, ScheduleConstants.DidYouKnowNotificationsGroupName)
				.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
				.Build();

			await Scheduler.ScheduleJob(welcomeNotificationsJob, jobTrigger);

			this.Logger.LogInformation("Added DidYouKnow Notifications Job to quartz..");

			await Task.CompletedTask;
		}

		public async Task AddGoodbyeNotificationsScheduleToQuartz()
		{
			await RemoveGoodbyeNotificationsScheduleFromQuartz();

			int hour = this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsTime.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsTime.Minutes;

			DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail goodbyeNotificationsJob = JobBuilder.Create<GoodbyeNotificationsJob>()
				.WithIdentity(ScheduleConstants.GoodbyeNotificationsJobName + "_" + ScheduleConstants.GoodbyeNotificationsTriggerId, ScheduleConstants.GoodbyeNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.GoodbyeNotificationsTriggerId, ScheduleConstants.GoodbyeNotificationsGroupName)
				.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
				.Build();

			await Scheduler.ScheduleJob(goodbyeNotificationsJob, jobTrigger);

			this.Logger.LogInformation("Added Goodbye Job to quartz..");

			await Task.CompletedTask;
		}

		public async Task AddInProgressRequestsReconciliationScheduleToQuartz()
		{
			await RemoveInProgressRequestsReconciliationScheduleFromQuartz();

			int hour = this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliation.Hour;
			int minutes = this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliation.Minutes;

			DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
			DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

			IJobDetail goodbyeNotificationsJob = JobBuilder.Create<InProgressRequestsReconciliationJob>()
				.WithIdentity(ScheduleConstants.InProgressRequestsReconciliationJobName + "_" + ScheduleConstants.InProgressRequestsReconciliationTriggerId, ScheduleConstants.InProgressRequestsReconciliationGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.InProgressRequestsReconciliationTriggerId, ScheduleConstants.InProgressRequestsReconciliationGroupName)
				.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
				.Build();

			await Scheduler.ScheduleJob(goodbyeNotificationsJob, jobTrigger);

			this.Logger.LogInformation("Added InProgress Requests Reconciliation Job to quartz..");

			await Task.CompletedTask;
		}

		public async Task AddCreatePMSReservationsScheduleToQuartz()
		{
			await RemoveCreatePMSReservationsScheduleFromQuartz();

			int repeatInSeconds = this.ApiConfiguration.Settings.PmsSettings.CreatePMSReservationsSecondsInterval;

			IJobDetail createPMSReservationsJob = JobBuilder.Create<CreatePMSReservationsJob>()
				.WithIdentity(ScheduleConstants.CreatePMSReservationsJobName + "_" + ScheduleConstants.CreatePMSReservationsTriggerId, ScheduleConstants.CreatePMSReservationsGroupName)
				.StoreDurably(false)
				.RequestRecovery(true)
				.Build();

			ITrigger jobTrigger = TriggerBuilder.Create()
				.WithIdentity(ScheduleConstants.CreatePMSReservationsTriggerId, ScheduleConstants.CreatePMSReservationsGroupName)
				.WithSimpleSchedule(x => x.WithIntervalInSeconds(repeatInSeconds).RepeatForever())
				.Build();

			await Scheduler.ScheduleJob(createPMSReservationsJob, jobTrigger);

			this.Logger.LogInformation("Added CreatePMSReservations Job to quartz..");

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

			if (this.ApiConfiguration.Settings.PmsSettings.CreatePMSReservationsEnabled)
				await AddCreatePMSReservationsScheduleToQuartz();

			if (this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsTime.Enabled)
				await AddWelcomeNotificationsScheduleToQuartz();

			if (this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsTime.Enabled)
				await AddGoodbyeNotificationsScheduleToQuartz();

			if (this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliation.Enabled)
				await AddInProgressRequestsReconciliationScheduleToQuartz();

			if(this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotifications.Enabled)
				await AddDidYouKnowScheduleToQuartz();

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
				_ = Task.Run(async () =>
				 {
					 if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsTime.Enabled)
						 await AddEventsNotificationsScheduleToQuartz();

					 if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsTime.Enabled)
						 await AddWeatherNotificationsScheduleToQuartz();

					 if (this.ApiConfiguration.Settings.PmsSettings.CreatePMSReservationsEnabled)
						 await AddCreatePMSReservationsScheduleToQuartz();

					 if (this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsTime.Enabled)
						 await AddWelcomeNotificationsScheduleToQuartz();

					 if (this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsTime.Enabled)
						 await AddGoodbyeNotificationsScheduleToQuartz();

					 if(this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliation.Enabled)
						 await AddInProgressRequestsReconciliationScheduleToQuartz();

					 if(this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotifications.Enabled)
						 await AddDidYouKnowScheduleToQuartz();

					 //await AddBasicServicesCleanUpScheduleToQuartz();
				 });
			}

			return Task.CompletedTask;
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

			public const string CreatePMSReservationsTriggerId = "CreatePMSReservationsTriggerId";
			public const string CreatePMSReservationsGroupName = "CreatePMSReservationsGroupName";
			public const string CreatePMSReservationsJobName = "CreatePMSReservationsJobName";

			public const string WelcomeNotificationsTriggerId = "WelcomeNotificationsTriggerId";
			public const string WelcomeNotificationsGroupName = "WelcomeNotificationsGroupName";
			public const string WelcomeNotificationsJobName = "WelcomeNotificationsJobName";

			public const string GoodbyeNotificationsTriggerId = "GoodbyeNotificationsTriggerId";
			public const string GoodbyeNotificationsGroupName = "GoodbyeNotificationsGroupName";
			public const string GoodbyeNotificationsJobName = "GoodbyeNotificationsJobName";

			public const string InProgressRequestsReconciliationTriggerId = "InProgressRequestsReconciliationTriggerId";
			public const string InProgressRequestsReconciliationGroupName = "InProgressRequestsReconciliationGroupName";
			public const string InProgressRequestsReconciliationJobName = "InProgressRequestsReconciliationJobName";

			public const string DidYouKnowNotificationsTriggerId = "DidYouKnowNotificationsTriggerId";
			public const string DidYouKnowNotificationsGroupName = "DidYouKnowNotificationsGroupName";
			public const string DidYouKnowNotificationsJobName = "DidYouKnowNotificationsJobName";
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
