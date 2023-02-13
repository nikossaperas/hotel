using System.Threading.Tasks;

namespace Hotel.iOS.Interfaces
{
    public interface IAccount
    {
        Task<bool> ValidCheckedInReservation();
        Task<bool> ValidReservation();
        Task Logout();
        Task<bool> IsCurrentDateOutsizeReservationDates();
        Task<bool> IsCurrentDateBeforeCheckOutDate();
        Task<bool> IsServiceEnabledForCustomer(string serviceName);
    }
}
