using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHttpRequestService
	{
		Task<bool> PatchAsync(string url, string value, string accessToken = null);
		Task<string> GetAsync(string url);
		Task<bool> DeleteAsync(string url);
	}
}
