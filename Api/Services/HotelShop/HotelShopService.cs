using Api.Configuration;
using Api.Interfaces;
using Dapper;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Api.Services.HotelShop
{
	public class HotelShopService : IHotelShopService
	{
		private ILogger<HotelShopService> Logger { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public HotelShopService(ILogger<HotelShopService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
		{
			this.Logger = logger;
			this.ApiConfiguration = apiConfiguration.Value;
		}

		public async Task<HotelShopProducts> GetHotelShopProducts()
		{
			try
			{
				HotelShopProducts hotelShopProducts;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					string sqlStatement =
						@"Select Value from Data 
					WHERE DataType = 'HotelShopProducts';";

					string hotelShopProductsJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
					hotelShopProducts = JsonConvert.DeserializeObject<HotelShopProducts>(hotelShopProductsJson);
				}

				return hotelShopProducts;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
