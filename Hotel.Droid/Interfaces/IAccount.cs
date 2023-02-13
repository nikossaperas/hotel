using System.Threading.Tasks;

namespace Hotel.Droid.Interfaces
{
    public interface IAccount
    {
        Task<bool> ValidCheckedInReservation();
        Task<bool> ValidReservation();
        Task Logout();
        Task<bool> IsCurrentDateOutsideReservationDates();
        Task<bool> IsCurrentDateBeforeCheckOutDate();
        Task<bool> IsServiceEnabledForCustomer(string serviceName);
    }
}