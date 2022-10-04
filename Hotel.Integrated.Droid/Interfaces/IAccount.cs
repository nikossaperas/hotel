using System.Threading.Tasks;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IAccount
	{
		Task<bool> ValidReservation();
		Task Logout();
		Task<bool> IsCurrentDateOutsideReservationDates();
		Task<bool> IsCurrentDateBeforeCheckOutDate();		
	}
}