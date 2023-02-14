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
using Framework.Models.Administration.ReceptionResponse;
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

namespace Api
{
	public class ApiModule : Module
	{			
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<QuartzScheduleService>().As<IQuartzScheduleService>().SingleInstance();
			builder.RegisterType<FileService>().As<IFileService>().SingleInstance();
			builder.RegisterType<MealMenuCache>().As<IInMemoryCache<MealMenu>>().SingleInstance();
			builder.RegisterType<BreakfastMenuCache>().As<IInMemoryCache<BreakfastMenu>>().SingleInstance();
			builder.RegisterType<HotelShopProductsCache>().As<IInMemoryCache<HotelShopProducts>>().SingleInstance();	
			builder.RegisterType<BarProductsCache>().As<IInMemoryCache<BarProducts>>().SingleInstance();
			builder.RegisterType<HotelConfigurationCache>().As<IInMemoryCache<HotelConfiguration>>().SingleInstance();
			builder.RegisterType<InformationItemsCache>().As<IInMemoryCache<List<InformationItem>>>().SingleInstance();
            builder.RegisterType<TabletImageCache>().As<IInMemoryCache<TabletImage>>().SingleInstance();
            builder.RegisterType<FirebaseAuthService>().As<IFirebaseAuthService>().SingleInstance();
			builder.RegisterType<KeyGenerator>().As<IKeyGenerator>().SingleInstance();
			builder.RegisterType<CustomJobFactory>().As<ICustomJobFactory>().SingleInstance();
			builder.RegisterType<LogInCache>().As<IInMemoryCache<ReceptionLogInResponse>>().SingleInstance();
			builder.RegisterType<StripeCache>().As<IInMemoryCache<PaymentRequest>>().SingleInstance();
			builder.RegisterType<AggregateCriticalSection<string,ServiceRequestUpdate>>().As<IAggregateCriticalSection<string,ServiceRequestUpdate>>().SingleInstance();			
			builder.RegisterType<ThreadSafetyGuard<string, ServiceRequestUpdate>>().As<IThreadSafetyGuard<string, ServiceRequestUpdate>>().SingleInstance();
			builder.RegisterType<AggregateCriticalSection<string,BreakfastMenuUpdate>>().As<IAggregateCriticalSection<string,BreakfastMenuUpdate>>().SingleInstance();
			builder.RegisterType<ThreadSafetyGuard<string, BreakfastMenuUpdate>>().As<IThreadSafetyGuard<string, BreakfastMenuUpdate>>().SingleInstance();
			builder.RegisterType<AggregateCriticalSection<string,SunbedRequest>>().As<IAggregateCriticalSection<string,SunbedRequest>>().SingleInstance();
			builder.RegisterType<ThreadSafetyGuard<string, SunbedRequest>>().As<IThreadSafetyGuard<string, SunbedRequest>>().SingleInstance();
			builder.RegisterType<ImageService>().As<IImageService>().SingleInstance();

			builder.RegisterType<EventsService>().As<IEventsService>().InstancePerDependency();
			builder.RegisterType<AzureNotificationsService>().As<IAzureNotificationsService>().InstancePerDependency();
			builder.RegisterType<WeatherService>().As<IWeatherService>().InstancePerDependency();
			builder.RegisterType<WelcomeNotificationService>().As<IWelcomeNotificationService>().InstancePerDependency();
			builder.RegisterType<DidYouKnowNotificationService>().As<IDidYouKnowNotificationService>().InstancePerDependency();
			builder.RegisterType<SwimmingPoolInfoNotificationService>().As<ISwimmingPoolInfoNotificationService>().InstancePerDependency();
			builder.RegisterType<GoodbyeNotificationService>().As<IGoodbyeNotificationService>().InstancePerDependency();
			builder.RegisterType<PollyService>().As<IPollyService>().InstancePerDependency();
			builder.RegisterType<HttpRequestService>().As<IHttpRequestService>().InstancePerDependency();
			builder.RegisterType<FirebaseRestClientService>().As<IFirebaseRestClientService>().InstancePerDependency();
			builder.RegisterType<MailerService>().As<IMailerService>().InstancePerDependency();
			builder.RegisterType<NotificationsPersistenceService>().As<INotificationsPersistenceService>().InstancePerDependency();
			builder.RegisterType<HotelServicesConfigurationService>().As<IHotelServicesConfigurationService>().InstancePerDependency();
			builder.RegisterType<HotelLigaService>().As<IPMSService>().InstancePerDependency();

			builder.RegisterType<BookService>().As<IBookService>().InstancePerLifetimeScope();
			builder.RegisterType<ReservationService>().As<IReservationService>().InstancePerLifetimeScope();
			builder.RegisterType<PartnersService>().As<IPartnersService>().InstancePerLifetimeScope();
			builder.RegisterType<InformationService>().As<IInformationService>().InstancePerLifetimeScope();
			builder.RegisterType<StripeService>().As<IStripeService>().InstancePerLifetimeScope();
			builder.RegisterType<MealMenuService>().As<IMealMenuService>().InstancePerLifetimeScope();
			builder.RegisterType<BreakfastService>().As<IBreakfastService>().InstancePerLifetimeScope();
			builder.RegisterType<HotelServices>().As<IHotelServices>().InstancePerLifetimeScope();
			builder.RegisterType<IdentityService>().As<IIdentityService>().InstancePerLifetimeScope();
			builder.RegisterType<ViewRenderService>().As<IViewRenderService>().InstancePerLifetimeScope();
			builder.RegisterType<SunbedService>().As<ISunbedService>().InstancePerLifetimeScope();
			builder.RegisterType<HotelShopService>().As<IHotelShopService>().InstancePerLifetimeScope();
			builder.RegisterType<BarService>().As<IBarService>().InstancePerLifetimeScope();
			builder.RegisterType<ECheckInService>().As<IECheckInService>().InstancePerLifetimeScope();
			builder.RegisterType<ComplaintsService>().As<IComplaintsService>().InstancePerLifetimeScope();
			builder.RegisterType<TabletService>().As<ITabletService>().InstancePerLifetimeScope();
			builder.RegisterType<SmartRoomService>().As<ISmartRoomService>().InstancePerLifetimeScope();
			builder.RegisterType<HotelServicesCostEvaluationService>().As<IHotelServicesCostEvaluationService>().InstancePerLifetimeScope();
		}
	}
}
