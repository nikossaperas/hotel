namespace IlianthosHouses.Helpers
{
    public static class ServicesProvider
    {
        public static IStaticDataHolder StaticDataHolder => DependencyFactory.Resolve<IStaticDataHolder>();
        public static IFirebaseClient FirebaseClient => DependencyFactory.Resolve<IFirebaseClient>();
        public static IAlertProvider AlertProvider => DependencyFactory.Resolve<IAlertProvider>();
        public static IServicesClient ServicesClient => DependencyFactory.Resolve<IServicesClient>();
        public static IMealRequestBasket MealRequestBasket => DependencyFactory.Resolve<IMealRequestBasket>();
    }
}
