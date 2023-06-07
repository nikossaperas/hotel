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
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Autofac.Multitenant;
using Api.Helpers.Multitenant;
using Api.BackgroundServices;
using System.Threading.Tasks;
using Framework.Common;
using FirebaseAdmin.Auth.Multitenancy;

namespace Api
{
    public class Startup
    {
        public static MultitenantContainer MultitenantContainer { get; private set; }
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.RegisterModule(new ApiModule(Configuration));
        }

        public static MultitenantContainer ConfigureMultitenantContainer(IContainer container)
        {
            ITenantIdentificationStrategy strategy = new TenantIdentificationStrategy(container.Resolve<IHttpContextAccessor>(), container.Resolve<ILogger<TenantIdentificationStrategy>>());
            MultitenantContainer = new MultitenantContainer(strategy, container);
            return MultitenantContainer;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAutofacMultitenantRequestServices().AddControllers();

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

            services.AddAuthorization();

            foreach (Enums.Hotel hotel in Enum.GetValues(typeof(Enums.Hotel)))
                ConfigureIdentityForTenant(services, hotel);

            services.AddResponseCaching();

            services.AddLocalization(options => options.ResourcesPath = "Resources");

            services.AddMvc()
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization();

            services.AddHostedService<TenantsBackgroundService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, ILogger<Startup> logger, IWebHostEnvironment env, IHostApplicationLifetime appLifeTime)
        {
            if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();

            app.UseResponseCaching();

            app.UseHttpsRedirection();

            string[] supportedCultures = new[] { "en" };
            RequestLocalizationOptions localizationOptions = new RequestLocalizationOptions().SetDefaultCulture(supportedCultures[0])
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);

            app.UseRequestLocalization(localizationOptions);

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            //Start Services on App Start
            appLifeTime.ApplicationStarted.Register(async () =>
            {
                logger.LogInformation("Application Started..");

                foreach (string hotel in Enum.GetNames(typeof(Enums.Hotel)))
                {
                    try
                    {
                        await StartServicesForTenant(hotel);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, ex.Message);
                    }
                }
            });

            //Stop Services on App Stop
            appLifeTime.ApplicationStopping.Register(() =>
            {
                logger.LogInformation("Application Stoping..");

                foreach (string hotel in Enum.GetNames(typeof(Enums.Hotel)))
                {
                    try
                    {
                        StopServicesForTenant(hotel);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, ex.Message);
                    }
                }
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

        private void ConfigureIdentityForTenant(IServiceCollection services, Enums.Hotel hotel)
        {
            #warning add all Tenants
            switch (hotel)
            {
                case Enums.Hotel.ImperialHotel:
                    {
                        ImperialHotelSettings implerialHotelSettings = Configuration.GetSection($"{hotel}Settings").Get<ImperialHotelSettings>();
                        string connectionString = implerialHotelSettings.ConnectionStrings.RTHotelConnectionString;

                        services.AddDbContext<IdentityContext<ImperialHotelIdentityUser, ImperialHotelIdentityRole>>(o => o.UseSqlServer(connectionString));
                        services.AddIdentity<ImperialHotelIdentityUser, ImperialHotelIdentityRole>(options =>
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
                        .AddEntityFrameworkStores<IdentityContext<ImperialHotelIdentityUser, ImperialHotelIdentityRole>>();
                        break;
                    }
                default:
                    break;
            }
        }

        private async Task StartServicesForTenant(string tenant)
        {
            //Initialize Id Generator
            IKeyGenerator keyGenerator = MultitenantContainer.GetTenantScope(tenant).Resolve<IKeyGenerator>();
            keyGenerator.Start();

            //Initialize Quartz Service
            IQuartzScheduleService quartzScheduleService = MultitenantContainer.GetTenantScope(tenant).Resolve<IQuartzScheduleService>();
            await quartzScheduleService.Start();

            //Initialize Events File Service
            IFileService fileService = MultitenantContainer.GetTenantScope(tenant).Resolve<IFileService>();
            await fileService.Start();

            //Initialize FirebaseAuth Service
            IFirebaseAuthService firebaseAuthService = MultitenantContainer.GetTenantScope(tenant).Resolve<IFirebaseAuthService>();
            firebaseAuthService.Start();

            //Initialize Information Service
            IInformationService informationService = MultitenantContainer.GetTenantScope(tenant).Resolve<IInformationService>();
            informationService.Start();

            //Initialize Meal Menu Service
            IMealMenuService mealMenuService = MultitenantContainer.GetTenantScope(tenant).Resolve<IMealMenuService>();
            await mealMenuService.Start();

            //Initialize Breakfast Menu Service
            IBreakfastService breakfastMenuService = MultitenantContainer.GetTenantScope(tenant).Resolve<IBreakfastService>();
            await breakfastMenuService.Start();

            //Initialize HoteShop Service
            IHotelShopService hotelShopService = MultitenantContainer.GetTenantScope(tenant).Resolve<IHotelShopService>();
            await hotelShopService.Start();

            //Initialize Bar Service
            IBarService barService = MultitenantContainer.GetTenantScope(tenant).Resolve<IBarService>();
            await barService.Start();

            //Initialize Identity Service
            IIdentityService identityService = MultitenantContainer.GetTenantScope(tenant).Resolve<IIdentityService>();
            await identityService.Init();
        }

        private void StopServicesForTenant(string tenant)
        {
            IQuartzScheduleService quartzScheduleManager = MultitenantContainer.GetTenantScope(tenant).Resolve<IQuartzScheduleService>();
            quartzScheduleManager.Shutdown();
        }
    }
}
