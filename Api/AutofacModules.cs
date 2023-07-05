using System.Collections.Generic;
using Api.Interfaces;
using Api.Services.Book;
using Api.Services.Events;
using Api.Services.Files;
using Api.Services.Firebase;
using Api.Services.HotelServices;
using Api.Services.HttpRequest;
using Api.Services.Identity;
using Api.Services.Images;
using Api.Services.Information;
using Api.Services.InMemoryCache;
using Api.Services.KeyGenerator;
using Api.Services.Mailer;
using Api.Services.MealMenu;
using Api.Services.Notifications;
using Api.Services.Partners;
using Api.Services.Polly;
using Api.Services.Quartz;
using Api.Services.Reservations;
using Api.Services.Stripe;
using Api.Services.Weather;
using Autofac;
using Framework.Models;
using Framework.Models.Stripe;
using Api.Helpers.Concurrency;
using Api.Services.Breakfast;
using Api.Services.ViewRender;
using Api.Services.Sunbed;
using Api.Services.HotelShop;
using Api.Services.Bar;
using Api.Services.ECheckIn;
using Api.Services.Complaints;
using Api.Services.PMS;
using Api.Services.Tablet;
using Api.Services.SmartRoom;
using Framework.Interfaces;
using Framework.Common;
using Framework.Helpers;
using Api.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;

namespace Api
{
    public class MultitenantApiModule : Module
    {
        private readonly Tenant _tenant;

        public MultitenantApiModule(Tenant tenant)
        {
            _tenant = tenant;
        }

        protected override void Load(ContainerBuilder builder)
        {
            #region Singeltons
            builder.RegisterType<QuartzScheduleService>().As<IQuartzScheduleService>()
                .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<FileService>().As<IFileService>()
                .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<MealMenuCache>().As<IInMemoryCache<MealMenu>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<BreakfastMenuCache>().As<IInMemoryCache<BreakfastMenu>>()
                .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<HotelShopProductsCache>().As<IInMemoryCache<HotelShopProducts>>()
                 .WithProperty("TenantName", _tenant.Name)
                 .SingleInstance();

            builder.RegisterType<BarProductsCache>().As<IInMemoryCache<BarProducts>>()
                 .WithProperty("TenantName", _tenant.Name)
                 .SingleInstance();

            builder.RegisterType<HotelConfigurationCache>().As<IInMemoryCache<HotelConfiguration>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<InformationItemsCache>().As<IInMemoryCache<List<InformationItem>>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<TabletImageCache>().As<IInMemoryCache<TabletImage>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<FirebaseAuthService>().As<IFirebaseAuthService>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<KeyGenerator>().As<IKeyGenerator>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<CustomJobFactory>().As<ICustomJobFactory>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<StripeCache>().As<IInMemoryCache<PaymentRequest>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<AggregateCriticalSection<string, ServiceRequestUpdate>>().As<IAggregateCriticalSection<string, ServiceRequestUpdate>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<ThreadSafetyGuard<string, ServiceRequestUpdate>>().As<IThreadSafetyGuard<string, ServiceRequestUpdate>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<AggregateCriticalSection<string, BreakfastMenuUpdate>>().As<IAggregateCriticalSection<string, BreakfastMenuUpdate>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<ThreadSafetyGuard<string, BreakfastMenuUpdate>>().As<IThreadSafetyGuard<string, BreakfastMenuUpdate>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<AggregateCriticalSection<string, SunbedRequest>>().As<IAggregateCriticalSection<string, SunbedRequest>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<ThreadSafetyGuard<string, SunbedRequest>>().As<IThreadSafetyGuard<string, SunbedRequest>>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            builder.RegisterType<ImageService>().As<IImageService>()
                 .WithProperty("TenantName", _tenant.Name)
                .SingleInstance();

            #endregion

            #region Instance Per Dependency

            builder.RegisterType<EventsService>().As<IEventsService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<AzureNotificationsService>().As<IAzureNotificationsService>()
                .WithProperty("TenantName", _tenant.Name)
                 .InstancePerDependency();

            builder.RegisterType<WeatherService>().As<IWeatherService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<WelcomeNotificationService>().As<IWelcomeNotificationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<DidYouKnowNotificationService>().As<IDidYouKnowNotificationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<SwimmingPoolInfoNotificationService>().As<ISwimmingPoolInfoNotificationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<GoodbyeNotificationService>().As<IGoodbyeNotificationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<PollyService>().As<IPollyService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<HttpRequestService>().As<IHttpRequestService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<FirebaseRestClientService>().As<IFirebaseRestClientService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<MailerService>().As<IMailerService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<NotificationsPersistenceService>().As<INotificationsPersistenceService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<HotelServicesConfigurationService>().As<IHotelServicesConfigurationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            builder.RegisterType<HotelLigaService>().As<IPMSService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerDependency();

            //builder.RegisterType<IdentityService<ImperialHotelIdentityUser, ImperialHotelIdentityRole>>().As<IIdentityService>()
            builder.RegisterType<IdentityService<ImperialHotelIdentityUser, ImperialHotelIdentityRole>>()
                .Named<IIdentityService>(_tenant.Name)
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            #endregion

            #region Instance Per LifetimeScope

            builder.RegisterType<BookService>().As<IBookService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<ReservationService>().As<IReservationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<PartnersService>().As<IPartnersService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<InformationService>().As<IInformationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<StripeService>().As<IStripeService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<MealMenuService>().As<IMealMenuService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<BreakfastService>().As<IBreakfastService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<HotelServices>().As<IHotelServices>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<ViewRenderService>().As<IViewRenderService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<SunbedService>().As<ISunbedService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<HotelShopService>().As<IHotelShopService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<BarService>().As<IBarService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<ECheckInService>().As<IECheckInService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<ComplaintsService>().As<IComplaintsService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<TabletService>().As<ITabletService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<SmartRoomService>().As<ISmartRoomService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            builder.RegisterType<HotelServicesCostEvaluationService>().As<IHotelServicesCostEvaluationService>()
                .WithProperty("TenantName", _tenant.Name)
                .InstancePerLifetimeScope();

            #endregion
        }
    }

    public class ApiModule : Module
    {
        private readonly IConfiguration _configuration;

        public ApiModule(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void Load(ContainerBuilder builder)
        {
#warning Add all Tenants
            builder.RegisterType<ImperialHotelConstants>().Keyed<IConstants>(Enums.Hotel.ImperialHotel).SingleInstance();
            builder.RegisterType<ImperialHotelUrls>().Keyed<IUrls>(Enums.Hotel.ImperialHotel).SingleInstance();

            var implerialHotelSettings = _configuration.GetSection($"{Enums.Hotel.ImperialHotel}Settings").Get<ImperialHotelSettings>();
            builder.RegisterInstance<ImperialHotelSettings>(implerialHotelSettings).Keyed<ISettings>(Enums.Hotel.ImperialHotel).SingleInstance();
        }
    }
}

