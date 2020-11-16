using Unity;

namespace Hotel.Droid.Helpers
{
	public static class DependencyFactory
	{
		public static IUnityContainer Container { get; private set; }

		static DependencyFactory()
		{
			Container = new UnityContainer();
		}
	
		public static T Resolve<T>()
		{
			T ret = default(T);

			if (Container.IsRegistered(typeof(T)))
			{
				ret = Container.Resolve<T>();
			}

			return ret;
		}
	}
}