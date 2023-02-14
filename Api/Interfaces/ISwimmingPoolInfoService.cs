using System.Threading.Tasks;

namespace Api.Interfaces
{
    public interface ISwimmingPoolInfoNotificationService
    {
        Task SendSwimmingPoolInfoNotificationToCustomers();
        Task SendSwimmingPoolInfoNotificationToEmail(string email);
    }
}
