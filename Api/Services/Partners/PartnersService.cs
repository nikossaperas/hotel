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

namespace Api.Services.Partners
{
	public class PartnersService : IPartnersService
	{
		private ILogger<PartnersService> Logger { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public PartnersService(IOptionsSnapshot<ApiConfiguration> configuration, ILogger<PartnersService> logger)
		{
			this.Logger = logger;
			this.ApiConfiguration = configuration.Value;
		}

		public async Task<Authorization> VerifyPartner(string email, string installationId)
		{
			try
			{
				Partner partner = await GetPartner(email);

				if (partner == null)
					throw new UnauthorizedAccessException();

				await UpdatePartner(email, installationId);

				Authorization authorizationResponse = new Authorization
				{
					ServerAPIToken = this.ApiConfiguration.Settings.ApiSettings.ServerApiToken,
					FirebaseUserEmail = this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail,
					FirebaseUserPassword = this.ApiConfiguration.Settings.FirebaseSettings.AuthPassword,
					Role = ((Enums.Role)partner.Role).ToString()
				};

				return authorizationResponse;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}

		private async Task UpdatePartner(string email, string installationId)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.ExecuteAsync("Update Partners " +
					                              "SET InstallationId = @InstallationId " +
					                              "WHERE Email = @Email",
						new
						{
							@InstallationId = installationId,
							@Email = email
						});
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}

		private async Task<Partner> GetPartner(string email)
		{
			try
			{
				Partner partner;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					string sqlStatement =
						@"Select * from Partners
					WHERE Email = @Email;";

					partner = (await connection.QueryAsync<Partner>(sqlStatement, param: new { @Email = email })).FirstOrDefault();
				}

				return partner;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}
	}
}
