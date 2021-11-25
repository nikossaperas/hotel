using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IDidYouKnowNotificationService
	{
		Task SendDidYouKnowNotificationToCustomers();
	}
}
