using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHotelServicesConfiguration
	{
		Task<bool> IsRealTimeService(string serviceName);
		Task<HotelConfiguration> GetConfiguration();
	}
}
