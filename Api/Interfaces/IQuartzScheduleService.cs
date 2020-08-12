using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IQuartzScheduleService
	{
		Task Start();
		void Shutdown();
		Task AddEventsNotificationsScheduleToQuartz();
	}
}
