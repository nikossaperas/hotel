using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Models;

namespace Api.Interfaces
{
	public interface IEventsService
	{
		Task NotifyForTodayEvents();
		Task<Event> GetEvent(int id);
		Task<List<Event>> GetEvents();
	}
}
