using Api.Configuration;
using Api.Helpers;
using Api.Services.Events;
using Api.Services.Files;
using Api.Services.Notifications;
using Api.Services.Quartz;
using Api.Services.Weather;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Api
{
	public class Startup
	{
		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public IConfiguration Configuration { get; }

		// This method gets called by the runtime. Use this method to add services to the container.
		public void ConfigureServices(IServiceCollection services)
		{
			services.AddControllers();

			services.Configure<ApiConfiguration>(Configuration);

			services.AddSingleton(typeof(IQuartzScheduleService), typeof(QuartzScheduleService));
			services.AddSingleton(typeof(IFileService), typeof(FileService));
			services.AddTransient(typeof(IEventsService), typeof(EventsService));
			services.AddTransient(typeof(IAzureNotificationsService), typeof(AzureNotificationsService));
			services.AddTransient(typeof(IWeatherService), typeof(WeatherService));
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IHostApplicationLifetime appLifeTime)
		{
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}

			app.UseRouting();

			//Initializing Dependency Resolver
			AppDependencyResolver.Init(app.ApplicationServices);

			//Shutting down Quartz on App Stop
			appLifeTime.ApplicationStopping.Register(() =>
			{
				IQuartzScheduleService quartzScheduleManager = app.ApplicationServices.GetService<IQuartzScheduleService>();
				quartzScheduleManager.Shutdown();
			});

			//Setup Quartz on App Start
			appLifeTime.ApplicationStarted.Register(async () =>
			{
				//Initialize Quartz Service
				IQuartzScheduleService quartzScheduleManager = app.ApplicationServices.GetService<IQuartzScheduleService>();
				await quartzScheduleManager.Init();
				
				//Start EventsNotifications Job
				await quartzScheduleManager.AddEventsNotificationsScheduleToQuartz();

				//Initialize Events File Service
				IFileService fileService = app.ApplicationServices.GetService<IFileService>();
				fileService.Init();
			});
			
			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllers();
			});
		}
	}
}
