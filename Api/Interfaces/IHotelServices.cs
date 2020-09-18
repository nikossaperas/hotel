using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Interfaces;

namespace Api.Interfaces
{
	public interface IHotelServices
	{
		Task<bool> UpdateBasicServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus,string partnerInstallationId, string userFirebaseToken);

		Task<bool> UpdateServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus, string partnerInstallationId,string userFirebaseToken);

		Task<List<IRequestModel>> GetServiceRequestsFromPropertyValue(string hotelServiceType, string filterProperty,string filterValue);
		Task<IRequestModel> GetTodaysBaggageRequestForRoomNumber(string roomNumber);
	}
}
