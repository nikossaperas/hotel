using Framework.Models;
using System.Threading.Tasks;
using Framework.Interfaces;

namespace Api.Interfaces
{
	public interface IPartnersService
	{
		Task<Authorization> VerifyPartner(string email,string password,string installationId);

		Task SendServiceRequestNotification<T>(string key) where T : IRequestModel;
		Task SendServiceRequestNotification(string serviceType,string key);
		Task ProcessStoredPartnerNotifications();
	}
}
