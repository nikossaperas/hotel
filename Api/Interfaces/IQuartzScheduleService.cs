using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IQuartzScheduleService
	{
		Task Reset();
		Task Start();
		void Shutdown();
		Task AddEventsNotificationsScheduleToQuartz();
	}
}
