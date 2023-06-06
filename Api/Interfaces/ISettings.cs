using System;
using Api.Configuration;

namespace Api.Interfaces
{
	public interface ISettings
	{
        public string HotelName { get; set; }

        public ApiSettings ApiSettings { get; set; }

        public ConnectionStrings ConnectionStrings { get; set; }

        public StripeSettings StripeSettings { get; set; }

        public SendGridSettings SendGridSettings { get; set; }

        public AzureNotificationsHubSettings AzureNotificationsHubSettings { get; set; }

        public NotificationResources NotificationResources { get; set; }

        public FirebaseSettings FirebaseSettings { get; set; }

        public CostEvaluationSettings CostEvaluationSettings { get; set; }

        public PMSSettings PmsSettings { get; set; }

        public SmartRoomSettings SmartRoomSettings { get; set; }
    }
}

