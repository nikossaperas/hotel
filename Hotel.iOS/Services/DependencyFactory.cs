using Autofac;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Interfaces.Notifications;
using Hotel.iOS.Services.Notifications;

namespace Hotel.iOS.Services
{
    public static class DependencyFactory
    {
        private static IContainer _container;

        public static void Initialize()
        {
            if (_container == null)
            {
                ContainerBuilder builder = new ContainerBuilder();

                builder.Register(c => new StaticDataHolder()).As<IStaticDataHolder>().SingleInstance();
                builder.Register(c => new FirebaseClient()).As<IFirebaseClient>().SingleInstance();
                builder.Register(c => new AlertProvider()).As<IAlertProvider>().SingleInstance();
                builder.Register(c => new MealRequestBasket()).As<IMealRequestBasket>().SingleInstance();
                builder.Register(c => new HotelShopBasket()).As<IHotelShopBasket>().SingleInstance();
                builder.Register(c => new WineRequestBasket()).As<IWineRequestBasket>().SingleInstance();
                builder.Register(c => new BreakfastRequestBasket()).As<IBreakfastRequestBasket>().SingleInstance();
                builder.Register(c => new SunbedRequestBasket()).As<ISunbedRequestBasket>().SingleInstance();
                builder.Register(c => new Account()).As<IAccount>().SingleInstance();
                builder.Register(c => new FileCache()).As<ICache>().SingleInstance();
                builder.RegisterDecorator(typeof(InMemoryCache), typeof(ICache));
                builder.Register(c => new ImagesKeysHolder()).As<IImagesKeysHolder>().SingleInstance();
                builder.Register(c => new ECheckInService()).As<IECheckInService>().SingleInstance();
                builder.Register(c => new DeviceInstallationService()).As<IDeviceInstallationService>().SingleInstance();
                builder.Register(c => new NotificationRegistrationService()).As<INotificationRegistrationService>().SingleInstance();
                builder.Register(c => new NotificationHubService()).As<INotificationService>().SingleInstance();

                _container = builder.Build();
            }
        }

        /// <summary>
        /// Resolves the type parameter T to an instance of the appropriate type.
        /// </summary>
        /// <typeparam name="T">Type of object to return</typeparam>
        public static T Resolve<T>()
        {
            T ret = default(T);

            if (_container.IsRegistered(typeof(T)))
            {
                ret = _container.Resolve<T>();
            }

            return ret;
        }
    }
}
