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
		
		Task<List<IRequestModel>> GetRequestsForRoomNumber<T>(string roomNumber) where T : IRequestModel;

		Task<string> CreateInProgressRequest<T>(T requestModel) where T: IRequestModel;

		Task<bool> UpdateInProgressRequest<T>(T requestModel) where T : IRequestModel;

		Task<IRequestModel> GetLatestAcceptedBaggageRequest(string roomNumber);
		Task<bool> ChargeTheRoom(string requestKey, string requestType, string userFirebaseToken);

		Task<bool> DeleteCollection<T>() where T: IRequestModel;
	}
}
