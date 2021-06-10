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
	public class HotelServicesConfigurationService : IHotelServicesConfigurationService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private HotelConfigurationCache HotelConfigurationCache { get; set; }
		private ISunbedService SunbedService { get; set; }
		private ILogger<HotelServicesConfigurationService> Logger { get; set; }

		public HotelServicesConfigurationService(IOptionsSnapshot<ApiConfiguration> apiConfiguration, ISunbedService sunbedService, IInMemoryCache<HotelConfiguration> hotelConfigurationCache, ILogger<HotelServicesConfigurationService> logger)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.SunbedService = sunbedService;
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

			if (hotelConfiguration != null)
				return hotelConfiguration;

			Dictionary<string, bool> servicesConfigurationDictionary = await GetServicesConfiguration();
			hotelConfiguration = new HotelConfiguration { ServicesConfiguration = servicesConfigurationDictionary };
			this.HotelConfigurationCache.Set(hotelConfiguration);

			return hotelConfiguration;
		}

		private async Task<Dictionary<string, bool>> GetServicesConfiguration()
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

			return servicesConfigurationDictionary;
		}

		public async Task<HotelConfiguration> GetConfigurationV2()
		{
			HotelConfiguration hotelConfiguration = this.HotelConfigurationCache.Get();

			if (hotelConfiguration != null)
				return hotelConfiguration;

			var servicesConfiguration = await GetServicesConfiguration();
			SunbedsConfiguration sundebServicesConfgiuration = await this.SunbedService.GetSunbedsConfiguration();
			HotelConfiguration hotelconfiguration =
				new HotelConfiguration
				{
					ServicesConfiguration = servicesConfiguration,
					SunbedsConfiguration = sundebServicesConfgiuration
				};

			this.HotelConfigurationCache.Set(hotelConfiguration);

			return hotelconfiguration;
		}
	}
}
