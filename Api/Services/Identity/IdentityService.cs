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

namespace Api.Services.Identity
{
	public class IdentityService : IIdentityService
	{
		private SignInManager<IdentityUser> SignInManager { get; set; }
		private UserManager<IdentityUser> UserManager { get; set; }

		private RoleManager<IdentityRole> RoleManager { get; set; }

		private IInMemoryCache<ReceptionLogInResponse> LogInCache { get; set; }
		private IKeyGenerator KeyGenerator { get; set; }
		private ILogger<IdentityService> Logger { get; set; }

		private ApiConfiguration ApiConfiguration { get; set; }

		public IdentityService(IInMemoryCache<ReceptionLogInResponse> logInCache, IKeyGenerator keyGenerator, RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, ILogger<IdentityService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
		{
			this.KeyGenerator = keyGenerator;
			this.LogInCache = logInCache;
			this.UserManager = userManager;
			this.SignInManager = signInManager;
			this.RoleManager = roleManager;
			this.Logger = logger;
			this.ApiConfiguration = apiConfiguration.Value;
		}

		public async Task Init()
		{
			try
			{
				IdentityUser administrationUser = await this.UserManager.FindByEmailAsync(ApiConfiguration.Settings.ApiSettings.AdministratorEmail);

				if (administrationUser != null)
				{
					IList<string> rolesOfAdministrator = await this.UserManager.GetRolesAsync(administrationUser);

					if (rolesOfAdministrator?.FirstOrDefault(role => role == "Administrator") != null)
						return;
				}

				var administratorRoleExists = await this.RoleManager.RoleExistsAsync("Administrator");
				if (!administratorRoleExists)
				{
					IdentityResult result = await this.RoleManager.CreateAsync(new IdentityRole { Name = "Administrator" });
					if (!result.Succeeded)
						throw new Exception("Administrator Role Creation Failed");
				}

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

		public async Task<IdentityResult> CreateRole(string roleName)
		{
			IdentityResult result = await this.RoleManager.CreateAsync(new IdentityRole { Name = roleName });
			return result;
		}

		public async Task<IdentityResult> AddUserInRole(string userEmail, string userRole)
		{
			IdentityResult result = await this.UserManager.AddToRoleAsync(await this.UserManager.FindByEmailAsync(userEmail), userRole);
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
				//TODO: Validate the model..
				ReceptionLogInResponse result;

				SignInResult singInResult = await SignInManager.PasswordSignInAsync(userEmail, userPassword, false, false);
				if (singInResult.Succeeded)
				{
					string loginId = this.KeyGenerator.GetUniqueId();
					result = new ReceptionLogInResponse { ErrorMessage = string.Empty, LogInId = loginId, Success = "OK" };
					this.LogInCache.Set(loginId, result);
				}
				else
				{
					result = new ReceptionLogInResponse { ErrorMessage = "Invalid E-mail or Password", LogInId = string.Empty, Success = string.Empty };
				}
				return result;
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}

		public bool VerifyLogIn(string logInId)
		{
			try
			{
			  ReceptionLogInResponse logInResult =	this.LogInCache.Get(logInId);
			  return logInResult!=null && logInResult.Success == "OK";
			}
			catch(Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}
	}
}
