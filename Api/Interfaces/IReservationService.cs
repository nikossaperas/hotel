using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IReservationService
	{
		public Task<string> GetReservationCode(Reservation model);
		public Task<AuthorizationModel> VerifyReservationCode(string reservationCode, string installationId);
	}
}
