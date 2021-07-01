using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface ISunbedService
	{
		public Task<SubmitSunbedRequestResult> SubmitSunbedRequests(SunbedRequest[] sundebRequests, string userFirebaseToken);
		public Task<SunbedsConfiguration> GetSunbedsConfiguration();
		public Task SetSunbedConfiguration(SunbedConfiguration sunbedConfiguration);		
	}
}
