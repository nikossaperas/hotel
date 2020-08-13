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

		public async Task<AuthorizationModel> VerifyPartner(string email, string installationId)
		{
			Partner partner = await GetPartner(email);

			if (partner == null)
				throw new UnauthorizedAccessException();

			await UpdatePartner(email, installationId);

			var authorizationResponse = new AuthorizationModel
			{
				ServerAPIToken = this.ApiConfiguration.Settings.ApiSettings.ServerAPIToken,
				FirebaseUserEmail = this.ApiConfiguration.Settings.FirebaseSettings.AuthEmail,
				FirebaseUserPassword = this.ApiConfiguration.Settings.FirebaseSettings.AuthPassword,
				Role = ((Enums.Role)partner.RoleId).ToString()
			};

			return authorizationResponse;
		}

		private async Task UpdatePartner(string email, string installationId)
		{
			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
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

		private async Task<Partner> GetPartner(string email)
		{
			Partner partner = null;

			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"Select * from Partners
					WHERE Email = @Email;";

				partner = (await connection.QueryAsync<Partner>(sqlStatement, param: new { @Email = email })).FirstOrDefault();
			}

			return partner;
		}
	}
}
