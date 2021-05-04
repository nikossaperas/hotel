using Api.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Api.Configuration;
using Dapper;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using Framework.Common;
using Api.Services.InMemoryCache;
using Framework.Models;

namespace Api.Services.HotelServices
{
	public class HotelServicesConfiguration : IHotelServicesConfiguration
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private HotelConfigurationCache HotelConfigurationCache { get; set; }
		private ILogger<HotelServicesConfiguration> Logger { get; set; }

		public HotelServicesConfiguration(IOptionsSnapshot<ApiConfiguration> apiConfiguration, IInMemoryCache<HotelConfiguration> hotelConfigurationCache, ILogger<HotelServicesConfiguration> logger)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.HotelConfigurationCache = (HotelConfigurationCache)hotelConfigurationCache;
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

		public async Task<HotelConfiguration> GetConfiguration()
		{
			HotelConfiguration hotelConfiguration = this.HotelConfigurationCache.Get();
			
			if (hotelConfiguration == null)
			{
				Dictionary<string, bool> servicesConfigurationDictionary = new Dictionary<string, bool>();

				List<string> services = new List<string>{
				Enums.RoomServices.Breakfast.ToString(),
				Enums.RoomServices.Amenities.ToString(),
				Enums.RoomServices.ACOnDemand.ToString(),
				Enums.RoomServices.DoNotDisturb.ToString(),
				Enums.RoomServices.Meal.ToString(),
				Enums.RoomServices.WineConctailRequest.ToString(),
				Enums.HotelServices.Baggage.ToString(),
				Enums.HotelServices.EarlyCheckIn.ToString(),
				Enums.HotelServices.HotelShop.ToString(),
				Enums.HotelServices.LateCheckOut.ToString(),
				Enums.HotelServices.Sunbed.ToString(),
				Enums.HotelServices.Transfer.ToString()};

				foreach (string serviveName in services)
				{
					servicesConfigurationDictionary.Add(serviveName, await IsRealTimeService(serviveName));
				}

				hotelConfiguration = new HotelConfiguration { ServicesConfiguration = servicesConfigurationDictionary };

				this.HotelConfigurationCache.Set(hotelConfiguration);
			}

			return hotelConfiguration;
		}
	}
}
