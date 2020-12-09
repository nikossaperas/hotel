using Api.Configuration;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dapper;
using System.Linq;
using Framework.Common;
using Microsoft.AspNetCore.Identity;

namespace Api.Services.Partners
{
	public class PartnersService : IPartnersService
	{
		private ILogger<PartnersService> Logger { get; set; }
		private IIdentityService IdentityService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public PartnersService(IOptionsSnapshot<ApiConfiguration> configuration, IIdentityService identityService, ILogger<PartnersService> logger)
		{
			this.Logger = logger;
			this.ApiConfiguration = configuration.Value;
			this.IdentityService = identityService;
		}

		public async Task<Authorization> VerifyPartner(string email, string installationId)
		{
			try
			{
				Partner partner = await GetPartner(email);

				if (partner == null)
					throw new UnauthorizedAccessException();

				if (string.IsNullOrEmpty(partner.InstallationId))
					await SetPartnersInstallationId(partner.UserId, installationId);
				else
					await UpdatePartnerInstallationId(partner.UserId, installationId);
				
				Authorization authorizationResponse = new Authorization
				{
					ServerAPIToken = this.ApiConfiguration.Settings.ApiSettings.ServerApiToken,
					FirebaseUserEmail = this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail,
					FirebaseUserPassword = this.ApiConfiguration.Settings.FirebaseSettings.AuthPassword,
					Role = ((Enums.Role)partner.Role).ToString(),
					Email = partner.Email
				};

				return authorizationResponse;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task SetPartnersInstallationId(string userId, string installationId)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.ExecuteAsync("insert into InstallationIds (UserId, InstallationId) " +
					                              "values (@UserId,@InstallationId) ",
						new
						{
							@InstallationId = installationId,
							@UserId = userId
						});
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task UpdatePartnerInstallationId(string userId, string installationId)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.ExecuteAsync("Update InstallationIds " +
											  "SET InstallationId = @InstallationId " +
											  "WHERE UserId = @UserId",
					new
					{
						@InstallationId = installationId,
						@UserId = userId
					});
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task<Partner> GetPartner(string email)
		{
			try
			{
				IdentityUser user = await this.IdentityService.GetUser(email);

				if (user == null)
					return null;

				string role = await this.IdentityService.GetRoleForUser(user);

				InstallationIdEntry installationIdEntry;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					string sqlStatement =
						@"Select * from InstallationIds
					         WHERE UserId = @UserId;";

					installationIdEntry = (await connection.QueryAsync<InstallationIdEntry>(sqlStatement, param: new { @UserId = user.Id })).FirstOrDefault();
				}

				return new Partner
				{
					Email = user.Email,
					UserId = user.Id,
					Role = string.IsNullOrEmpty(role) ? default(int) : (int)Enum.Parse(typeof(Enums.Role), role),
					InstallationId = installationIdEntry?.InstallationId
				};
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
