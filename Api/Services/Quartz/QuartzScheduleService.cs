using System;
using System.Globalization;
using System.Threading.Tasks;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Autofac.Multitenant;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Impl;
using Quartz.Simpl;
using Quartz.Spi;

namespace Api.Services.Quartz
{
    public class QuartzScheduleService : MultitenantServiceBase, IQuartzScheduleService
    {
        private IScheduler Scheduler { get; set; }
        private ICustomJobFactory Factory { get; set; }
        private ILogger<QuartzScheduleService> Logger { get; set; }

        public QuartzScheduleService(ILogger<QuartzScheduleService> logger, ICustomJobFactory factory, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.Logger = logger;
            this.Factory = factory;
        }

        public async Task RemoveEventsNotificationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.EventsNotificationsTriggerId(TenantName), ScheduleConstants.EventsNotificationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveWeatherNotificationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.WeatherNotificationsTriggerId(TenantName), ScheduleConstants.WeatherNotificationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveCDNImageCacheScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.CDNImageCacheTriggerId(TenantName), ScheduleConstants.CDNImageCacheGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveAutoDeclineServiceRequestsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.AutoDeclineServiceRequestsTriggerId(TenantName), ScheduleConstants.AutoDeclineServiceRequestsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemovePartnerNotificationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.PartnerNotificationsTriggerId(TenantName), ScheduleConstants.PartnerNotificationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveWelcomeNotificationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.WelcomeNotificationsTriggerId(TenantName), ScheduleConstants.WelcomeNotificationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveDidYouKnowNotificationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.DidYouKnowNotificationsTriggerId(TenantName), ScheduleConstants.DidYouKnowNotificationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveSwimmingPoolInfoScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.SwimmingPoolInfoNotificationsTriggerId(TenantName), ScheduleConstants.SwimmingPoolInfoNotificationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveDailyQRCodeReservationsMailToReceptionScheduleToQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.DailyQRCodeReservationsToReceptionTriggerId(TenantName), ScheduleConstants.DailyQRCodeReservationsToReceptionGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveGoodbyeNotificationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.GoodbyeNotificationsTriggerId(TenantName), ScheduleConstants.GoodbyeNotificationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveInProgressRequestsReconciliationScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.InProgressRequestsReconciliationTriggerId(TenantName), ScheduleConstants.InProgressRequestsReconciliationGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveCreatePMSReservationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.PMSReservationsTriggerId(TenantName), ScheduleConstants.PMSReservationsGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveSmartRoomLogInSessionScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.SmartRoomLogInSessionUpdateJobTriggerId(TenantName), ScheduleConstants.SmartRoomLogInSessionUpdateJobGroupName(TenantName));

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task AddCDNImageCacheScheduleToQuartz()
        {
            await RemoveCDNImageCacheScheduleFromQuartz();

            int minutes = this.GetApiConfiguration().Settings.ApiSettings.CDNImageCacheJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime();
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local).AddMinutes(1);

