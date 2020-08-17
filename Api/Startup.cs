using Api.Configuration;
using Api.Helpers;
using Api.Services.Events;
using Api.Services.Files;
using Api.Services.Notifications;
using Api.Services.Quartz;
using Api.Services.Weather;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.IO;
using Api.Services.HttpRequest;
using Api.Services.Polly;
using Microsoft.AspNetCore.Mvc;
using Api.Interfaces;
using Api.Services.Firebase;
using Api.Services.Stripe;
using Api.Services.Reservations;
using Api.Services.KeyGenerator;
using Newtonsoft.Json.Serialization;
using Framework.Helpers;
using Api.Services.Mailer;
using Api.Services.Partners;
using Api.Services.Book;
using Api.Services.Images;
using Api.Services.Informations;
using Framework.Models;
using Api.Services.InMemoryCache;
using Api.Services.MealMenu;

namespace Api
{
	public class Startup
	{
		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public IConfiguration Configuration { get; }

		public void ConfigureServices(IServiceCollection services)
		{
			services.AddMvcCore(o =>
			{
				o.CacheProfiles.Add(
				"ImagesCacheProfile", new CacheProfile
				{
					//1 year cache
					Duration = 525600,
					Location = ResponseCacheLocation.Any
				});

				o.CacheProfiles.Add(
				"InformationItemsCacheProfile", new CacheProfile
				{
					//1 year cache
					Duration = 525600,
					Location = ResponseCacheLocation.Any
				});
			})
			.AddNewtonsoftJson(o =>
			{
				o.SerializerSettings.ContractResolver = new DefaultContractResolver();
				o.SerializerSettings.DateFormatString = Utils.DateFormatString;
			})
			.AddRazorViewEngine();

			services.Configure<ApiConfiguration>(Configuration);

			services.AddLogging(builder =>
			{
				builder.AddApplicationInsights(Configuration.GetSection("Settings:ApiSettings").GetValue(typeof(string), "ApplicationInsightsInstrumentationKey").ToString());
			});

			services.AddResponseCaching();

			services.AddSingleton(typeof(IQuartzScheduleService), typeof(QuartzScheduleService));
			services.AddSingleton(typeof(IFileService), typeof(FileService));
			services.AddTransient(typeof(IEventsService), typeof(EventsService));
			services.AddTransient(typeof(IAzureNotificationsService), typeof(AzureNotificationsService));
			services.AddTransient(typeof(IWeatherService), typeof(WeatherService));
			services.AddTransient(typeof(IPollyService), typeof(PollyService));
			services.AddTransient(typeof(IHttpRequestService), typeof(HttpRequestService));
			services.AddTransient(typeof(IFirebaseRestClientService), typeof(FirebaseRestClientService));
			services.AddScoped(typeof(IStripeService), typeof(StripeService));
			services.AddSingleton(typeof(IFirebaseAuthService), typeof(FirebaseAuthService));
			services.AddScoped(typeof(IReservationService), typeof(ReservationService));
			services.AddSingleton(typeof(IKeyGenerator), typeof(KeyGenerator));
			services.AddTransient(typeof(IMailerService), typeof(MailerService));
			services.AddScoped(typeof(IPartnersService), typeof(PartnersService));
			services.AddScoped(typeof(IBookService), typeof(BookService));
			services.AddScoped(typeof(IImageService), typeof(ImageService));
			services.AddSingleton(typeof(IInformationsService), typeof(InformationsService));
			services.AddSingleton(typeof(IInMemoryCache<MealMenu>), typeof(MealMenuCache));
			services.AddTransient(typeof(INotificationsService), typeof(NotificationsService));
			//services.AddSingleton(typeof(IMealMenuService), typeof(MealMenuService));
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, ILogger<Startup> logger, IWebHostEnvironment env, IHostApplicationLifetime appLifeTime)
		{
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}

			app.UseResponseCaching();

			app.UseHttpsRedirection();

			app.UseRouting();

			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllers();
			});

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
				logger.LogInformation("Application Started");

				//Initialize Quartz Service
				IQuartzScheduleService quartzScheduleService = app.ApplicationServices.GetService<IQuartzScheduleService>();
				await quartzScheduleService.Start();

				//Initialize Events File Service
				IFileService fileService = app.ApplicationServices.GetService<IFileService>();
				fileService.Start();

				//Initialize FirebaseAuth Service
				IFirebaseAuthService firebaseAuthService = app.ApplicationServices.GetService<IFirebaseAuthService>();
				firebaseAuthService.Start();

				//Initialize Id Generator
				IKeyGenerator keyGenerator = app.ApplicationServices.GetService<IKeyGenerator>();
				keyGenerator.Start();

				//TODO:VERIFY THIS!!
				//Initialize Meal Menu
				//IMealMenuService mealMenuService = app.ApplicationServices.GetService<IMealMenuService>();
				//await mealMenuService.Start();
			});

			//In ASP.NET core, by default, static files are served from only the wwwroot folder. 
			// This will add "ViewsAssets" as another valid static content location
			app.UseStaticFiles(new StaticFileOptions
			{
				FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, @"ViewsAssets")),
				RequestPath = new PathString("/ViewsAssets")
			});
		}
	}
}
