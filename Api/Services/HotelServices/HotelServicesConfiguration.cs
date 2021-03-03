using Api.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Api.Configuration;
using Dapper;
using Microsoft.Extensions.Options;

namespace Api.Services.HotelServices
{
	public class HotelServicesConfiguration : IHotelServicesConfiguration
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private ILogger<HotelServicesConfiguration> Logger { get; set; }

		public HotelServicesConfiguration(IOptionsSnapshot<ApiConfiguration> apiConfiguration, ILogger<HotelServicesConfiguration> logger)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.Logger = logger;
		}

		public async Task<bool> IsRealTimeService(string serviceName)
		{
			try
			{
				bool isRealTimeService;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					string sqlStatement = @"Select RealTimeEnabled from ServcicesConfiguration WHERE ServiceName = @ServiceName;";

					isRealTimeService = await connection.QuerySingleOrDefaultAsync<bool>(sqlStatement, param: new { @ServiceName = serviceName });
				}

				return isRealTimeService;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
