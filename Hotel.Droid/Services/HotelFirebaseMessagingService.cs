using System;
using System.Collections.Generic;
using Android.App;
using Firebase.Messaging;
using WindowsAzure.Messaging;
using Android.Content;
using AndroidX.Core.App;
using Framework.Common;
using Hotel.Droid.Activities;
using Microsoft.AppCenter.Crashes;
using Framework.Helpers;
using Microsoft.AppCenter;
using Xamarin.Essentials;
using TaskStackBuilder = Android.App.TaskStackBuilder;

namespace Hotel.Droid.Services
{
    [Service( Exported = true )]
    [IntentFilter(new[] { "com.google.firebase.MESSAGING_EVENT" })]
    [IntentFilter(new[] { "com.google.firebase.INSTANCE_ID_EVENT" })]
    public class HotelFirebaseMessagingService : FirebaseMessagingService
    {
        NotificationHub hub;

        public override void OnMessageReceived(RemoteMessage message)
        {
            if (message.Data.Count > 0)
            {
                string eventId = string.Empty;
                string notificationMessage = string.Empty;
                string data = string.Empty;
                foreach (KeyValuePair<string, string> kvp in message.Data)
                {
                    var key = kvp.Key;
                    var value = kvp.Value;
                    if (key == "eventId")
                    {
                        eventId = value;
                    }
                    else if (key == "alert")
                    {
                        notificationMessage = value;
                    }
                    else if (key == "data")
                    {
                        data = value;
                    }
                }

                ShowNotification(eventId, notificationMessage, data);
            }
        }