            IJobDetail CDNImagesCachingJob = JobBuilder.Create<CDNImagesCachingJob>()
                .WithIdentity(ScheduleConstants.CDNImageCacheJobName(TenantName) + "_" + ScheduleConstants.CDNImageCacheTriggerId(TenantName), ScheduleConstants.CDNImageCacheGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.CDNImageCacheTriggerId(TenantName), ScheduleConstants.CDNImageCacheGroupName(TenantName))
                .WithDailyTimeIntervalSchedule(x => x.StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(startDateTime.Hour, startDateTime.Minute))
                                                   .WithIntervalInMinutes(minutes))
                .Build();

            await Scheduler.ScheduleJob(CDNImagesCachingJob, jobTrigger);

            this.Logger.LogInformation("Added CDN Image Cache Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddEventsNotificationsScheduleToQuartz()
        {
            await RemoveEventsNotificationsScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.EventsNotificationsJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.EventsNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail eventsNotificationsJob = JobBuilder.Create<EventsNotificationsJob>()
                .WithIdentity(ScheduleConstants.EventsNotificationsJobName(TenantName) + "_" + ScheduleConstants.EventsNotificationsTriggerId(TenantName), ScheduleConstants.EventsNotificationsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.EventsNotificationsTriggerId(TenantName), ScheduleConstants.EventsNotificationsGroupName(TenantName))
                .StartAt(startDateTime)
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(eventsNotificationsJob, jobTrigger);

            await Task.CompletedTask;
        }

        public async Task AddWeatherNotificationsScheduleToQuartz()
        {
            await RemoveWeatherNotificationsScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.WeatherNotificationsJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.WeatherNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail weatherNotificationsJob = JobBuilder.Create<WeatherNotificationsJob>()
                .WithIdentity(ScheduleConstants.WeatherNotificationsJobName(TenantName) + "_" + ScheduleConstants.WeatherNotificationsTriggerId(TenantName), ScheduleConstants.WeatherNotificationsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.WeatherNotificationsTriggerId(TenantName), ScheduleConstants.WeatherNotificationsGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(weatherNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added Weather Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddSmartRoomLogInSessionUpdateJobScheduleToQuartz()
        {
            await RemoveSmartRoomLogInSessionScheduleFromQuartz();

            int minutes = this.GetApiConfiguration().Settings.ApiSettings.SmartRoomLoginSessionUpdateJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime();
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local).AddMinutes(1);

            IJobDetail SmartRoomLogInSessionUpdateJob = JobBuilder.Create<SmartRoomLogInSessionUpdateJob>()
                .WithIdentity(ScheduleConstants.SmartRoomLogInSessionUpdateJobJobName(TenantName) + "_" + ScheduleConstants.SmartRoomLogInSessionUpdateJobTriggerId(TenantName), ScheduleConstants.SmartRoomLogInSessionUpdateJobGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.SmartRoomLogInSessionUpdateJobTriggerId(TenantName), ScheduleConstants.SmartRoomLogInSessionUpdateJobGroupName(TenantName))
                .WithDailyTimeIntervalSchedule(x => x.StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(startDateTime.Hour, startDateTime.Minute))
                                                   .WithIntervalInMinutes(minutes))
                .Build();

            await Scheduler.ScheduleJob(SmartRoomLogInSessionUpdateJob, jobTrigger);

            this.Logger.LogInformation("Added SmartRoom LogInSession UpdateJob Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddAutoDeclineServiceRequestsScheduleToQuartz()
        {
            await RemoveAutoDeclineServiceRequestsScheduleFromQuartz();

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime();
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local).AddMinutes(1);

            IJobDetail AutoDeclineServiceRequestsJob = JobBuilder.Create<AutoDeclineServiceRequestsJob>()
                .WithIdentity(ScheduleConstants.AutoDeclineServiceRequestsJobName(TenantName) + "_" + ScheduleConstants.AutoDeclineServiceRequestsTriggerId(TenantName), ScheduleConstants.AutoDeclineServiceRequestsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = null;

            string hours = this.GetApiConfiguration().Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Hours;

            if (!string.IsNullOrEmpty(hours))
            {
                jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.AutoDeclineServiceRequestsTriggerId(TenantName), ScheduleConstants.AutoDeclineServiceRequestsGroupName(TenantName))
                .WithCronSchedule($"50 59 {hours} * * ?") //https://bradymholt.github.io/cron-expression-descriptor/
                .Build();
            }
            else
            {
                int minutes = this.GetApiConfiguration().Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Minutes;

                SimpleScheduleBuilder everyminutesSchedule = SimpleScheduleBuilder.Create()
                .WithIntervalInMinutes(minutes)
                .RepeatForever()
                .WithMisfireHandlingInstructionFireNow();

                jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.AutoDeclineServiceRequestsTriggerId(TenantName), ScheduleConstants.AutoDeclineServiceRequestsGroupName(TenantName))
                .WithSchedule(everyminutesSchedule)
                .StartNow()
                .Build();
            }

            await Scheduler.ScheduleJob(AutoDeclineServiceRequestsJob, jobTrigger);

            this.Logger.LogInformation("Added Auto Decline Service Requests Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddPartnerNotificationsScheduleToQuartz()
        {
            await RemovePartnerNotificationsScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.PartnerNotificationsJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.PartnerNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail partnerNotificationsJob = JobBuilder.Create<PartnerNotificationsJob>()
                .WithIdentity(ScheduleConstants.PartnerNotificationsJobName(TenantName) + "_" + ScheduleConstants.PartnerNotificationsTriggerId(TenantName), ScheduleConstants.PartnerNotificationsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.PartnerNotificationsTriggerId(TenantName), ScheduleConstants.PartnerNotificationsGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(partnerNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added Partner Notifications Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddWelcomeNotificationsScheduleToQuartz()
        {
            await RemoveWelcomeNotificationsScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.WelcomeNotificationsJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.WelcomeNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail welcomeNotificationsJob = JobBuilder.Create<WelcomeNotificationsJob>()
                .WithIdentity(ScheduleConstants.WelcomeNotificationsJobName(TenantName) + "_" + ScheduleConstants.WelcomeNotificationsTriggerId(TenantName), ScheduleConstants.WelcomeNotificationsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.WelcomeNotificationsTriggerId(TenantName), ScheduleConstants.WelcomeNotificationsGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(welcomeNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added Welcome Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddDidYouKnowScheduleToQuartz()
        {
            await RemoveDidYouKnowNotificationsScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail welcomeNotificationsJob = JobBuilder.Create<DidYouKnowNotificationsJob>()
                .WithIdentity(ScheduleConstants.DidYouKnowNotificationsJobName(TenantName) + "_" + ScheduleConstants.DidYouKnowNotificationsTriggerId(TenantName), ScheduleConstants.DidYouKnowNotificationsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.DidYouKnowNotificationsTriggerId(TenantName), ScheduleConstants.DidYouKnowNotificationsGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(welcomeNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added DidYouKnow Notifications Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddSwimmingPoolInfoScheduleToQuartz()
        {
            await RemoveSwimmingPoolInfoScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail swimmingPoolNotificationsJob = JobBuilder.Create<SwimmingPoolInfoNotificationsJob>()
                .WithIdentity(ScheduleConstants.SwimmingPoolInfoNotificationsJobName(TenantName) + "_" + ScheduleConstants.SwimmingPoolInfoNotificationsTriggerId(TenantName), ScheduleConstants.SwimmingPoolInfoNotificationsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.SwimmingPoolInfoNotificationsTriggerId(TenantName), ScheduleConstants.SwimmingPoolInfoNotificationsGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(swimmingPoolNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added Swimming Pool Notifications Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddDailyQRCodeReservationsMailToReceptionScheduleToQuartz()
        {
            await RemoveDailyQRCodeReservationsMailToReceptionScheduleToQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail dailyQRCodeReservationsMailToReceptionJob = JobBuilder.Create<DailyQRCodeReservationsMailToReceptionJob>()
                .WithIdentity(ScheduleConstants.DailyQRCodeReservationsToReceptionJobName(TenantName) + "_" + ScheduleConstants.DailyQRCodeReservationsToReceptionTriggerId(TenantName), ScheduleConstants.DailyQRCodeReservationsToReceptionGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.DailyQRCodeReservationsToReceptionTriggerId(TenantName), ScheduleConstants.DailyQRCodeReservationsToReceptionGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(dailyQRCodeReservationsMailToReceptionJob, jobTrigger);

            this.Logger.LogInformation("Added Daily QRCode Reservations Mail To Reception Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddGoodbyeNotificationsScheduleToQuartz()
        {
            await RemoveGoodbyeNotificationsScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.GoodbyeNotificationsJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.GoodbyeNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail goodbyeNotificationsJob = JobBuilder.Create<GoodbyeNotificationsJob>()
                .WithIdentity(ScheduleConstants.GoodbyeNotificationsJobName(TenantName) + "_" + ScheduleConstants.GoodbyeNotificationsTriggerId(TenantName), ScheduleConstants.GoodbyeNotificationsGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.GoodbyeNotificationsTriggerId(TenantName), ScheduleConstants.GoodbyeNotificationsGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(goodbyeNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added Goodbye Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddInProgressRequestsReconciliationScheduleToQuartz()
        {
            await RemoveInProgressRequestsReconciliationScheduleFromQuartz();

            int hour = this.GetApiConfiguration().Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Hour;
            int minutes = this.GetApiConfiguration().Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail goodbyeNotificationsJob = JobBuilder.Create<InProgressRequestsReconciliationJob>()
                .WithIdentity(ScheduleConstants.InProgressRequestsReconciliationJobName(TenantName) + "_" + ScheduleConstants.InProgressRequestsReconciliationTriggerId(TenantName), ScheduleConstants.InProgressRequestsReconciliationGroupName(TenantName))
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.InProgressRequestsReconciliationTriggerId(TenantName), ScheduleConstants.InProgressRequestsReconciliationGroupName(TenantName))
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(goodbyeNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added InProgress Requests Reconciliation Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddCreatePMSReservationsScheduleToQuartz()
        {
            await RemoveCreatePMSReservationsScheduleFromQuartz();

            int repeatInSeconds = this.GetApiConfiguration().Settings.PmsSettings.PMSReservationsSecondsInterval;

            IJobDetail PMSReservationsJob = JobBuilder.Create<PMSReservationsJob>()
                .WithIdentity(ScheduleConstants.PMSReservationsJobName(TenantName) + "_" + ScheduleConstants.PMSReservationsTriggerId(TenantName), ScheduleConstants.PMSReservationsGroupName(TenantName))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.PMSReservationsTriggerId(TenantName), ScheduleConstants.PMSReservationsGroupName(TenantName))
                .WithSimpleSchedule(x => x.WithIntervalInSeconds(repeatInSeconds).RepeatForever())
                .Build();

            await Scheduler.ScheduleJob(PMSReservationsJob, jobTrigger);

            this.Logger.LogInformation("Added PMSReservations Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddBasicServicesCleanUpScheduleToQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.BasicServiceRequestsCleanUpTriggerId(TenantName), ScheduleConstants.BasicServiceRequestsCleanUpGroupName(TenantName));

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
                .WithIdentity(ScheduleConstants.BasicServiceRequestsCleanUpJobName(TenantName) + "_" + ScheduleConstants.BasicServiceRequestsCleanUpTriggerId(TenantName), ScheduleConstants.BasicServiceRequestsCleanUpGroupName(TenantName))
                .UsingJobData("TenantName", TenantName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            SimpleScheduleBuilder everyDaySchedule = SimpleScheduleBuilder.Create()
                .WithIntervalInHours(24)
                .RepeatForever()
                .WithMisfireHandlingInstructionFireNow();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.BasicServiceRequestsCleanUpTriggerId(TenantName), ScheduleConstants.BasicServiceRequestsCleanUpGroupName(TenantName))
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

            if (this.GetApiConfiguration().Settings.ApiSettings.EventsNotificationsJobSettings.Enabled)
                await AddEventsNotificationsScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.WeatherNotificationsJobSettings.Enabled)
                await AddWeatherNotificationsScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.CDNImageCacheJobSettings.Enabled)
                await AddCDNImageCacheScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Enabled)
                await AddAutoDeclineServiceRequestsScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.PartnerNotificationsJobSettings.Enabled)
                await AddPartnerNotificationsScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.PmsSettings.PMSReservationsEnabled)
                await AddCreatePMSReservationsScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.WelcomeNotificationsJobSettings.Enabled)
                await AddWelcomeNotificationsScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.GoodbyeNotificationsJobSettings.Enabled)
                await AddGoodbyeNotificationsScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Enabled)
                await AddInProgressRequestsReconciliationScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Enabled)
                await AddDidYouKnowScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Enabled)
                await AddSwimmingPoolInfoScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Enabled)
                await AddDailyQRCodeReservationsMailToReceptionScheduleToQuartz();

            if (this.GetApiConfiguration().Settings.ApiSettings.SmartRoomLoginSessionUpdateJobSettings.Enabled)
                await AddSmartRoomLogInSessionUpdateJobScheduleToQuartz();

            await Scheduler.Start();
        }

        public void Shutdown()
        {
            Scheduler?.Shutdown();
        }

        private class ScheduleConstants
        {
            public static string EventsNotificationsTriggerId(string tenant) { return "EventsNotificationsTriggerId_" + tenant; }
            public static string EventsNotificationsGroupName(string tenant) { return "EventsNotificationsGroupName_" + tenant; }
            public static string EventsNotificationsJobName(string tenant) { return "EventsNotificationsJobName_" + tenant; }

            public static string WeatherNotificationsTriggerId(string tenant) { return "WeatherNotificationsTriggerId_" + tenant; }
            public static string WeatherNotificationsGroupName(string tenant) { return "WeatherNotificationsGroupName_" + tenant; }
            public static string WeatherNotificationsJobName(string tenant) { return "WeatherNotificationsJobName_" + tenant; }

            public static string CDNImageCacheTriggerId(string tenant) { return "CDNImageCacheTriggerId_" + tenant; }
            public static string CDNImageCacheGroupName(string tenant) { return "CDNImageCacheGroupName_" + tenant; }
            public static string CDNImageCacheJobName(string tenant) { return "CDNImageCacheJobName_" + tenant; }

            public static string AutoDeclineServiceRequestsTriggerId(string tenant) { return "AutoDeclineServiceRequestsTriggerId_" + tenant; }
            public static string AutoDeclineServiceRequestsGroupName(string tenant) { return "AutoDeclineServiceRequestsGroupName_" + tenant; }
            public static string AutoDeclineServiceRequestsJobName(string tenant) { return "AutoDeclineServiceRequestsJobName_" + tenant; }

            public static string PartnerNotificationsTriggerId(string tenant) { return "PartnerNotificationsTriggerId_" + tenant; }
            public static string PartnerNotificationsGroupName(string tenant) { return "PartnerNotificationsGroupName_" + tenant; }
            public static string PartnerNotificationsJobName(string tenant) { return "PartnerNotificationsJobName_" + tenant; }

            public static string BasicServiceRequestsCleanUpTriggerId(string tenant) { return "BasicServiceRequestsCleanUpTriggerId_" + tenant; }
            public static string BasicServiceRequestsCleanUpGroupName(string tenant) { return "BasicServiceRequestsCleanUpGroupName_" + tenant; }
            public static string BasicServiceRequestsCleanUpJobName(string tenant) { return "BasicServiceRequestsCleanUpJobName_" + tenant; }

            public static string PMSReservationsTriggerId(string tenant) { return "PMSReservationsTriggerId_" + tenant; }
            public static string PMSReservationsGroupName(string tenant) { return "PMSReservationsGroupName_" + tenant; }
            public static string PMSReservationsJobName(string tenant) { return "PMSReservationsJobName_" + tenant; }

            public static string WelcomeNotificationsTriggerId(string tenant) { return "WelcomeNotificationsTriggerId_" + tenant; }
            public static string WelcomeNotificationsGroupName(string tenant) { return "WelcomeNotificationsGroupName_" + tenant; }
            public static string WelcomeNotificationsJobName(string tenant) { return "WelcomeNotificationsJobName_" + tenant; }

            public static string GoodbyeNotificationsTriggerId(string tenant) { return "GoodbyeNotificationsTriggerId_" + tenant; }
            public static string GoodbyeNotificationsGroupName(string tenant) { return "GoodbyeNotificationsGroupName_" + tenant; }
            public static string GoodbyeNotificationsJobName(string tenant) { return "GoodbyeNotificationsJobName_" + tenant; }

            public static string InProgressRequestsReconciliationTriggerId(string tenant) { return "InProgressRequestsReconciliationTriggerId_" + tenant; }
            public static string InProgressRequestsReconciliationGroupName(string tenant) { return "InProgressRequestsReconciliationGroupName_" + tenant; }
            public static string InProgressRequestsReconciliationJobName(string tenant) { return "InProgressRequestsReconciliationJobName_" + tenant; }

            public static string DidYouKnowNotificationsTriggerId(string tenant) { return "DidYouKnowNotificationsTriggerId_" + tenant; }
            public static string DidYouKnowNotificationsGroupName(string tenant) { return "DidYouKnowNotificationsGroupName_" + tenant; }
            public static string DidYouKnowNotificationsJobName(string tenant) { return "DidYouKnowNotificationsJobName_" + tenant; }

            public static string SwimmingPoolInfoNotificationsTriggerId(string tenant) { return "SwimmingPoolInfoNotificationsTriggerId_" + tenant; }
            public static string SwimmingPoolInfoNotificationsGroupName(string tenant) { return "SwimmingPoolInfoNotificationsGroupName_" + tenant; }
            public static string SwimmingPoolInfoNotificationsJobName(string tenant) { return "SwimmingPoolInfoNotificationsJobName_" + tenant; }

            public static string DailyQRCodeReservationsToReceptionTriggerId(string tenant) { return "DailyQRCodeReservationsToReceptionTriggerId_" + tenant; }
            public static string DailyQRCodeReservationsToReceptionGroupName(string tenant) { return "DailyQRCodeReservationsToReceptionGroupName_" + tenant; }
            public static string DailyQRCodeReservationsToReceptionJobName(string tenant) { return "DailyQRCodeReservationsToReceptionJobName_" + tenant; }

            public static string SmartRoomLogInSessionUpdateJobTriggerId(string tenant) { return "SmartRoomLogInSessionUpdateJobTriggerId_" + tenant; }
            public static string SmartRoomLogInSessionUpdateJobGroupName(string tenant) { return "SmartRoomLogInSessionUpdateJobGroupName_" + tenant; }
            public static string SmartRoomLogInSessionUpdateJobJobName(string tenant) { return "SmartRoomLogInSessionUpdateJobJobName_" + tenant; }
        }
    }

    public class CustomJobFactory : SimpleJobFactory, ICustomJobFactory
    {
        private MultitenantContainer _multitenantContainer { get; set; }

        public CustomJobFactory(MultitenantContainer multitenantContainer)
        {
            _multitenantContainer = multitenantContainer;
        }

        public override IJob NewJob(TriggerFiredBundle bundle, IScheduler scheduler)
        {
            var tenantName = bundle.JobDetail.JobDataMap["TenantName"];

            IJob newJob = base.NewJob(bundle, scheduler);

            if (newJob is IServiceDependentJob serviceDependentJob)
            {
                serviceDependentJob.ChildLifeTimeScope = _multitenantContainer.GetTenantScope(tenantName).BeginLifetimeScope();
            }

            return newJob;
        }
    }
}
