using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IReservationService
	{
		Task<string> GetReservationCode(Reservation model);
		Task<Authorization> VerifyReservationCode(string reservationCode, string installationId);
	}
}
