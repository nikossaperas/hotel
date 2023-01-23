using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHttpRequestService
	{
		Task<bool> PatchAsync(string url, string value, string accessToken = null);
		Task<string> GetAsync(string url, string accessToken = null);
		Task<bool> DeleteAsync(string url,string accessToken = null);
		Task<bool> PostAsyncWithBearerToken(string url, string jsonValue, string authenticationBearerToken);
		Task<string> PostJsonAsync(string url, string jsonValue, string accessToken = null);
		Task<string> PostTextAsync(string url, string textValue, Dictionary<string,string> headers,string accessToken = null);
    }
}
