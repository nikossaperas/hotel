using Hotel.Integrated.Droid.Interfaces;

namespace Hotel.Integrated.Droid.Services
{
    public static class ServicesProvider
    {
        public static IStaticDataHolder StaticDataHolder => DependencyFactory.Resolve<IStaticDataHolder>();

        public static IFirebaseClient FirebaseClient => DependencyFactory.Resolve<IFirebaseClient>();

        public static IAndroidServicesClient AndroidServicesClient => DependencyFactory.Resolve<IAndroidServicesClient>();

        public static IMealRequestBasket MealRequestBasket => DependencyFactory.Resolve<IMealRequestBasket>();

        public static IWineRequestBasket WineRequestBasket => DependencyFactory.Resolve<IWineRequestBasket>();

        public static IBreakfastRequestBasket BreakfastRequestBasket => DependencyFactory.Resolve<IBreakfastRequestBasket>();

        public static ISunbedRequestBasket SunbedRequestBasket => DependencyFactory.Resolve<ISunbedRequestBasket>();

        public static IHotelShopBasket HotelShopBasket => DependencyFactory.Resolve<IHotelShopBasket>();

        public static IImagesKeysHolder ImageKeysHolder => DependencyFactory.Resolve<IImagesKeysHolder>();

        public static IAccount Account => DependencyFactory.Resolve<IAccount>();

        public static IGooglePlayInstallReferrerService GooglePlayInstallReferrerService => DependencyFactory.Resolve<IGooglePlayInstallReferrerService>();

        public static ICache Cache => DependencyFactory.Resolve<ICache>();

         public static IECheckInService ECheckInService => DependencyFactory.Resolve<IECheckInService>();
    }
}