        public void ShowNotification(string eventId, string contentText, string data)
        {
            var notificationManager = NotificationManagerCompat.From(Application.Context);

            if (string.IsNullOrEmpty(eventId) || string.IsNullOrEmpty(contentText))
                return;

            AbstractActivity currentActivity = (this.Application as HotelApplication)?.GetCurrentActivity();

            //Notification Id = 0 is for Partners!
            if (!string.IsNullOrEmpty(eventId) && int.TryParse(eventId, out int notificationType) && notificationType == (int)Enums.NotificationType.RequestedService)
            {
                string isPartner = SecureStorage.GetAsync("isPartner").Result;

                if (string.IsNullOrEmpty(isPartner) || !bool.Parse(isPartner))
                    return;

                NotificationCompat.Builder notificationBuilder =
                    new NotificationCompat.Builder(ApplicationContext, "NotificationsChannel")
                        .SetSmallIcon(Resource.Drawable.splashhotellogo)
                        .SetContentTitle("Client Request")
                        .SetContentText(contentText)
                        .SetAutoCancel(true)
                        .SetVisibility((int)NotificationVisibility.Public)
                        .SetCategory(Notification.CategoryPromo)
                        .SetShowWhen(false);

                //The app is open 
                if (currentActivity != null)
                {
                    //Show the notification and hide after 1 minute
                    notificationBuilder.SetTimeoutAfter(60000);
                    notificationManager.Notify((int)Enums.NotificationType.RequestedService, notificationBuilder.Build());
                }
                else  //The app is closed
                {
                    Intent notificationActivityIntent = new Intent(this, typeof(MainActivity));
                    TaskStackBuilder stackBuilder = TaskStackBuilder.Create(this);

                    if (stackBuilder == null)
                        return;

                    stackBuilder.AddNextIntentWithParentStack(notificationActivityIntent);
                    // Get the PendingIntent containing the entire back stack
                    PendingIntent notificationPendingIntent = stackBuilder.GetPendingIntent(0, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
                    notificationBuilder.SetContentIntent(notificationPendingIntent);

                    notificationManager.Notify((int)Enums.NotificationType.RequestedService, notificationBuilder.Build());
                }
            }
            //Other than zero(positive is for events - negative is for other notifications(Welcome/Goodbye/Weather/DidYouKnow)
            else if (!string.IsNullOrEmpty(eventId) && int.TryParse(eventId, out int eventNotificationId) && eventNotificationId != (int)Enums.NotificationType.RequestedService)
            {
                string isPartner = SecureStorage.GetAsync("isPartner").Result;

                if ((!string.IsNullOrEmpty(isPartner)) && bool.Parse(isPartner))
                    return;

                Type notificationActivityType = GetNotificationActivity(eventNotificationId);

                if (notificationActivityType == null)
                    return;

                PendingIntent notificationPendingIntent;
                if (currentActivity != null)
                {
                    Intent notificationActivityIntent = new Intent(this, notificationActivityType);
                    notificationActivityIntent.PutExtra("NotificationId", eventNotificationId.ToString());
                    notificationActivityIntent.PutExtra("NotificationMessage", contentText);
                    notificationActivityIntent.PutExtra("NotificationData", data);
                    notificationPendingIntent = PendingIntent.GetActivity(this, 0, notificationActivityIntent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
                }
                else
                {
                    Intent notificationActivityIntent = new Intent(this, notificationActivityType);
                    notificationActivityIntent.PutExtra("NotificationId", eventNotificationId.ToString());
                    notificationActivityIntent.PutExtra("NotificationMessage", contentText);
                    notificationActivityIntent.PutExtra("NotificationData", data);
                    TaskStackBuilder stackBuilder = TaskStackBuilder.Create(this);

                    if (stackBuilder == null)
                        return;

                    stackBuilder.AddNextIntentWithParentStack(notificationActivityIntent);

                    // Get the PendingIntent containing the entire back stack
                    notificationPendingIntent = stackBuilder.GetPendingIntent(0, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
                }

                NotificationCompat.Builder notificationBuilder = new NotificationCompat.Builder(ApplicationContext, "NotificationsChannel")
                    .SetSmallIcon(Resource.Drawable.splashhotellogonotification)
                    .SetContentTitle(GetNotificationTitle(eventNotificationId))
                    .SetContentText(contentText)
                    .SetAutoCancel(true)
                    .SetContentIntent(notificationPendingIntent)
                    .SetVisibility((int)NotificationVisibility.Public)
                    .SetCategory(Notification.CategoryPromo)
                    .SetShowWhen(false);

                //https://developer.android.com/guide/topics/ui/notifiers/notifications
                //Weather Notifications have the same Id(-99), so they sit on top to each other
                //The notification interrupts the user(with sound, vibration, or visual clues) only the first time the notification appears and not for later updates.
                if (notificationActivityType == typeof(WeatherNotificationActivity))
                {
                    notificationBuilder.SetOnlyAlertOnce(true);
                }

                notificationManager.Notify(eventNotificationId, notificationBuilder.Build());
            }
        }

        private string GetNotificationTitle(int eventNotificationId)
        {
            string contentTitle = "Notification";

            if (eventNotificationId > 0)
            {
                contentTitle = "Today's Event";
            }
            else if (eventNotificationId == (int)Enums.NotificationType.Weather)
            {
                contentTitle = "Beach Suggestion";
            }
            else if (eventNotificationId == (int)Enums.NotificationType.DidYouKnow)
            {
                contentTitle = Framework.Common.Constants.HotelName;
            }
            else if (eventNotificationId == (int)Enums.NotificationType.RequestedServiceStatusUpdate)
            {
                contentTitle = "Requested Service Response";
            }
            else if (eventNotificationId == (int)Enums.NotificationType.ECheckIn)
            {
                contentTitle = "E-CheckIn documents submition";
            }
            else if (eventNotificationId == (int)Enums.NotificationType.ComplaintReply)
            {
                contentTitle = "About your Complaint";
            }
            else if (eventNotificationId == (int)Enums.NotificationType.SwimmingPoolInfo)
            {
                contentTitle = Framework.Common.Constants.HotelName;
            }

            return contentTitle;
        }

        private Type GetNotificationActivity(int eventNotificationId)
        {
            Type notificationActivityType = null;
            if (eventNotificationId > 0)
            {
                notificationActivityType = typeof(EventActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.Weather)
            {
                notificationActivityType = typeof(WeatherNotificationActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.RequestedServiceStatusUpdate)
            {
                notificationActivityType = typeof(ServiceRequestNotificationActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.Welcome)
            {
                notificationActivityType = typeof(BasicNotificationActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.Goodbye)
            {
                notificationActivityType = typeof(BasicNotificationActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.DidYouKnow)
            {
                notificationActivityType = typeof(BasicNotificationActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.ECheckIn)
            {
                notificationActivityType = typeof(BasicNotificationActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.ComplaintReply)
            {
                notificationActivityType = typeof(BasicNotificationActivity);
            }
            else if (eventNotificationId == (int)Enums.NotificationType.SwimmingPoolInfo)
            {
                notificationActivityType = typeof(BasicNotificationActivity);
            }

            return notificationActivityType;
        }

        public override void OnNewToken(string token)
        {
            SendRegistrationToServer(token);
        }

        void SendRegistrationToServer(string token)
        {
            try
            {
                hub = new NotificationHub(Framework.Common.Constants.AzureNotificationHubPath, Urls.GetAzureNotificationHubUrl(), this);

                //Adding the app center Id as a listening tag - notifications sent without tag will also been received
                var installationIdTag = AppCenter.GetInstallIdAsync().Result.ToString();
                var tags = new List<string>() { installationIdTag };
                var regId = hub.Register(token, tags.ToArray()).RegistrationId;
                //Successful registration of ID {regID}
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }
    }
}