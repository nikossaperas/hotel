using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Framework.Models.Administration.ReceptionResponse;

namespace Api.Interfaces
{
	public interface IIdentityService
	{
		Task Init();

		Task<IdentityResult> CreateRole(string roleName);

		Task<IdentityResult> AddUserInRole(string userEmail, string userRole);

		Task<IdentityResult> ActivateUser(string userEmail);

		Task<IdentityResult> Register(string userEmail, string userPassword);

		Task<ReceptionLogInResponse> Login(string userEmail, string userPassword);

		bool VerifyLogIn(string logInId);
	}
}
