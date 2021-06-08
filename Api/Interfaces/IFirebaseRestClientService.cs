using System.Collections.Generic;
using Framework.Interfaces;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IFirebaseRestClientService
	{
		Task<bool> EmptyCollection(string collectionUrlPath);
		Task<bool> UpdateCollectionItem(string collectionUrlPath, string jsonPatch);
		Task ClearBasicServiceRequests<T>() where T : IRequestModel;//TODO: Rename this method!
		Task<T> GetCollectionItem<T>(string collectionPath) where T : IRequestModel;
		Task<List<T>> GetCollectionItems<T>(string collectionPath) where T : IRequestModel;
		Task<string> CreateCollectionItem<T>(string collectionPath, string jsonString) where T : IRequestModel;		
	}
}
