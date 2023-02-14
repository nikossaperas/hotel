using System.Threading.Tasks;
using Framework.Interfaces;
using Quartz.Impl.Triggers;

namespace Api.Interfaces
{
	public interface IAzureNotificationsService
	{
		Task<bool> SendEventNotification(string message, string id, string tag);
		Task<bool> SendWeatherNotification(string message, string data, string tag);
		Task<bool> SendWelcomeNotification(string message, string tag);
		Task<bool> SendGoodbyeNotification(string message, string tag);
		Task<bool> SendNewServiceRequestNotification(string message, string tag);
		Task<bool> SendStatusUpdateServiceRequestNotification(string message, string data, string tag);
		Task<bool> SendDidYouKnowNotification(string message, string tag);
		Task<bool> SendSwimmingPoolInfoNotification (string message, string tag);
        Task<bool> SendECheckInNotification(string message, string tag);
		Task<bool> SendComplaintReplyNotification(string message, string tag);
	}
}
