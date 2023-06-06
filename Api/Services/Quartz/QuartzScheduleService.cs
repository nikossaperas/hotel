using System;
using System.Globalization;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Autofac;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Helpers;
using Framework.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;
using Quartz.Impl;
using Quartz.Simpl;
using Quartz.Spi;

namespace Api.Services.Quartz
{
    public class QuartzScheduleService : ServiceBase, IQuartzScheduleService
    {
        private IScheduler Scheduler { get; set; }
        private IOptionsMonitor<ApiConfiguration> ApiConfigurationMonitor { get; set; }
        private ICustomJobFactory Factory { get; set; }
        private ILogger<QuartzScheduleService> Logger { get; set; }
        private object UpdateLocker { get; set; }

        public QuartzScheduleService(ILogger<QuartzScheduleService> logger, IOptionsMonitor<ApiConfiguration> optionsMonitor, ICustomJobFactory factory, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.ApiConfigurationMonitor = optionsMonitor;
            this.Logger = logger;
            this.ApiConfigurationMonitor.OnChange(ConfigurationChanged);
            this.Factory = factory;
            this.UpdateLocker = new object();
        }

        private void ConfigurationChanged(ApiConfiguration apiConfiguration)
        {
            //TODO: Figure this out!
            lock (this.UpdateLocker)
            {
                //this.ApiConfiguration = apiConfiguration;
                Task.Run(async () =>
                {
                    //Events Notifications
                    if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsJobSettings.Enabled)
                    {
                        await AddEventsNotificationsScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveEventsNotificationsScheduleFromQuartz();
                    }

                    //Weather Notifications
                    if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsJobSettings.Enabled)
                    {
                        await AddWeatherNotificationsScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveWeatherNotificationsScheduleFromQuartz();
                    }

                    //CDN Image Cache
                    if (this.ApiConfiguration.Settings.ApiSettings.CDNImageCacheJobSettings.Enabled)
                    {
                        await AddCDNImageCacheScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveCDNImageCacheScheduleFromQuartz();
                    }

                    //Auto Decline Service Requests
                    if (this.ApiConfiguration.Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Enabled)
                    {
                        await AddAutoDeclineServiceRequestsScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveAutoDeclineServiceRequestsScheduleFromQuartz();
                    }

                    //Partner Notifications
                    if (this.ApiConfiguration.Settings.ApiSettings.PartnerNotificationsJobSettings.Enabled)
                    {
                        await AddPartnerNotificationsScheduleToQuartz();
                    }
                    else
                    {
                        await RemovePartnerNotificationsScheduleFromQuartz();
                    }

                    //Welcome Notifications
                    if (this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsJobSettings.Enabled)
                    {
                        await AddWelcomeNotificationsScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveWelcomeNotificationsScheduleFromQuartz();
                    }

                    //Goodbye Notifications
                    if (this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsJobSettings.Enabled)
                    {
                        await AddGoodbyeNotificationsScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveGoodbyeNotificationsScheduleFromQuartz();
                    }

                    //Create PMS Reservations
                    if (this.ApiConfiguration.Settings.PmsSettings.PMSReservationsEnabled)
                    {
                        await AddCreatePMSReservationsScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveCreatePMSReservationsScheduleFromQuartz();
                    }

                    //InProgress Requests Reconciliation
                    if (this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Enabled)
                    {
                        await AddInProgressRequestsReconciliationScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveInProgressRequestsReconciliationScheduleFromQuartz();
                    }

                    //DidYouKnow Notifications
                    if (this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Enabled)
                    {
                        await AddDidYouKnowScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveDidYouKnowNotificationsScheduleFromQuartz();
                    }

                    //Swimming Pool Info Notifications
                    if (this.ApiConfiguration.Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Enabled)
                    {
                        await AddSwimmingPoolInfoScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveSwimmingPoolInfoScheduleFromQuartz();
                    }

                    //Daily QRCode Reservation Mail ToReception
                    if (this.ApiConfiguration.Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Enabled)
                    {
                        await AddDailyQRCodeReservationsMailToReceptionScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveDailyQRCodeReservationsMailToReceptionScheduleToQuartz();
                    }

                    //Smart Room Login Session Update
                    if (this.ApiConfiguration.Settings.ApiSettings.SmartRoomLoginSessionUpdateJobSettings.Enabled)
                    {
                        await AddSmartRoomLogInSessionUpdateJobScheduleToQuartz();
                    }
                    else
                    {
                        await RemoveSmartRoomLogInSessionScheduleFromQuartz();
                    }


                    //await AddBasicServicesCleanUpScheduleToQuartz();
                }); //TODO: Add GetAwaiterGetResult here I think because there is no reason to lock otherwise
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

        public async Task RemoveCDNImageCacheScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.CDNImageCacheTriggerId, ScheduleConstants.CDNImageCacheGroupName);

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveAutoDeclineServiceRequestsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.AutoDeclineServiceRequestsTriggerId, ScheduleConstants.AutoDeclineServiceRequestsGroupName);

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemovePartnerNotificationsScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.PartnerNotificationsTriggerId, ScheduleConstants.PartnerNotificationsGroupName);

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

        public async Task RemoveSwimmingPoolInfoScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.SwimmingPoolInfoNotificationsTriggerId, ScheduleConstants.SwimmingPoolInfoNotificationsGroupName);

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveDailyQRCodeReservationsMailToReceptionScheduleToQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.DailyQRCodeReservationsToReceptionTriggerId, ScheduleConstants.DailyQRCodeReservationsToReceptionGroupName);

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
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.PMSReservationsTriggerId, ScheduleConstants.PMSReservationsGroupName);

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task RemoveSmartRoomLogInSessionScheduleFromQuartz()
        {
            TriggerKey jobTriggerKey = new TriggerKey(ScheduleConstants.SmartRoomLogInSessionUpdateJobTriggerId, ScheduleConstants.SmartRoomLogInSessionUpdateJobGroupName);

            if (await Scheduler.CheckExists(jobTriggerKey))
            {
                await Scheduler.UnscheduleJob(jobTriggerKey);
            }
        }

        public async Task AddCDNImageCacheScheduleToQuartz()
        {
            await RemoveCDNImageCacheScheduleFromQuartz();

            int minutes = this.ApiConfiguration.Settings.ApiSettings.CDNImageCacheJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime();
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local).AddMinutes(1);

            IJobDetail CDNImagesCachingJob = JobBuilder.Create<CDNImagesCachingJob>()
                .WithIdentity(ScheduleConstants.CDNImageCacheJobName + "_" + ScheduleConstants.CDNImageCacheTriggerId, ScheduleConstants.CDNImageCacheGroupName)
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.CDNImageCacheTriggerId, ScheduleConstants.CDNImageCacheGroupName)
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

            int hour = this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsJobSettings.Minutes;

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

            int hour = this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsJobSettings.Minutes;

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

        public async Task AddSmartRoomLogInSessionUpdateJobScheduleToQuartz()
        {
            await RemoveSmartRoomLogInSessionScheduleFromQuartz();

            int minutes = this.ApiConfiguration.Settings.ApiSettings.SmartRoomLoginSessionUpdateJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime();
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local).AddMinutes(1);

            IJobDetail SmartRoomLogInSessionUpdateJob = JobBuilder.Create<SmartRoomLogInSessionUpdateJob>()
                .WithIdentity(ScheduleConstants.SmartRoomLogInSessionUpdateJobJobName + "_" + ScheduleConstants.SmartRoomLogInSessionUpdateJobTriggerId, ScheduleConstants.SmartRoomLogInSessionUpdateJobGroupName)
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.SmartRoomLogInSessionUpdateJobTriggerId, ScheduleConstants.SmartRoomLogInSessionUpdateJobGroupName)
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
                .WithIdentity(ScheduleConstants.AutoDeclineServiceRequestsJobName + "_" + ScheduleConstants.AutoDeclineServiceRequestsTriggerId, ScheduleConstants.AutoDeclineServiceRequestsGroupName)
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = null;

            string hours = this.ApiConfiguration.Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Hours;

            if (!string.IsNullOrEmpty(hours))
            {
                jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.AutoDeclineServiceRequestsTriggerId, ScheduleConstants.AutoDeclineServiceRequestsGroupName)
                .WithCronSchedule($"50 59 {hours} * * ?") //https://bradymholt.github.io/cron-expression-descriptor/
                .Build();
            }
            else
            {
                int minutes = this.ApiConfiguration.Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Minutes;

                SimpleScheduleBuilder everyminutesSchedule = SimpleScheduleBuilder.Create()
                .WithIntervalInMinutes(minutes)
                .RepeatForever()
                .WithMisfireHandlingInstructionFireNow();

                jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.AutoDeclineServiceRequestsTriggerId, ScheduleConstants.AutoDeclineServiceRequestsGroupName)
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

            int hour = this.ApiConfiguration.Settings.ApiSettings.PartnerNotificationsJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.PartnerNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail partnerNotificationsJob = JobBuilder.Create<PartnerNotificationsJob>()
                .WithIdentity(ScheduleConstants.PartnerNotificationsJobName + "_" + ScheduleConstants.PartnerNotificationsTriggerId, ScheduleConstants.PartnerNotificationsGroupName)
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.PartnerNotificationsTriggerId, ScheduleConstants.PartnerNotificationsGroupName)
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(partnerNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added Partner Notifications Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddWelcomeNotificationsScheduleToQuartz()
        {
            await RemoveWelcomeNotificationsScheduleFromQuartz();

            int hour = this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsJobSettings.Minutes;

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

            int hour = this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Minutes;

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
 
        public async Task AddSwimmingPoolInfoScheduleToQuartz()
        {
            await RemoveSwimmingPoolInfoScheduleFromQuartz();

            int hour = this.ApiConfiguration.Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail swimmingPoolNotificationsJob = JobBuilder.Create<SwimmingPoolInfoNotificationsJob>()
                .WithIdentity(ScheduleConstants.SwimmingPoolInfoNotificationsJobName + "_" + ScheduleConstants.SwimmingPoolInfoNotificationsTriggerId, ScheduleConstants.SwimmingPoolInfoNotificationsGroupName)
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.SwimmingPoolInfoNotificationsTriggerId, ScheduleConstants.SwimmingPoolInfoNotificationsGroupName)
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(swimmingPoolNotificationsJob, jobTrigger);

            this.Logger.LogInformation("Added Swimming Pool Notifications Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddDailyQRCodeReservationsMailToReceptionScheduleToQuartz()
        {
            await RemoveDailyQRCodeReservationsMailToReceptionScheduleToQuartz();

            int hour = this.ApiConfiguration.Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Minutes;

            DateTime greeceStartDateTime = Utils.GetCurrentLocalDateTime().Date.AddHours(hour).AddMinutes(minutes);
            DateTime startDateTime = TimeZoneInfo.ConvertTime(greeceStartDateTime, Utils.GetGreeceTimeZoneInfo(), TimeZoneInfo.Local);

            IJobDetail dailyQRCodeReservationsMailToReceptionJob = JobBuilder.Create<DailyQRCodeReservationsMailToReceptionJob>()
                .WithIdentity(ScheduleConstants.DailyQRCodeReservationsToReceptionJobName + "_" + ScheduleConstants.DailyQRCodeReservationsToReceptionTriggerId, ScheduleConstants.DailyQRCodeReservationsToReceptionGroupName)
                .UsingJobData("StartTime", startDateTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.DailyQRCodeReservationsToReceptionTriggerId, ScheduleConstants.DailyQRCodeReservationsToReceptionGroupName)
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(startDateTime.Hour, startDateTime.Minute))
                .Build();

            await Scheduler.ScheduleJob(dailyQRCodeReservationsMailToReceptionJob, jobTrigger);

            this.Logger.LogInformation("Added Daily QRCode Reservations Mail To Reception Job to quartz..");

            await Task.CompletedTask;
        }

        public async Task AddGoodbyeNotificationsScheduleToQuartz()
        {
            await RemoveGoodbyeNotificationsScheduleFromQuartz();

            int hour = this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsJobSettings.Minutes;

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

            int hour = this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Hour;
            int minutes = this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Minutes;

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

            int repeatInSeconds = this.ApiConfiguration.Settings.PmsSettings.PMSReservationsSecondsInterval;

            IJobDetail PMSReservationsJob = JobBuilder.Create<PMSReservationsJob>()
                .WithIdentity(ScheduleConstants.PMSReservationsJobName + "_" + ScheduleConstants.PMSReservationsTriggerId, ScheduleConstants.PMSReservationsGroupName)
                .StoreDurably(false)
                .RequestRecovery(true)
                .Build();

            ITrigger jobTrigger = TriggerBuilder.Create()
                .WithIdentity(ScheduleConstants.PMSReservationsTriggerId, ScheduleConstants.PMSReservationsGroupName)
                .WithSimpleSchedule(x => x.WithIntervalInSeconds(repeatInSeconds).RepeatForever())
                .Build();

            await Scheduler.ScheduleJob(PMSReservationsJob, jobTrigger);

            this.Logger.LogInformation("Added PMSReservations Job to quartz..");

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

            if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsJobSettings.Enabled)
                await AddEventsNotificationsScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsJobSettings.Enabled)
                await AddWeatherNotificationsScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.CDNImageCacheJobSettings.Enabled)
                await AddCDNImageCacheScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Enabled)
                await AddAutoDeclineServiceRequestsScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.PartnerNotificationsJobSettings.Enabled)
                await AddPartnerNotificationsScheduleToQuartz();

            if (this.ApiConfiguration.Settings.PmsSettings.PMSReservationsEnabled)
                await AddCreatePMSReservationsScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsJobSettings.Enabled)
                await AddWelcomeNotificationsScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsJobSettings.Enabled)
                await AddGoodbyeNotificationsScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Enabled)
                await AddInProgressRequestsReconciliationScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Enabled)
                await AddDidYouKnowScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Enabled)
                await AddSwimmingPoolInfoScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Enabled)
                await AddDailyQRCodeReservationsMailToReceptionScheduleToQuartz();

            if (this.ApiConfiguration.Settings.ApiSettings.SmartRoomLoginSessionUpdateJobSettings.Enabled)
                await AddSmartRoomLogInSessionUpdateJobScheduleToQuartz();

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
                     if (this.ApiConfiguration.Settings.ApiSettings.EventsNotificationsJobSettings.Enabled)
                         await AddEventsNotificationsScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.WeatherNotificationsJobSettings.Enabled)
                         await AddWeatherNotificationsScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.CDNImageCacheJobSettings.Enabled)
                         await AddCDNImageCacheScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.AutoDeclineServiceRequestsJobSettings.Enabled)
                         await AddAutoDeclineServiceRequestsScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.PartnerNotificationsJobSettings.Enabled)
                         await AddPartnerNotificationsScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.PmsSettings.PMSReservationsEnabled)
                         await AddCreatePMSReservationsScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.WelcomeNotificationsJobSettings.Enabled)
                         await AddWelcomeNotificationsScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.GoodbyeNotificationsJobSettings.Enabled)
                         await AddGoodbyeNotificationsScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.InProgressRequestsReconciliationJobSettings.Enabled)
                         await AddInProgressRequestsReconciliationScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.DidYouKnowNotificationsJobSettings.Enabled)
                         await AddDidYouKnowScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.SwimmingPoolInfoNotificationsJobSettings.Enabled)
                         await AddSwimmingPoolInfoScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.DailyQRCodeReservationsMailToReceptionJobSettings.Enabled)
                         await AddDailyQRCodeReservationsMailToReceptionScheduleToQuartz();

                     if (this.ApiConfiguration.Settings.ApiSettings.SmartRoomLoginSessionUpdateJobSettings.Enabled)
                         await AddSmartRoomLogInSessionUpdateJobScheduleToQuartz();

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

            public const string CDNImageCacheTriggerId = "CDNImageCacheTriggerId";
            public const string CDNImageCacheGroupName = "CDNImageCacheGroupName";
            public const string CDNImageCacheJobName = "CDNImageCacheJobName";

            public const string AutoDeclineServiceRequestsTriggerId = "AutoDeclineServiceRequestsTriggerId";
            public const string AutoDeclineServiceRequestsGroupName = "AutoDeclineServiceRequestsGroupName";
            public const string AutoDeclineServiceRequestsJobName = "AutoDeclineServiceRequestsJobName";

            public const string PartnerNotificationsTriggerId = "PartnerNotificationsTriggerId";
            public const string PartnerNotificationsGroupName = "PartnerNotificationsGroupName";
            public const string PartnerNotificationsJobName = "PartnerNotificationsJobName";

            public const string BasicServiceRequestsCleanUpTriggerId = "BasicServiceRequestsCleanUpTriggerId";
            public const string BasicServiceRequestsCleanUpGroupName = "BasicServiceRequestsCleanUpGroupName";
            public const string BasicServiceRequestsCleanUpJobName = "BasicServiceRequestsCleanUpJobName";

            public const string PMSReservationsTriggerId = "PMSReservationsTriggerId";
            public const string PMSReservationsGroupName = "PMSReservationsGroupName";
            public const string PMSReservationsJobName = "PMSReservationsJobName";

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
 
            public const string SwimmingPoolInfoNotificationsTriggerId = "SwimmingPoolInfoNotificationsTriggerId";
            public const string SwimmingPoolInfoNotificationsGroupName = "SwimmingPoolInfoNotificationsGroupName";
            public const string SwimmingPoolInfoNotificationsJobName = "SwimmingPoolInfoNotificationsJobName";

            public const string DailyQRCodeReservationsToReceptionTriggerId = "DailyQRCodeReservationsToReceptionTriggerId";
            public const string DailyQRCodeReservationsToReceptionGroupName = "DailyQRCodeReservationsToReceptionGroupName";
            public const string DailyQRCodeReservationsToReceptionJobName = "DailyQRCodeReservationsToReceptionJobName";

            public const string SmartRoomLogInSessionUpdateJobTriggerId = "SmartRoomLogInSessionUpdateJobTriggerId";
            public const string SmartRoomLogInSessionUpdateJobGroupName = "SmartRoomLogInSessionUpdateJobGroupName";
            public const string SmartRoomLogInSessionUpdateJobJobName = "SmartRoomLogInSessionUpdateJobJobName";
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
