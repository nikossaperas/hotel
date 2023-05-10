using Hotel.iOS.Interfaces;
using Hotel.iOS.Interfaces.Notifications;

namespace Hotel.iOS.Services
{
    public static class ServicesProvider
    {
        public static IStaticDataHolder StaticDataHolder => DependencyFactory.Resolve<IStaticDataHolder>();
        public static IFirebaseClient FirebaseClient => DependencyFactory.Resolve<IFirebaseClient>();
        public static IAlertProvider AlertProvider => DependencyFactory.Resolve<IAlertProvider>();        
        public static IMealRequestBasket MealRequestBasket => DependencyFactory.Resolve<IMealRequestBasket>();
        public static IBreakfastRequestBasket BreakfastRequestBasket => DependencyFactory.Resolve<IBreakfastRequestBasket>();
        public static IWineRequestBasket WineRequestBasket => DependencyFactory.Resolve<IWineRequestBasket>();
        public static IHotelShopBasket HotelShopBasket => DependencyFactory.Resolve<IHotelShopBasket>();
        public static ISunbedRequestBasket SunbedRequestBasket => DependencyFactory.Resolve<ISunbedRequestBasket>();
        public static IImagesKeysHolder ImageKeysHolder => DependencyFactory.Resolve<IImagesKeysHolder>();
        public static IAccount Account => DependencyFactory.Resolve<IAccount>();
        public static ICache Cache => DependencyFactory.Resolve<ICache>();
        public static IECheckInService ECheckInService => DependencyFactory.Resolve<IECheckInService>();
        public static IDeviceInstallationService DeviceInstallationService => DependencyFactory.Resolve<IDeviceInstallationService>();
        public static INotificationRegistrationService NotificationRegistrationService => DependencyFactory.Resolve<INotificationRegistrationService>();
        public static INotificationService NotificationHubService => DependencyFactory.Resolve<INotificationService>();
    }
}
