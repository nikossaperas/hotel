using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Framework.Models.Administration.ReceptionResponse;
using Framework.Common;
using System.Collections.Generic;

namespace Api.Interfaces
{
	public interface IIdentityService
    {
		Task Init();

		Task<IdentityResult> CreateRole(string roleName);

		Task<IdentityResult> AddUserInRole(string userEmail, Enums.Role userRole);

		Task<IdentityResult> ActivateUser(string userEmail);

		Task<IdentityResult> Register(string userEmail, string userPassword);

		Task<ReceptionLogInResponse> Login(string userEmail, string userPassword);

		//bool VerifyLogIn(string logInId);

		Task<List<IdentityUser>> GetPartners(Enums.Role? inRole = null);

		Task<IdentityUser> GetUser(string email);

		Task<string> GetRoleForUser(IdentityUser user);
	}
}
