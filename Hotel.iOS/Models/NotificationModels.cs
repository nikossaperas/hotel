namespace Hotel.iOS.Models
{
    public class NotificationBase
    {
        public string Message { get; set; }
        public string Id { get; set; }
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
}
