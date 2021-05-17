using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IWelcomeService
	{
		Task SendWelcomeNotificationTowNewCustomers();
	}
}
