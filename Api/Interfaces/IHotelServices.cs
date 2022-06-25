using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Interfaces;

namespace Api.Interfaces
{
	public interface IHotelServices
	{
		Task<bool> UpdateBasicServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus,string partnerInstallationId, string userFirebaseToken, bool veifyFirebaseToken = true);

		Task<bool> UpdateServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus, string partnerInstallationId,string userFirebaseToken, bool veifyFirebaseToken = true);

		Task<List<T>> GetServiceRequestsFromPropertyValue<T>(string filterProperty,string filterValue) where T : IRequestModel;

		Task<List<T>> GetRequestsForRoomNumber<T>(string roomNumber) where T : IRequestModel;

		Task<string> CreateInProgressRequest<T>(T requestModel) where T: IRequestModel;

		Task<bool> UpdateInProgressRequest<T>(T requestModel) where T : IRequestModel;

		Task<IRequestModel> GetLatestAcceptedBaggageRequest(string roomNumber);
		
		Task<bool> ChargeTheRoom(string requestKey, string requestType, string userFirebaseToken);

		Task<bool> DeleteCollection<T>() where T: IRequestModel;

		Task ReconcilePendingServiceRequests<T>() where T : IRequestModel;

		Task ClearServiceRequests<T>() where T : IRequestModel;

		Task AutoDeclineBasicServiceRequests();

		Task AutoDeclineServiceRequests();
	}
}
