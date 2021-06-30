using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface ISunbedService
	{
		public Task<bool> SubmitSunbedRequest(SunbedRequest sundebRequest, string userFirebaseToken);	
		public Task<SunbedsConfiguration> GetSunbedsConfiguration();
		public Task SetSunbedConfiguration(SunbedConfiguration sunbedConfiguration);		
	}
}
