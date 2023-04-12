using System;
using UIKit;
using Xamarin.Essentials;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using Hotel.iOS.Interfaces;
using Framework.Common;
//using TTGSnackBar;

namespace Hotel.iOS
{
    public partial class AbstractViewController : UIViewController,IDisposableViewController
    {
        private UIAlertController _notificationAlertController;
        //private TTGSnackbar networkMessageSnackbar;

        public AbstractViewController(IntPtr handle) : base(handle)
        {
            
        }
        
        public override void ViewDidLoad()
        {
	       
			base.ViewDidLoad();
        }

        public virtual void DeActivated()
        {
             
        }

        public virtual void Activated()
        {

        }

        public virtual void DisposeSubscriptions()
        {            
            Connectivity.ConnectivityChanged -= ConnectivityChanged;

            //this.networkMessageSnackbar?.Dismiss();          
        }

        public virtual void BindSubscriptions()
        {
            Connectivity.ConnectivityChanged -= ConnectivityChanged;
            Connectivity.ConnectivityChanged += ConnectivityChanged;			
		}
        		
        protected override void Dispose(bool disposing)
        {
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
            //this.networkMessageSnackbar?.Dismiss();
            //this.networkMessageSnackbar = new TTGSnackbar("Internet Access Lost!")
            //{
            //    BackgroundColor = UIColor.FromCGColor(UIHelpers.GetPrimaryRedColor()),
            //    MessageTextColor = UIColor.White,
            //    MessageTextAlign = UITextAlignment.Center,
            //    Duration = TimeSpan.FromSeconds(5),
            //    AnimationType = TTGSnackbarAnimationType.FadeInFadeOut,
            //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
            //};

            //this.networkMessageSnackbar.Show();		
        }

        public virtual void RegainedInternetAccessAction()
        {

        }

        private void RegainedInternetAccess()
        {
            //this.networkMessageSnackbar?.Dismiss();
            //this.networkMessageSnackbar = new TTGSnackbar("Internet Access Reestablished!")
            //{
            //    BackgroundColor = UIColor.FromCGColor(UIHelpers.GetGreenColor()),
            //    MessageTextColor = UIColor.White,
            //    MessageTextAlign = UITextAlignment.Center,
            //    Duration = TimeSpan.FromSeconds(5),
            //    AnimationType = TTGSnackbarAnimationType.FadeInFadeOut,
            //    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
            //};

            //this.networkMessageSnackbar.Show();

            RegainedInternetAccessAction();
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
            bool eCheckInNotification = notification is ECheckInNotification;
            bool complaintReplynotification = notification is ComplaintReplyNotification;
            bool swimmingPoolInfoNotification = notification is SwimmingPoolInfoNotification;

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

                        basicNotificationViewController.NotificationType = Enums.NotificationType.Welcome;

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

                    basicNotificationViewController.NotificationType = Enums.NotificationType.Welcome;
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

                        basicNotificationViewController.NotificationType = Enums.NotificationType.Goodbye;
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

                    basicNotificationViewController.NotificationType = Enums.NotificationType.Goodbye;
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

                        basicNotificationViewController.NotificationType = Enums.NotificationType.DidYouKnow;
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

                    basicNotificationViewController.NotificationType = Enums.NotificationType.DidYouKnow;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
            else if (eCheckInNotification)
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

                        var eCheckInNotificationObject = notification as ECheckInNotification;

                        if (eCheckInNotificationObject == null)
                            return;

                        basicNotificationViewController.NotificationType = Enums.NotificationType.ECheckIn;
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

                    var eCheckInNotificationObject = notification as ECheckInNotification;

                    if (eCheckInNotificationObject == null)
                        return;

                    basicNotificationViewController.NotificationType = Enums.NotificationType.ECheckIn;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
            else if (complaintReplynotification)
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

                        var complaintReplyNotificationObject = notification as ComplaintReplyNotification;

                        if (complaintReplyNotificationObject == null)
                            return;

                        basicNotificationViewController.NotificationType = Enums.NotificationType.ComplaintReply;
                        basicNotificationViewController.Message = complaintReplyNotificationObject.Message;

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

                    var complaintReplyNotificationObject = notification as ComplaintReplyNotification;

                    if (complaintReplyNotificationObject == null)
                        return;

                    basicNotificationViewController.NotificationType = Enums.NotificationType.ComplaintReply;
                    basicNotificationViewController.Message = complaintReplyNotificationObject.Message;

                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
            else if (swimmingPoolInfoNotification)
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

                        var swimmingPoolInfoNotificationObject = notification as SwimmingPoolInfoNotification;

                        if (swimmingPoolInfoNotificationObject == null)
                            return;

                        basicNotificationViewController.NotificationType = Enums.NotificationType.SwimmingPoolInfo;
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

                    var swimmingPoolInfoNotificationObject = notification as SwimmingPoolInfoNotification;

                    if (swimmingPoolInfoNotificationObject == null)
                        return;

                    basicNotificationViewController.NotificationType = Enums.NotificationType.SwimmingPoolInfo;
                    (currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
                }
            }
        }
    }
}

