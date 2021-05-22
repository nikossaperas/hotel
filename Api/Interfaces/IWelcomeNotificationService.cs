using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IWelcomeNotificationService
	{
		Task SendWelcomeNotificationTowNewCustomers();
	}
}
