using System.Collections.Generic;
using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IReservationService
	{
		Task<CreateReservationResponse> GetReservationCode(CreateReservationRequest reservationRequest);
		Task<Authorization> VerifyReservationCode(string reservationCode, string installationId);
		Task<Reservation> GetReservation(string reservationCode);
		Task<Dictionary<string, bool>> CreateReservations(List<Reservation> reservations);
		Task CreatePMSReservations();
	}
}
