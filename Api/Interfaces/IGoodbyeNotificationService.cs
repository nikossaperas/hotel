using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IGoodbyeNotificationService
	{
		Task SendGoodbyeNotificationToLeavingCustomers();
	}
}
