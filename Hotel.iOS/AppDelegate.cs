using System;
using Foundation;
using UIKit;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Microsoft.AppCenter;
using Hotel.iOS.Helpers;
using System.Net.Http;
using System.Threading.Tasks;
using Plugin.Geolocator;
//using WindowsAzure.Messaging;
using UserNotifications;
using TTGSnackBar;
using Hotel.iOS.Models;
using Hotel.iOS.Services;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Helpers;
using System.IO;
using System.Security.Policy;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;


namespace Hotel.iOS
{
    // The UIApplicationDelegate for the application. This class is responsible for launching the
    // User Interface of the application, as well as listening (and optionally responding) to application events from iOS.
    [Register("AppDelegate")]
    public class AppDelegate : UIApplicationDelegate
    {
        //private SBNotificationHub Hub { get; set; }

        public string InstallationId { get; set; }

        public override UIWindow Window
        {
            get;
            set;
        }

        public Action ECheckInDocumentsBackgroundSessionCompletionHandler;

        public override void HandleEventsForBackgroundUrl(UIApplication application, string sessionIdentifier, Action completionHandler)
        {
            this.ECheckInDocumentsBackgroundSessionCompletionHandler = completionHandler;
        }

        public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
        {
            //TODO: Verify this for initializing Essentials
            //https://learn.microsoft.com/en-us/dotnet/maui/migration/native-essentials?tabs=ios

            // Override point for customization after application launch.
            // If not required for your application you can safely delete this method

            //App center SetUp
            SetUpAppCenter();

            SetUpInstallationId();

            DependencyFactory.Initialize();

            //FFImageLoading
            HttpClient httpClient = new HttpClient(new NSUrlSessionHandler());
            httpClient.Timeout = TimeSpan.FromMinutes(10);

            //Configuration config = new Configuration
            //{
            //    HttpHeadersTimeout = 300,
            //    HttpReadTimeout = 300,
            //    DiskCacheDuration = TimeSpan.FromDays(360d),
            //    TryToReadDiskCacheDurationFromHttpHeaders = false,
            //    HttpClient = httpClient,
            //    ExecuteCallbacksOnUIThread = true,
            //    ClearMemoryCacheOnOutOfMemory = true
            //};

            //ImageService.Instance.Initialize(config);

            SetUpGeolocation();

            SetUpNotifications();

            SetUpGlobalExceptionHandling();

            CheckLaunchComesFromNotification(launchOptions);

            return true;
        }

