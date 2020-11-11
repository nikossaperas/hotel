using System;
using System.Net;
using System.Net.Http;
using Android.App;
using Android.OS;
using Android.Runtime;
using FFImageLoading;
using FFImageLoading.Config;
using Hotel.Droid.Activities;
using Hotel.Droid.Firebase;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Unity;
using Unity.Lifetime;
using Xamarin.Android.Net;
using Xamarin.Essentials;

namespace Hotel.Droid
{
#if DEBUG
	[Application(Debuggable = true)]
#else
    [Application(Debuggable = false)]
#endif
	public class HotelApplication : Application, Application.IActivityLifecycleCallbacks
	{
		private WeakReference<Activity> currentActivityReference;

		public static HotelApplication Instance { get; set; }

		public string InstallationId { get; set; }
		public bool IsPartner { get; set; }
		public string Role { get; set; }

		private int numStarted = 0;
		public bool IsAppInBackground { get; set; }

		public HotelApplication(IntPtr handle, JniHandleOwnership ownerShip) : base(handle, ownerShip)
		{

		}

		public override void OnCreate()
		{
			base.OnCreate();

			Instance = this;

			//App center SetUp
			SetUpAppCenter();
			SetUpInstallationId();
			SetUpIsPartner();
			SetUpGlobalExceptionHandling();

			//ImagesKeyHolder singleton
			DependencyFactory.Container.RegisterType<IImageKeysHolder>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterType<IImageKeysHolder, ImagesKeysHolder>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterInstance(new ImagesKeysHolder());

			//AndroidServices client singleton
			DependencyFactory.Container.RegisterType<IAndroidServicesClient>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterType<IAndroidServicesClient, AndroidServicesClient>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterInstance(new AndroidServicesClient());

			//Firebase client singleton
			DependencyFactory.Container.RegisterType<IFirebaseClient>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterType<IFirebaseClient, FirebaseClient>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterInstance(new FirebaseClient(this));

			//MealRequest Basket
			DependencyFactory.Container.RegisterType<IMealRequestBasket>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterType<IMealRequestBasket, MealRequestBasket>(new SingletonLifetimeManager());
			DependencyFactory.Container.RegisterInstance(new MealRequestBasket());

			//Connectivity SetUp
			Connectivity.ConnectivityChanged += ConnectivityChanged;

			//FFImageLoading
			Configuration config = new FFImageLoading.Config.Configuration()
			{
				HttpHeadersTimeout = 300,
				HttpReadTimeout = 300,
				DiskCacheDuration = TimeSpan.FromDays(360d),
				TryToReadDiskCacheDurationFromHttpHeaders = false,
				ExecuteCallbacksOnUIThread = true,
				HttpClient = new HttpClient(new AndroidClientHandler()
				{
					ConnectTimeout = TimeSpan.FromMinutes(5),
					AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
				}),
			};

			ImageService.Instance.Initialize(config);

			RegisterActivityLifecycleCallbacks(this);
		}

		private void SetUpInstallationId()
		{
			this.InstallationId = AppCenter.GetInstallIdAsync().Result.ToString();
		}

		public void SetUpIsPartner()
		{
			string isPartnerString = SecureStorage.GetAsync("isPartner").Result;
			if (!string.IsNullOrEmpty(isPartnerString))
			{
				this.Role = SecureStorage.GetAsync("Role").Result;
				this.IsPartner = bool.Parse(isPartnerString);
			}
		}

		private void SetUpAppCenter()
		{
			AppCenter.Start("d64ffe86-6372-45cc-968a-fb6fd2c83adf", new[] { typeof(Crashes), typeof(Analytics) });
		}

		private void SetUpGlobalExceptionHandling()
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.UnhandledException += HandleExceptions;
		}

		private void HandleExceptions(object sender, UnhandledExceptionEventArgs e)
		{
			Crashes.TrackError((System.Exception)e.ExceptionObject);
		}

		protected override void Dispose(bool disposing)
		{
			Connectivity.ConnectivityChanged -= ConnectivityChanged;
			base.Dispose(disposing);
		}

		private void ConnectivityChanged(object sender, ConnectivityChangedEventArgs e)
		{
			AbstractActivity currentAbstractActivity = GetCurrentActivity();

			if (e.NetworkAccess != Xamarin.Essentials.NetworkAccess.Internet)
			{
				currentAbstractActivity?.LostInternetAccess();
			}

			if (e.NetworkAccess == Xamarin.Essentials.NetworkAccess.Internet)
			{
				currentAbstractActivity?.RegainedInternetAccess();
			}
		}

		public AbstractActivity GetCurrentActivity()
		{
			AbstractActivity currentAbstractActivity = null;
			if (currentActivityReference != null && currentActivityReference.TryGetTarget(out Activity currentActivity))
			{
				if (currentActivity is AbstractActivity activity)
				{
					currentAbstractActivity = activity;
				}
			}
			return currentAbstractActivity;
		}

		//Activity LifeCycle Events
		public void OnActivityCreated(Activity activity, Bundle savedInstanceState)
		{

		}

		public void OnActivityDestroyed(Activity activity)
		{

		}

		public void OnActivityPaused(Activity activity)
		{
			currentActivityReference = null;
		}

		public void OnActivityResumed(Activity activity)
		{
			currentActivityReference = new WeakReference<Activity>(activity);
		}

		public void OnActivitySaveInstanceState(Activity activity, Bundle outState)
		{

		}

		//Detecting when the app is on background or foreground
		//https://stackoverflow.com/questions/4414171/how-to-detect-when-an-android-app-goes-to-the-background-and-come-back-to-the-fo
		public void OnActivityStarted(Activity activity)
		{
			if (numStarted == 0)
			{
				// app went to foreground
				IsAppInBackground = false;
				ServicesProvider.AndroidServicesClient.StartServices();
				//Resume pending image loading requests
				ImageService.Instance.SetExitTasksEarly(false);
			}
			numStarted++;
		}

		public void OnActivityStopped(Activity activity)
		{
			numStarted--;

			if (numStarted == 0)
			{
				// app went to background
				IsAppInBackground = true;
				ServicesProvider.AndroidServicesClient.StopServices();
				//Stop pending image loading requests
				ImageService.Instance.SetExitTasksEarly(true);
			}
		}

		public void ShowMessageForInProgressTransferRequest(string message, Type type)
		{
			if (IsAppInBackground) { return; }

			this.currentActivityReference.TryGetTarget(out Activity currentActivity);
			if (currentActivity != null && currentActivity.GetType() != type)
			{
				//if (currentActivity is TransferRequestActivity transferRequestActivity)
				//{
				//	transferRequestActivity.ResetTransferRequestFragment();
				//}
				//else
				//{
				//	(currentActivity as AbstractActivity)?.ShowAlertMessage(message);
				//}
			}
		}
	}
}