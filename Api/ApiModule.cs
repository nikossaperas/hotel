using System.Collections.Generic;
using Api.Interfaces;
using Api.Services.Book;
using Api.Services.Events;
using Api.Services.Files;
using Api.Services.Firebase;
using Api.Services.HttpRequest;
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

namespace Api
{
	public class ApiModule : Autofac.Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<QuartzScheduleService>().As<IQuartzScheduleService>().SingleInstance();
			builder.RegisterType<FileService>().As<IFileService>().SingleInstance();
			builder.RegisterType<MealMenuCache>().As<IInMemoryCache<MealMenu>>().SingleInstance();
			builder.RegisterType<InformationItemsCache>().As<IInMemoryCache<List<InformationItem>>>().SingleInstance();
			builder.RegisterType<FirebaseAuthService>().As<IFirebaseAuthService>().SingleInstance();
			builder.RegisterType<KeyGenerator>().As<IKeyGenerator>().SingleInstance();
			builder.RegisterType<CustomJobFactory>().As<ICustomJobFactory>().SingleInstance();

			builder.RegisterType<EventsService>().As<IEventsService>().InstancePerDependency();
			builder.RegisterType<AzureNotificationsService>().As<IAzureNotificationsService>().InstancePerDependency();
			builder.RegisterType<WeatherService>().As<IWeatherService>().InstancePerDependency();
			builder.RegisterType<PollyService>().As<IPollyService>().InstancePerDependency();
			builder.RegisterType<HttpRequestService>().As<IHttpRequestService>().InstancePerDependency();
			builder.RegisterType<FirebaseRestClientService>().As<IFirebaseRestClientService>().InstancePerDependency();
			builder.RegisterType<MailerService>().As<IMailerService>().InstancePerDependency();
			builder.RegisterType<NotificationsService>().As<INotificationsService>().InstancePerDependency();

			builder.RegisterType<BookService>().As<IBookService>().InstancePerLifetimeScope();
			builder.RegisterType<ImageService>().As<IImageService>().InstancePerLifetimeScope();
			builder.RegisterType<ReservationService>().As<IReservationService>().InstancePerLifetimeScope();
			builder.RegisterType<PartnersService>().As<IPartnersService>().InstancePerLifetimeScope();
			builder.RegisterType<InformationService>().As<IInformationService>().InstancePerLifetimeScope();
			builder.RegisterType<StripeService>().As<IStripeService>().InstancePerLifetimeScope();
			builder.RegisterType<MealMenuService>().As<IMealMenuService>().InstancePerLifetimeScope();
		}
	}
}
