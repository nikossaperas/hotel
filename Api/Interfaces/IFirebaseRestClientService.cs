using Framework.Interfaces;
using System.Threading.Tasks;

namespace Api.Interfaces
{	public interface IFirebaseRestClientService
	{
		Task<bool> EmptyCollection(string collectionUrlPath);
		Task ClearBasicServiceRequests<T>() where T:IRequestModel;
		Task<bool> UpdateCollectionItem(string collectionUrlPath, string jsonPatch);
	}
}
