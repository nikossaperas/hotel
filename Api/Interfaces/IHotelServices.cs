using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHotelServices
	{
		Task<bool> UpdateServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus,string partnerInstallationId, string userFirebaseToken);

	}
}