        private void SetUpGlobalExceptionHandling()
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                Crashes.TrackError(new Exception("Global Exception", ex));
            }
        }

        private void CheckLaunchComesFromNotification(NSDictionary launchOptions)
        {
            //Results to true when app launches from a notification
            if (launchOptions != null && launchOptions.ContainsKey(UIApplication.LaunchOptionsRemoteNotificationKey) && (launchOptions[UIApplication.LaunchOptionsRemoteNotificationKey] != null))
            {
                //Analytics.TrackEvent("Notification came and the app was closed");

                NotificationBase notification = null;

                NSDictionary options = launchOptions[UIApplication.LaunchOptionsRemoteNotificationKey] as NSDictionary;

                if (null != options && options.ContainsKey(new NSString("aps")))
                {
                    notification = ParseNotification(options, appIsRunning: false);
                }

                if (notification != null)
                {
                    ServicesProvider.StaticDataHolder.AddStaticObject("Notification", notification);
                }
            }
        }

        private NotificationBase ParseNotification(NSDictionary options, bool appIsRunning)
        {
            string message = string.Empty;
            string eventId = string.Empty;
            string data = string.Empty;

            NSDictionary aps = options.ObjectForKey(new NSString("aps")) as NSDictionary;
            //Extract the alert, the event id and the data	
            if (aps.ContainsKey(new NSString("alert")))
            {
                message = (aps[new NSString("alert")] as NSString).ToString();
            }
            if (aps.ContainsKey(new NSString("eventId")))
            {
                eventId = (aps[new NSString("eventId")] as NSNumber).ToString();
            }
            if (aps.ContainsKey(new NSString("data")))
            {
                data = (aps[new NSString("data")] as NSString).ToString();
            }

            NotificationBase notification = null;

            if (int.TryParse(eventId, out int id) && id != (int)Enums.NotificationType.RequestedService)
            {
                //Other than zero(positive is for events - negative is for other notifications(Welcome/Goodbye/Weather)
                if (id > 0)
                {
                    notification = new EventNotification { Message = message, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.Weather)
                {
                    notification = new WeatherNotification { Message = message, Data = data, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.RequestedServiceStatusUpdate)
                {
                    notification = new ServiceRequestNotification { Message = message, Data = data, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.Welcome)
                {
                    notification = new WelcomeNotification { Message = iOSConstants.WelcomeNotificationText, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.Goodbye)
                {
                    notification = new GoodbyeNotification { Message = iOSConstants.GoodbyeNotificationText, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.DidYouKnow)
                {
                    notification = new DidYouKnowNotification { Message = iOSConstants.DidYouKnowNotificationText, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.ECheckIn)
                {
                    notification = new ECheckInNotification { Message = iOSConstants.ECheckInDocuments, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.ComplaintReply)
                {
                    notification = new ComplaintReplyNotification { Message = message, Id = eventId };
                }
                else if (id == (int)Enums.NotificationType.SwimmingPoolInfo)
                {
                    notification = new SwimmingPoolInfoNotification { Message = iOSConstants.SwimmingPoolInfoText, Id = eventId };
                }
            }

            if (notification != null)
                notification.ApplicationIsRunning = appIsRunning;

            return notification;
        }

        private void SetUpNotifications()
        {
            //https://stackoverflow.com/questions/69121716/shiny-notificationdelegate-onreceived-not-being-called-on-ios

            //Use Plugin.AzureNotificationhubs
            //https://github.com/CrossGeeks/AzurePushNotificationPlugin

            //Use Shiny https://github.com/shinyorg/shiny


            //https://allanritchie.com/posts/shiny20
            //https://stackoverflow.com/questions/69121716/shiny-notificationdelegate-onreceived-not-being-called-on-ios
            //https://github.com/orgs/shinyorg/discussions/1194

            //GitHub: https://github.com/shinyorg/Shiny
            //Samples: https://samples.shinylib.net
            //Docs: https://shinylib.net
            //Blog: https://allanritchie.com
            //Discussions: https://github.com/shinyorg/shiny/discussions

            if (UIDevice.CurrentDevice.CheckSystemVersion(10, 0))
            {
                UNUserNotificationCenter.Current.RequestAuthorization(UNAuthorizationOptions.Alert | UNAuthorizationOptions.Badge | UNAuthorizationOptions.Sound,
                                                                        (granted, error) =>
                                                                        {
                                                                            if (granted)
                                                                                MainThread.BeginInvokeOnMainThread(UIApplication.SharedApplication.RegisterForRemoteNotifications);
                                                                        });
            }
            else if (UIDevice.CurrentDevice.CheckSystemVersion(8, 0))
            {
                var pushSettings = UIUserNotificationSettings.GetSettingsForTypes(
                        UIUserNotificationType.Alert | UIUserNotificationType.Badge | UIUserNotificationType.Sound,
                        new NSSet());

                UIApplication.SharedApplication.RegisterUserNotificationSettings(pushSettings);
                UIApplication.SharedApplication.RegisterForRemoteNotifications();
            }
            else
            {
                UIRemoteNotificationType notificationTypes = UIRemoteNotificationType.Alert | UIRemoteNotificationType.Badge | UIRemoteNotificationType.Sound;
                UIApplication.SharedApplication.RegisterForRemoteNotificationTypes(notificationTypes);
            }
        }

        public override void RegisteredForRemoteNotifications(UIApplication application, NSData deviceToken)
        {
            try
            {
                Task.Run(async () => {

                    string token = iOSUtils.ToHexString(deviceToken);

                    ServicesProvider.DeviceInstallationService.Token = token;

                    string installationId = (await AppCenter.GetInstallIdAsync()).ToString();

                    await ServicesProvider.NotificationRegistrationService.RegisterDeviceAsync(new string[] { installationId });

                    await ServicesProvider.NotificationRegistrationService.RefreshRegistrationAsync();

                });

                
                //Hub = new SBNotificationHub(Urls.GetAzureNotificationHubUrl(), Constants.AzureNotificationHubPath);

                //Hub.UnregisterAll(deviceToken, (error) =>
                //{
                //    if (error != null)
                //    {
                //        Crashes.TrackError(new Exception($"Error calling Unregister: {error}"));
                //        return;
                //    }

                //    NSSet tags = new NSSet(installationId);
                //    Hub.RegisterNativeAsync(deviceToken, tags);
                //});
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        //public override void ReceivedRemoteNotification(UIApplication application, NSDictionary userInfo)
        //{
        //Raised when notification comes and the app is open            
        //Analytics.TrackEvent("Notification came and the app was open");
        //ProcessNotification(userInfo, false);
        //}

        //https://github.com/MicrosoftDocs/azure-docs/issues/58976 //Udpate .net7: seems to be working without the export attribute
        [Export("application:didReceiveRemoteNotification:fetchCompletionHandler:")]
        public override void DidReceiveRemoteNotification(UIApplication application, NSDictionary userInfo, Action<UIBackgroundFetchResult> completionHandler)
        {
            //Notification came and the app is open or closed

            //if the app is open
            if (UIApplication.SharedApplication.ApplicationState == UIApplicationState.Active)
            {
                //Analytics.TrackEvent("Notification came and the app was open");
                ProcessNotification(userInfo, false);
            }
        }

        [Export("application:didFailToRegisterForRemoteNotificationsWithError:")]
        public override void FailedToRegisterForRemoteNotifications(UIApplication application, NSError error)
        {
            Crashes.TrackError(new Exception(error.Description));
        }

        void ProcessNotification(NSDictionary options, bool fromFinishedLaunching)
        {
            // Check to see if the dictionary has the aps key.  This is the notification payload you would have sent
            if (null != options && options.ContainsKey(new NSString("aps")))
            {
                //If this came from the ReceivedRemoteNotification while the app was running,
                // we of course need to manually process things like the sound, badge, and alert.
                bool appIsRunning = !fromFinishedLaunching;
                if (appIsRunning)
                {
                    var notification = ParseNotification(options, appIsRunning: true);

                    //Manually show an alert
                    if (notification != null)
                    {
                        var currentViewController = UIHelpers.GetCurrentViewController();
                        if (currentViewController is AbstractViewController currentAbstractViewController)
                        {
                            currentAbstractViewController.PresentNotification(notification);
                        }
                        //If an AlertViewController is visible show snackbar 
                        else if (!string.IsNullOrEmpty(notification.Message))
                        {
                            var notificationSnackBar = new TTGSnackbar(notification.Message)
                            {
                                BackgroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(255f, 255f, 245f)),
                                MessageTextColor = UIColor.Black,
                                MessageTextAlign = UITextAlignment.Center,
                                Duration = TimeSpan.FromSeconds(5),
                                AnimationType = TTGSnackbarAnimationType.FadeInFadeOut,
                                BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                            };

                            notificationSnackBar.Show();
                        }
                        else
                        {
                            Analytics.TrackEvent($"ProcessNotification - Current Contrller is not Abstract View controller and Notification Message is null or empty");
                        }
                    }
                    else
                    {
                        Analytics.TrackEvent($"ProcessNotification - Notification is null!");
                    }
                }
            }
            else
            {
                Analytics.TrackEvent("ProcessNotification - aps Key is null");
            }
        }

        private void SetUpGeolocation()
        {
            try
            {
                var geolocator = CrossGeolocator.Current;
                var isLocationAvailable = geolocator?.IsGeolocationAvailable;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public override void OnResignActivation(UIApplication application)
        {
            // Invoked when the application is about to move from active to inactive state.
            // This can occur for certain types of temporary interruptions (such as an incoming phone call or SMS message)
            // or when the user quits the application and it begins the transition to the background state.
            // Games should use this method to pause the game.
            //ImageService.Instance.SetExitTasksEarly(true);
            DeActivated();
        }

        public override void DidEnterBackground(UIApplication application)
        {
            // Use this method to release shared resources, save user data, invalidate timers and store the application state.
            // If your application supports background exection this method is called instead of WillTerminate when the user quits.

            //Closing the keyboard when app goes to background
            this.Window.EndEditing(true);
        }

        public override void WillEnterForeground(UIApplication application)
        {
            // Called as part of the transiton from background to active state.
            // Here you can undo many of the changes made on entering the background.
        }

        public override void OnActivated(UIApplication application)
        {
            // Restart any tasks that were paused (or not yet started) while the application was inactive.
            // If the application was previously in the background, optionally refresh the user interface.
            //ImageService.Instance.SetExitTasksEarly(false);
            Activated();
            RetryECheckInDocumentsUpload();
        }

        public override void WillTerminate(UIApplication application)
        {
            // Called when the application is about to terminate. Save data, if needed. See also DidEnterBackground.
        }

        public override void ReceiveMemoryWarning(UIApplication application)
        {
            _ = Task.Run(async () =>
            {
                //await ImageService.Instance.InvalidateCacheAsync(FFImageLoading.Cache.CacheType.Memory);
            });
        }

        private void SetUpAppCenter()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                AppCenter.Start("5f255914-8c24-4302-b67a-84d0d9d62669", new[] { typeof(Crashes), typeof(Analytics) });
            });
        }

        private void SetUpInstallationId()
        {
            Task.Run(async () =>
            {
                try
                {
                    var installationIdGuid = await AppCenter.GetInstallIdAsync();
                    this.InstallationId = installationIdGuid.ToString();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        private void Activated()
        {
            var topViewController = UIHelpers.FindTopViewController(UIHelpers.FindPresentedViewController());

            if (topViewController is IDisposableViewController topAbstractViewController)
            {
                topAbstractViewController.Activated();
            }
        }

        private void DeActivated()
        {
            var topViewController = UIHelpers.FindTopViewController(UIHelpers.FindPresentedViewController());

            if (topViewController is IDisposableViewController topAbstractViewController)
            {
                topAbstractViewController.DeActivated();
            }

            ServicesProvider.AlertProvider?.Dismiss();
        }

        private void RetryECheckInDocumentsUpload()
        {
            Task.Run(async () => {

                string localpath = Path.Combine(FileSystem.CacheDirectory, "tempfile.txt");
                string body = File.ReadAllText(localpath);

                if (string.IsNullOrEmpty(body))
                    return;

                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

                string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

                if (string.IsNullOrEmpty(serverAPIToken) || string.IsNullOrEmpty(firebaseUserToken))
                    return;

                ECheckInSubmitViewController.StartUploadingProcess(serverAPIToken, firebaseUserToken, body);

            });
        }
    }
}



