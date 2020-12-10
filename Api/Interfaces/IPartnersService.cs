using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IPartnersService
	{
		Task<Authorization> VerifyPartner(string email, string installationId);

		Task SendTransferRequestNotification(string key);
	}
}
