using Api.Interfaces;
using Framework.Models;
using System;  
using System.Threading.Tasks;
using Api.Configuration;
using Api.Services.InMemoryCache;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Data.SqlClient;

namespace Api.Services.Bar
{
	public class BarService : IBarService
	{
		private ILogger<BarService> Logger { get; set; }
		private BarProductsCache BarProductsCache { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public BarService(ILogger<BarService> logger,IInMemoryCache<BarProducts> barProductsCache, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
		{
			this.Logger = logger;
			this.ApiConfiguration = apiConfiguration.Value;
			this.BarProductsCache = (BarProductsCache)barProductsCache;
		}

		public BarProducts GetBarProducts()
		{
			try
			{
				return this.BarProductsCache.Get();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task Start()
		{
			BarProducts barProducts = await GetBarProductsFromDatabase();

			if (barProducts != null)
				this.BarProductsCache.Set(barProducts);
		}

		private async Task<BarProducts> GetBarProductsFromDatabase()
		{
			try
			{
				BarProducts barProducts;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					string sqlStatement =
						@"Select Value from Data 
					WHERE DataType = 'BarProducts';";

					string barProductsJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
					barProducts = JsonConvert.DeserializeObject<BarProducts>(barProductsJson);
				}

				return barProducts;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
