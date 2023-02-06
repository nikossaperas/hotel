using System.Threading.Tasks;

namespace Api.Interfaces
{
    public interface ISwimmingPoolInfoService
    {
        Task SendSwimmingPoolInfoNotificationToCustomers();
        Task SendSwimmingPoolInfoNotificationToEmail(string email);
    }
}
