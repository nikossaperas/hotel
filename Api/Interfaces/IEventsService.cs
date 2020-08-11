using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IEventsService
	{
		Task NotifyForTodayEvents();
	}
}
