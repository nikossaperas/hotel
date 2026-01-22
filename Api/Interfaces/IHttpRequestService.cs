using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Api.Interfaces
{
    public interface IHttpRequestService
    {
        Task<bool> PatchAsync(string url, string value, string accessToken = null);
        Task<string> GetAsync(string url, string accessToken = null);
        Task<bool> DeleteAsync(string url, string accessToken = null);
        Task<bool> PostJsonAsyncWithBearerToken(string url, string jsonValue, string authenticationBearerToken);
        Task<string> PostJsonAsync(string url, string jsonValue, string accessToken = null);
        Task<string> PostContnetAsync(string url, string textValue, string contentType, Dictionary<string, string> headers, string accessToken = null);
        Task<bool> PostContentAsyncWithBasicAuth(string url, string jsonValue, string basicAuthValue);
    }
}
