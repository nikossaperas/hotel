using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHotelServicesConfigurationService
	{
		Task<bool> IsRealTimeService(string serviceName);
		Task<HotelConfiguration> GetConfiguration();
		Task<HotelConfiguration> GetConfigurationV2();
	}
}
