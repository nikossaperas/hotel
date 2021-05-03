using System.Threading.Tasks;

namespace Hotel.Droid.Interfaces
{
	public interface IAccount
	{
		Task<bool> ValidReservation();
		Task Logout();
		Task<bool> IsCurrentDateOutsizeReservationDates();
		Task<bool> IsCurrentDateBeforeCheckOutDate();		
	}
}