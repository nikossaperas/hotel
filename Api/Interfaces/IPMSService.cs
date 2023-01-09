using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Models;

namespace Api.Interfaces
{
	public interface IPMSService
	{
		Task<List<Reservation>> GetLatestReservations(string lastProcessedPMSReservationId);

		Task<List<Reservation>> GetCheckedInReservations(List<string> PMSreservationIds);

		Task<List<Reservation>> GetCancelledReservations(List<string> PMSreservationIds);
    }
}
