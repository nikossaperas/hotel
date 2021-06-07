using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface ISunbedService
	{
		public Task<bool> SubmitSunbedRequest(SunbedRequest sundebRequest, string userFirebaseToken);
	}
}
