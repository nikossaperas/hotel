namespace Hotel.iOS.Models
{
    public class NotificationBase
    {
        public string Message { get; set; }
        public string Id { get; set; }
        public bool ApplicationIsRunning { get; set; }
    }

    public class EventNotification: NotificationBase
    {
        public EventNotification()
        {
        }
    }

    public class WeatherNotification: NotificationBase
    {        
        public string Data { get; set; }
       
        public WeatherNotification()
        {
        }
    }

    public class ServiceRequestNotification: NotificationBase
    {
        public string Data { get; set; }

        public ServiceRequestNotification()
        {
        }
    }

    public class WelcomeNotification: NotificationBase
    {
        public WelcomeNotification()
        {
        }
    }

    public class GoodbyeNotification : NotificationBase
    {
        public GoodbyeNotification()
        {
        }
    }

    public class DidYouKnowNotification: NotificationBase
    {
        public DidYouKnowNotification()
        {
                
        }
    }

    public class SwimmingPoolInfoNotification : NotificationBase
    {
        public SwimmingPoolInfoNotification()
        {

        }
    }

    public class ECheckInNotification : NotificationBase
    {
        public ECheckInNotification()
        {

        }
    }

    public class ComplaintReplyNotification : NotificationBase
    {
        public ComplaintReplyNotification()
        {

        }
    }

}
