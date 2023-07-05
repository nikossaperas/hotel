using Api.Configuration;
using Api.Interfaces;
using Api.Services.InMemoryCache;
using Autofac.Features.Indexed;
using Dapper;
using Framework.Common;
using Framework.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Api.Services.HotelShop
{
	public class HotelShopService : MultitenantServiceBase, IHotelShopService
    {
		private ILogger<HotelShopService> Logger { get; set; }
		private HotelShopProductsCache HotelShopProductsCache { get; set; }
		
		public HotelShopService(ILogger<HotelShopService> logger, IInMemoryCache<HotelShopProducts> hotelShopProductsCache, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.Logger = logger;
			this.HotelShopProductsCache = (HotelShopProductsCache)hotelShopProductsCache;
		}

		public async Task<HotelShopProducts> GetHotelShopProducts()
		{
			try
			{
				var hoteShopProducts = this.HotelShopProductsCache.Get();
				if (hoteShopProducts == null)
					await Start();

				return this.HotelShopProductsCache.Get();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task<HotelShopProducts> GetHotelShopProductsFromDatabase()
		{
			try
			{
				HotelShopProducts hotelShopProducts;

				using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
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

		public async Task Start()
		{
			HotelShopProducts hotelShopProducts = await GetHotelShopProductsFromDatabase();

			if (hotelShopProducts != null)
				this.HotelShopProductsCache.Set(hotelShopProducts);
		}
	}
}
