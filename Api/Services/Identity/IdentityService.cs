using Api.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.IO;
using Api.Interfaces;
using Framework.Models.Administration.ReceptionResponse;
using Framework.Common;
using Microsoft.EntityFrameworkCore;
using Autofac.Features.Indexed;
using Framework.Interfaces;

namespace Api.Services.Identity
{
	public class IdentityService : ServiceBase, IIdentityService
	{
		private SignInManager<IdentityUser> SignInManager { get; set; }
		private UserManager<IdentityUser> UserManager { get; set; }
		private RoleManager<IdentityRole> RoleManager { get; set; }	
		private IKeyGenerator KeyGenerator { get; set; }
		private ILogger<IdentityService> Logger { get; set; }
		private IdentityContext IdentityContext { get; set; }

		public IdentityService(IdentityContext identityContext,IKeyGenerator keyGenerator, RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, ILogger<IdentityService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.KeyGenerator = keyGenerator;
			this.UserManager = userManager;
			this.SignInManager = signInManager;
			this.RoleManager = roleManager;
			this.Logger = logger;
			this.IdentityContext = identityContext;
		}
		
		public async Task Init()
		{
			try
			{
				await CreateAllRoles();

				IdentityUser administrationUser = await this.UserManager.FindByEmailAsync(ApiConfiguration.Settings.ApiSettings.AdministratorEmail);

				if (administrationUser != null)
					return;

				IdentityUser newAdministratorUser = new IdentityUser { UserName = ApiConfiguration.Settings.ApiSettings.AdministratorEmail, Email = ApiConfiguration.Settings.ApiSettings.AdministratorEmail, EmailConfirmed = true };
				IdentityResult newAdministratorUserCreationResult = await UserManager.CreateAsync(newAdministratorUser, ApiConfiguration.Settings.ApiSettings.AdministratorPassword);

				if (!newAdministratorUserCreationResult.Succeeded)
					throw new Exception("Administrator User Creation Failed");

				IdentityResult AddAdministratorUserToRoleResult = await this.UserManager.AddToRoleAsync(await this.UserManager.FindByEmailAsync(ApiConfiguration.Settings.ApiSettings.AdministratorEmail), "Administrator");

				if (!AddAdministratorUserToRoleResult.Succeeded)
					throw new Exception("Add Administrator User to Administration Role Failed");

			}
			catch (Exception ex)
			{
				Logger.LogError(ex, ex.Message);
			}

			await Task.CompletedTask;
		}
		
		private async Task CreateAllRoles()
		{			
			foreach (Enums.Role role in Enum.GetValues(typeof(Enums.Role)))
			{
				bool roleExists = await this.RoleManager.RoleExistsAsync(role.ToString());
				if (!roleExists)
				{
					IdentityResult result = await this.RoleManager.CreateAsync(new IdentityRole { Name = role.ToString() });
					if (!result.Succeeded)
						throw new Exception($"{role} Role Creation Failed");
				}
			}
		}

		public async Task<IdentityResult> CreateRole(string roleName)
		{
			if (!Enum.TryParse(typeof(Enums.Role), roleName, out _))
				throw new InvalidOperationException();

			IdentityResult result = await this.RoleManager.CreateAsync(new IdentityRole { Name = roleName });
			return result;
		}

		public async Task<IdentityResult> AddUserInRole(string userEmail, Enums.Role userRole)
		{
			IdentityResult result = await this.UserManager.AddToRoleAsync(await this.UserManager.FindByEmailAsync(userEmail), userRole.ToString());
			return result;
		}

		public async Task<IdentityResult> ActivateUser(string userEmail)
		{
			IdentityUser user = await this.UserManager.FindByEmailAsync(userEmail);
			if (user == null)
				throw new InvalidDataException("Invalid User");

			user.EmailConfirmed = true;

			IdentityResult result = await this.UserManager.UpdateAsync(user);

			return result;
		}

		public async Task<IdentityResult> Register(string userEmail, string userPassword)
		{
			IdentityUser user = new IdentityUser { UserName = userEmail, Email = userEmail, EmailConfirmed = false };
			IdentityResult result = await UserManager.CreateAsync(user, userPassword);
			return result;
		}

		public async Task<ReceptionLogInResponse> Login(string userEmail, string userPassword)
		{
			try
			{				
				ReceptionLogInResponse result;

				SignInResult singInResult = await SignInManager.PasswordSignInAsync(userEmail, userPassword, false, false);
				if (singInResult.Succeeded)
				{
					string loginId = this.KeyGenerator.GetUniqueId();
					result = new ReceptionLogInResponse { ErrorMessage = string.Empty, PartnerToken = this.ApiConfiguration.Settings.ApiSettings.PartnerToken, Success = true };
				}
				else
				{
					result = new ReceptionLogInResponse { ErrorMessage = "Invalid E-mail or Password", PartnerToken = string.Empty, Success = false };
				}
				return result;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task<IdentityUser> GetUser(string email)
		{
			try
			{
			  return await this.IdentityContext.Users.Where(u => u.Email == email).FirstOrDefaultAsync();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}


		public async Task<string> GetRoleForUser(IdentityUser user)
		{
			try
			{
				return (await this.UserManager.GetRolesAsync(user)).FirstOrDefault();

			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task<List<IdentityUser>> GetPartners(Enums.Role? inRole = null)
		{
			try
			{
				List<string> allUserIds = new List<string>();

				if (inRole == null)
				{
					foreach (Enums.Role role in Enum.GetValues(typeof(Enums.Role)))
					{
						if(role == Enums.Role.Administrator)
							continue;

						IdentityRole partnerRole = await this.RoleManager.FindByNameAsync(role.ToString());
						List<string> userIds = await this.IdentityContext.UserRoles.Where(ur => ur.RoleId == partnerRole.Id).Select(d=>d.UserId).ToListAsync();

						allUserIds.AddRange(userIds);
					}
				}
				else
				{
					IdentityRole partnerRole = await this.RoleManager.FindByNameAsync(inRole.ToString());
					List<string> userIds = await this.IdentityContext.UserRoles.Where(ur => ur.RoleId == partnerRole.Id).Select(d=>d.UserId).ToListAsync();

					allUserIds.AddRange(userIds);
				}

				return await this.IdentityContext.Users.Where(u => allUserIds.Contains(u.Id)).ToListAsync();

			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
