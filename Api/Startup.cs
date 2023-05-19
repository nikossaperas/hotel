using System;
using Api.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Api.Interfaces;
using Api.Services.Identity;
using Newtonsoft.Json.Serialization;
using Framework.Helpers;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Api.Middlewares;

namespace Api
{
	public class Startup
	{
		public ILifetimeScope AutofacContainer { get; private set; }

		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}
		
		public IConfiguration Configuration { get; }

		public void ConfigureContainer(ContainerBuilder builder)
		{
			builder.RegisterModule(new ApiModule());
		}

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

			services.Configure<ConsoleLifetimeOptions>(options => options.SuppressStatusMessages = true);
			services.Configure<ApiConfiguration>(Configuration);
			services.Configure<ImperialHotelSettings>(Configuration.GetSection("ImperialHotelSettings"));

			services.AddAuthorization();

			services.AddDbContext<IdentityContext>(o => o.UseSqlServer(Configuration.GetSection("Settings:ConnectionStrings").GetValue(typeof(string), "RTHotelConnectionString").ToString()));
			services.AddIdentity<IdentityUser, IdentityRole>(options =>
			{
				options.SignIn.RequireConfirmedAccount = true;
				options.SignIn.RequireConfirmedEmail = true;
				options.SignIn.RequireConfirmedPhoneNumber = false;
				options.User.RequireUniqueEmail = true;

				options.Password.RequiredLength = 8;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireLowercase = false;
				options.Password.RequireUppercase = true;
				options.Password.RequireDigit = true;

			})
				.AddDefaultTokenProviders()
				.AddEntityFrameworkStores<IdentityContext>();

			services.AddResponseCaching();

			services.AddLocalization(options => options.ResourcesPath = "Resources");

			services.AddMvc()
				.AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
				.AddDataAnnotationsLocalization();			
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

			string[] supportedCultures = new[] { "en" };
			RequestLocalizationOptions localizationOptions = new RequestLocalizationOptions().SetDefaultCulture(supportedCultures[0])
				.AddSupportedCultures(supportedCultures)
				.AddSupportedUICultures(supportedCultures);

			app.UseRequestLocalization(localizationOptions);

			app.UseRouting();

			app.UseOptionsConfigurationMiddleware();

            app.UseAuthorization();

			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllers();
			});

			this.AutofacContainer = app.ApplicationServices.GetAutofacRoot();

			//Start Services on App Start
			appLifeTime.ApplicationStarted.Register(async () =>
			{
				logger.LogInformation("Application Started..");

				try
				{
					//Initialize Id Generator
					IKeyGenerator keyGenerator = this.AutofacContainer.Resolve<IKeyGenerator>();
					keyGenerator.Start();

					//Initialize Quartz Service
					IQuartzScheduleService quartzScheduleService = this.AutofacContainer.Resolve<IQuartzScheduleService>();
					await quartzScheduleService.Start();

					//Initialize Events File Service
					IFileService fileService = this.AutofacContainer.Resolve<IFileService>();
					await fileService.Start();

					//Initialize FirebaseAuth Service
					IFirebaseAuthService firebaseAuthService = this.AutofacContainer.Resolve<IFirebaseAuthService>();
					firebaseAuthService.Start();

					//Initialize Information Service
					IInformationService informationService = this.AutofacContainer.Resolve<IInformationService>();
					informationService.Start();

					//Initialize Meal Menu Service
					IMealMenuService mealMenuService = this.AutofacContainer.Resolve<IMealMenuService>();
					await mealMenuService.Start();

					//Initialize Breakfast Menu Service
					IBreakfastService breakfastMenuService = this.AutofacContainer.Resolve<IBreakfastService>();
					await breakfastMenuService.Start();

					//Initialize HoteShop Service
					IHotelShopService hotelShopService = this.AutofacContainer.Resolve<IHotelShopService>();
					await hotelShopService.Start();

					//Initialize Bar Service
					IBarService barService = this.AutofacContainer.Resolve<IBarService>();
					await barService.Start();

					//Initialize Identity Service
					IIdentityService identityService = this.AutofacContainer.Resolve<IIdentityService>();
					await identityService.Init();
				}
				catch (Exception ex)
				{
					logger.LogError(ex, ex.Message);
				}
			});

			//Stop Services on App Stop
			appLifeTime.ApplicationStopping.Register(() =>
			{
				IQuartzScheduleService quartzScheduleManager = this.AutofacContainer.Resolve<IQuartzScheduleService>();
				quartzScheduleManager.Shutdown();
			});

			//In ASP.NET core, by default, static files are served from only the wwwroot folder. 
			// This will add "ViewsAssets" as another valid static content location
			app.UseStaticFiles(new StaticFileOptions
			{
				FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, @"ViewsAssets")),
				RequestPath = new PathString("/ViewsAssets")
			});

			app.UseStaticFiles(new StaticFileOptions
			{
				FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, @"ThemeForest")),
				RequestPath = new PathString("/ThemeForest")
			});

			app.UseStaticFiles(new StaticFileOptions
			{
				FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, @"Images")),
				RequestPath = new PathString("/Images")
			});

		}
	}
}
