using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IBookService
	{
		Task RequestAvailiability(AvailiabilityRequest model);
		Task RequestReservation(ReservationRequest model);
	}
}
