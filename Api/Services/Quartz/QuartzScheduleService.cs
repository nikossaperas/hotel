using System;
using System.Globalization;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Helpers;
using Api.Services.Events;
using Api.Services.Weather;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Quartz;
using Quartz.Impl;
using Quartz.Simpl;

namespace Api.Services.Quartz
{
	public interface IQuartzScheduleService
	{
		Task Start();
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
				await AddWeatherNotificationsScheduleToQuartz();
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
				.WithIdentity(ScheduleConstants.EventsNotificationsJobName + "_" + ScheduleConstants.WeatherNotificationsTriggerId, ScheduleConstants.WeatherNotificationsGroupName)
				.UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm",CultureInfo.InvariantCulture))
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

		public async Task Start()
		{
			ISchedulerFactory schedulerFactory = new StdSchedulerFactory();
			Scheduler = await schedulerFactory.GetScheduler();
			Scheduler.JobFactory = new SimpleJobFactory();
			await Scheduler.Start();

			await AddEventsNotificationsScheduleToQuartz();
			await AddWeatherNotificationsScheduleToQuartz();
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

		public class WeatherNotificationsJob:IJob
		{
			public WeatherNotificationsJob()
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
						IWeatherService eventsService = scope.ServiceProvider.GetService<IWeatherService>();
						await eventsService.NotifyForTodaysWeather();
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
		}
	}
}
