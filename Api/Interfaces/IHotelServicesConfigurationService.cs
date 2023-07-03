using Api.Configuration;
using Framework.Interfaces;
using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
    public interface IHotelServicesConfigurationService
    {
        Task<bool> IsRealTimeService(string serviceName);
        Task<HotelConfiguration> GetConfiguration();
        ApiConfiguration GetHotelApiConfiguration();
        IConstants GetHotelConstants();
        IUrls GetHotelUrls();
        IIdentityService GetIdentityService();
        string TenantName { get; set; }
    }
}
