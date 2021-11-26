using System;
using System.Reactive.Concurrency;
using System.Reactive.Subjects;
using System.Reactive.Linq;
using UIKit;
using Xamarin.Essentials;
using System.Threading;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using Hotel.iOS.Interfaces;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class AbstractViewController : UIViewController,IDisposableViewController
    {
        private UIAlertController _connectivityAlertController;
        private Subject<object> _timerSubject;
        private IDisposable _timerSubscription;
        private UIAlertController _notificationAlertController;
        
        public AbstractViewController(IntPtr handle) : base(handle)
        {
            
        }
        
        public override void ViewDidLoad()
        {
	        Initialize();
			base.ViewDidLoad();
        }
        
        private void Initialize()
        {
            this._connectivityAlertController = this._connectivityAlertController ?? UIAlertController.Create(Constants.HotelName, string.Empty, UIAlertControllerStyle.ActionSheet);
            this._timerSubject = this._timerSubject ?? new Subject<object>();
        }

        public virtual void DeActivated()
        {
            _notificationAlertController?.DismissViewController(false, null);
            _notificationAlertController = null;
        }

        public virtual void Activated()
        {

        }

        public virtual void DisposeSubscriptions()
        {            
            Connectivity.ConnectivityChanged -= ConnectivityChanged;
            this._timerSubscription?.Dispose();
        }

        public virtual void BindSubscriptions()
        {
            Initialize();

            Connectivity.ConnectivityChanged += ConnectivityChanged;

			this._timerSubscription = this._timerSubject.AsObservable()
		        .Select(_ => Observable.Timer(TimeSpan.FromSeconds(4)))
		        .Switch()
		        .SubscribeOn(TaskPoolScheduler.Default)
		        .ObserveOn(SynchronizationContext.Current)
		        .Subscribe(_ => {
			        this._connectivityAlertController.DismissViewController(animated: true, completionHandler: null);
		        });
		}
        		
        protected override void Dispose(bool disposing)
        {
	        this._timerSubject?.Dispose();
	        this._timerSubject = null;

	        this._connectivityAlertController?.Dispose();
	        this._connectivityAlertController = null;

			base.Dispose(disposing);
        }

        private void ConnectivityChanged(object sender, ConnectivityChangedEventArgs e)
        {
            if (e.NetworkAccess != NetworkAccess.Internet)
            {
                this.LostInternetAccess();
            }

            if (e.NetworkAccess == NetworkAccess.Internet)
            {
                this.RegainedInternetAccess();
            }
        }

        private void LostInternetAccess()
        {
            this._connectivityAlertController.Message = "Internet Access Lost!";            
            if (!this._connectivityAlertController.IsBeingPresented)
            {
                PresentViewController(this._connectivityAlertController,animated: true, completionHandler: null);
            }
			//Resetting-Start the timer
			this._timerSubject?.OnNext(new object());
        }
		
        private void RegainedInternetAccess()
        {
            this._connectivityAlertController.Message = "Internet Access Reestablished!";
            if (!this._connectivityAlertController.IsBeingPresented)
            {
                PresentViewController(this._connectivityAlertController, animated: true, completionHandler: null);
            }
            //Resetting-Start the timer
            this._timerSubject?.OnNext(new object());
        }

        public void PresentNotification(NotificationBase notification)
        {
            _notificationAlertController?.DismissViewController(false, null);
            _notificationAlertController = null;

            //Create Alert
            _notificationAlertController = UIAlertController.Create("Notification", notification.Message, UIAlertControllerStyle.Alert);

            bool eventNotification = notification is EventNotification;
            bool weatherNotification = notification is WeatherNotification;
            bool requestedServiceNotification = notification is ServiceRequestNotification;
            bool welcomeNotification = notification is WelcomeNotification;
            bool goodbyeNotification = notification is GoodbyeNotification;
            bool didyouKnowNotification = notification is DidYouKnowNotification;

            if (eventNotification)
            {
                if (notification.ApplicationIsRunning)
                {
                    _notificationAlertController.AddAction(UIAlertAction.Create("Details", UIAlertActionStyle.Default, alert => {

                        _notificationAlertController?.DismissViewController(false, null);
                        _notificationAlertController = null;

                        var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                        var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.EventViewController.ToString());

                        if (!(targetViewController is EventViewController eventViewController))
                            return;

                        var eventNotificationObject = notification as EventNotification;
                        if (eventNotificationObject == null)
                            return;

                        eventViewController.EventId = eventNotificationObject.Id;

                        (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

                    }));

                    _notificationAlertController.AddAction(UIAlertAction.Create("Cancel", UIAlertActionStyle.Default, alert => {
                        _notificationAlertController?.DismissViewController(true, null);
                        _notificationAlertController = null;
                    }));
                }
                else
                {
                    var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.EventViewController.ToString());

                    if (!(targetViewController is EventViewController eventViewController))
                        return;

                    var eventNotificationObject = notification as EventNotification;
                    if (eventNotificationObject == null)
                        return;

                    eventViewController.EventId = eventNotificationObject.Id;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }                   
            }
            else if (weatherNotification)
            {
                if (notification.ApplicationIsRunning)
                {
                    _notificationAlertController.AddAction(UIAlertAction.Create("Details", UIAlertActionStyle.Default, alert => {

                        _notificationAlertController?.DismissViewController(false, null);
                        _notificationAlertController = null;

                        var currentNavigationController = UIHelpers.GetCurrentNavigationController();

                        var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.WhetherNotificationUIViewController.ToString());

                        if (!(targetViewController is WhetherNotificationUIViewController weatherNotificationViewController))
                            return;

                        var weatherNotificationObject = notification as WeatherNotification;

                        if (weatherNotificationObject == null)
                            return;

                        weatherNotificationViewController.NotificationMessage = weatherNotificationObject.Message;
                        weatherNotificationViewController.NotificationId = weatherNotificationObject.Id;
                        weatherNotificationViewController.NotificationData = weatherNotificationObject.Data;

                        (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

                    }));

                    _notificationAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, alert => {
                        _notificationAlertController?.DismissViewController(true, null);
                        _notificationAlertController = null;
                    }));

                    PresentViewController(_notificationAlertController, true, null);
                }
                else
                {
                    var currentNavigationController = UIHelpers.GetCurrentNavigationController();

                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.WhetherNotificationUIViewController.ToString());

                    if (!(targetViewController is WhetherNotificationUIViewController weatherNotificationViewController))
                        return;

                    var weatherNotificationObject = notification as WeatherNotification;

                    if (weatherNotificationObject == null)
                        return;

                    weatherNotificationViewController.NotificationMessage = weatherNotificationObject.Message;
                    weatherNotificationViewController.NotificationId = weatherNotificationObject.Id;
                    weatherNotificationViewController.NotificationData = weatherNotificationObject.Data;

                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }           
            else if (requestedServiceNotification)
            {
                if (notification.ApplicationIsRunning)
                {
                    _notificationAlertController.AddAction(UIAlertAction.Create("Details", UIAlertActionStyle.Default, alert => {

                        _notificationAlertController?.DismissViewController(false, null);
                        _notificationAlertController = null;

                        var currentNavigationController = UIHelpers.GetCurrentNavigationController();

                        var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ServiceRequestNotificationViewController.ToString());

                        if (!(targetViewController is ServiceRequestNotificationViewController serviceRequestNotificationViewController))
                            return;

                        var requestedServiceNotificationObject = notification as ServiceRequestNotification;

                        if (requestedServiceNotificationObject == null)
                            return;

                        serviceRequestNotificationViewController.NotificationMessage = requestedServiceNotificationObject.Message;
                        serviceRequestNotificationViewController.NotificationId = requestedServiceNotificationObject.Id;
                        serviceRequestNotificationViewController.NotificationData = requestedServiceNotificationObject.Data;

                        (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

                    }));

                    _notificationAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, alert => {
                        _notificationAlertController?.DismissViewController(true, null);
                        _notificationAlertController = null;
                    }));

                    PresentViewController(_notificationAlertController, true, null);
                }
                else
                {
                    var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.ServiceRequestNotificationViewController.ToString());

                    if (!(targetViewController is ServiceRequestNotificationViewController serviceRequestNotificationViewController))
                        return;

                    var requestedServiceNotificationObject = notification as ServiceRequestNotification;

                    if (requestedServiceNotificationObject == null)
                        return;

                    serviceRequestNotificationViewController.NotificationMessage = requestedServiceNotificationObject.Message;
                    serviceRequestNotificationViewController.NotificationId = requestedServiceNotificationObject.Id;
                    serviceRequestNotificationViewController.NotificationData = requestedServiceNotificationObject.Data;

                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
            else if (welcomeNotification)
            {
                if (notification.ApplicationIsRunning)
                {
                    _notificationAlertController.AddAction(UIAlertAction.Create("Details", UIAlertActionStyle.Default, alert => {

                        _notificationAlertController?.DismissViewController(false, null);
                        _notificationAlertController = null;

                        var currentNavigationController = UIHelpers.GetCurrentNavigationController();

                        var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BasicNotificationViewController.ToString());

                        if (!(targetViewController is BasicNotificationViewController basicNotificationViewController))
                            return;

                        var welcomeNotificationObject = notification as WelcomeNotification;

                        if (welcomeNotificationObject == null)
                            return;

                        basicNotificationViewController.NotiifcationType = Enums.NotificationType.Welcome;

                        (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

                    }));

                    _notificationAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, alert => {
                        _notificationAlertController?.DismissViewController(true, null);
                        _notificationAlertController = null;
                    }));

                    PresentViewController(_notificationAlertController, true, null);
                }
                else
                {
                    var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BasicNotificationViewController.ToString());

                    if (!(targetViewController is BasicNotificationViewController basicNotificationViewController))
                        return;

                    var welcomeNotificationObject = notification as WelcomeNotification;

                    if (welcomeNotificationObject == null)
                        return;

                    basicNotificationViewController.NotiifcationType = Enums.NotificationType.Welcome;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
            else if (goodbyeNotification)
            {
                if (notification.ApplicationIsRunning)
                {
                    _notificationAlertController.AddAction(UIAlertAction.Create("Details", UIAlertActionStyle.Default, alert => {

                        _notificationAlertController?.DismissViewController(false, null);
                        _notificationAlertController = null;

                        var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                        var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BasicNotificationViewController.ToString());

                        if (!(targetViewController is BasicNotificationViewController basicNotificationViewController))
                            return;

                        var goodbyeNotificationObject = notification as GoodbyeNotification;

                        if (goodbyeNotificationObject == null)
                            return;

                        basicNotificationViewController.NotiifcationType = Enums.NotificationType.Goodbye;
                        (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

                    }));

                    _notificationAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, alert => {
                        _notificationAlertController?.DismissViewController(true, null);
                        _notificationAlertController = null;
                    }));

                    PresentViewController(_notificationAlertController, true, null);
                }
                else
                {
                    var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BasicNotificationViewController.ToString());
                    if (!(targetViewController is BasicNotificationViewController basicNotificationViewController))
                        return;

                    var goodbyeNotificationObject = notification as GoodbyeNotification;

                    if (goodbyeNotificationObject == null)
                        return;

                    basicNotificationViewController.NotiifcationType = Enums.NotificationType.Goodbye;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
            else if (didyouKnowNotification)
            {
                if (notification.ApplicationIsRunning)
                {
                    _notificationAlertController.AddAction(UIAlertAction.Create("Details", UIAlertActionStyle.Default, alert => {

                        _notificationAlertController?.DismissViewController(false, null);
                        _notificationAlertController = null;

                        var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                        var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BasicNotificationViewController.ToString());

                        if (!(targetViewController is BasicNotificationViewController basicNotificationViewController))
                            return;

                        var didYouKnowNotificationObject = notification as DidYouKnowNotification;

                        if (didYouKnowNotificationObject == null)
                            return;

                        basicNotificationViewController.NotiifcationType = Enums.NotificationType.DidYouKnow;
                        (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);

                    }));

                    _notificationAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, alert => {
                        _notificationAlertController?.DismissViewController(true, null);
                        _notificationAlertController = null;
                    }));

                    PresentViewController(_notificationAlertController, true, null);
                }
                else
                {
                    var currentNavigationController = UIHelpers.GetCurrentNavigationController();
                    var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.BasicNotificationViewController.ToString());
                    if (!(targetViewController is BasicNotificationViewController basicNotificationViewController))
                        return;

                    var didYouKnowNotificationObject = notification as DidYouKnowNotification;

                    if (didYouKnowNotificationObject == null)
                        return;

                    basicNotificationViewController.NotiifcationType = Enums.NotificationType.DidYouKnow;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
        }
    }
}

