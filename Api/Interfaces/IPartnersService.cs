using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IPartnersService
	{
		Task<AuthorizationModel> VerifyPartner(string email, string installationId);
	}
}
