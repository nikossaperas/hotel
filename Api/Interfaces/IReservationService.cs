using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IReservationService
	{
		public Task<string> GetReservationCode(ReservationRequest model);
	}
}
