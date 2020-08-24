using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IReservationService
	{
		Task<string> GetReservationCode(CreateReservationRequest reservationRequest);
		Task<Authorization> VerifyReservationCode(string reservationCode, string installationId);
	}
}
