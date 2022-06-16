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
using Microsoft.Extensions.Localization;
using Api.Controllers;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using System.Linq;

namespace Api.Services.HotelServices
{
	public class HotelServicesConfigurationService : IHotelServicesConfigurationService
	{
		private ApiConfiguration ApiConfiguration { get; set; }
		private HotelConfigurationCache HotelConfigurationCache { get; set; }
		private ISunbedService SunbedService { get; set; }
		private ILogger<HotelServicesConfigurationService> Logger { get; set; }
		private IStringLocalizer<HotelController> Localizer { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }

		public HotelServicesConfigurationService(IStringLocalizer<HotelController> localizer, IWebHostEnvironment webHostEnvironment, IOptionsSnapshot<ApiConfiguration> apiConfiguration, ISunbedService sunbedService, IInMemoryCache<HotelConfiguration> hotelConfigurationCache, ILogger<HotelServicesConfigurationService> logger)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.SunbedService = sunbedService;
			this.HotelConfigurationCache = (HotelConfigurationCache)hotelConfigurationCache;
			WebHostEnvironment = webHostEnvironment;
			this.Localizer = localizer;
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

		private async Task<int?> GetServiceLimit(string serviceName)
        {
			try
			{
				int? serviceRequestLimit;

				using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
				{
					await connection.OpenAsync();

					string sqlStatement = @"Select ServiceRequestLimit from ServcicesConfiguration WHERE ServiceName = @ServiceName;";

					serviceRequestLimit = await connection.QuerySingleOrDefaultAsync<int?>(sqlStatement, param: new { @ServiceName = serviceName });
				}

				return serviceRequestLimit;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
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
				Enums.RoomServices.Wine.ToString(),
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

		private async Task<Dictionary<string,int?>> GetServicesLimitsConfiguration()
        {
			Dictionary<string, int?> servicesLimitsConfigurationDictionary = new Dictionary<string, int?>();

			List<string> services = new List<string>{
				Enums.RoomServices.Breakfast.ToString(),
				Enums.RoomServices.Amenities.ToString(),
				Enums.RoomServices.ACOnDemand.ToString(),
				Enums.RoomServices.DoNotDisturb.ToString(),
				Enums.RoomServices.Meal.ToString(),
				Enums.RoomServices.Wine.ToString(),
				Enums.HotelServices.Baggage.ToString(),
				Enums.HotelServices.EarlyCheckIn.ToString(),
				Enums.HotelServices.HotelShop.ToString(),
				Enums.HotelServices.LateCheckOut.ToString(),
				Enums.HotelServices.Sunbed.ToString(),
				Enums.HotelServices.Transfer.ToString()};

			foreach (string serviveName in services)
			{
				servicesLimitsConfigurationDictionary.Add(serviveName, await GetServiceLimit(serviveName));
			}

			return servicesLimitsConfigurationDictionary;
		}

		private List<House> GetRoomTypesConfiguration()
		{
			var houses = new List<House>();

			List<string> allImages = Directory
				.GetFiles(Path.Combine(WebHostEnvironment.ContentRootPath, "Images", "Hotel"))
				.Select(f => Path.GetFileNameWithoutExtension(f)).ToList();

			//Anthos
			var AnthosHouse = new House();
			AnthosHouse.Name = Enums.RoomTypes.Anthos.ToString();
			AnthosHouse.GeneralDescription = Localizer["Anthos_House_General_Description"];
			AnthosHouse.Ammentities = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Anthos_House_Amentities_Json"]);
			AnthosHouse.GettingAround = Localizer["Anthos_House_Getting_Around"];
			AnthosHouse.GuestAccess = Localizer["Anthos_House_Guest_Access"];
			AnthosHouse.HouseAccessibility = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Anthos_House_House_Accessibility_Json"]);
			AnthosHouse.Neighborhood = Localizer["Anthos_House_Neighborhood"];
			AnthosHouse.SleepigArrangments = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Anthos_House_Sleeping_Arrangements_Json"]);
			AnthosHouse.TheSpace = Localizer["Anthos_House_The_Space"];
			AnthosHouse.Images = allImages.Where(i => i.Contains("Anthos")).OrderBy(i => int.Parse(i.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries).Last())).ToList();

			//Helios
			var HeliosHouse = new House();
			HeliosHouse.Name = Enums.RoomTypes.Helios.ToString();
			HeliosHouse.GeneralDescription = Localizer["Helios_House_General_Description"];
			HeliosHouse.Ammentities = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_Amentities_Json"]);
			HeliosHouse.GettingAround = Localizer["Helios_House_Getting_Around"];
			HeliosHouse.GuestAccess = Localizer["Helios_House_Guest_Access"];
			HeliosHouse.HouseAccessibility = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_House_Accessibility_Json"]);
			HeliosHouse.Neighborhood = Localizer["Helios_House_Neighborhood"];
			HeliosHouse.SleepigArrangments = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_Sleeping_Arrangements_Json"]);
			HeliosHouse.TheSpace = Localizer["Helios_House_The_Space"];
			HeliosHouse.Images = allImages.Where(i => i.Contains("Helios")).OrderBy(i => int.Parse(i.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries).Last())).ToList();

			//Faethon
			var FaethonHouse = new House();
			FaethonHouse.Name = Enums.RoomTypes.Faethon.ToString();
			FaethonHouse.GeneralDescription = Localizer["Faethon_House_General_Description"];
			FaethonHouse.Ammentities = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_Amentities_Json"]);
			FaethonHouse.GettingAround = Localizer["Faethon_House_Getting_Around"];
			FaethonHouse.GuestAccess = Localizer["Faethon_House_Guest_Access"];
			FaethonHouse.HouseAccessibility = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Faethon_House_House_Accessibility_Json"]);
			FaethonHouse.Neighborhood = Localizer["Faethon_House_Neighborhood"];
			FaethonHouse.SleepigArrangments = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Faethon_House_Sleeping_Arrangements_Json"]);
			FaethonHouse.TheSpace = Localizer["Faethon_House_The_Space"];
			FaethonHouse.Images = allImages.Where(i => i.Contains("Faethon")).OrderBy(i => int.Parse(i.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries).Last())).ToList();

			houses.Add(AnthosHouse);
			houses.Add(HeliosHouse);
			houses.Add(FaethonHouse);

			return houses;
		}

		private HotelShopConfiguration GetHotelShopConfiguration()
		{
			return new HotelShopConfiguration { HotelShopEnabled = false };
		}

		private HotelBarConfiguration GetHotelBarConfiguration()
		{
			return new HotelBarConfiguration { BarOpeningHour = 21, BarOpeningMinutes = 00, BarClosingHour = 01, BarClosingMinutes = 00 };
		}

		private PaymentConfiguration GetPaymentConfiguration()
		{
			return new PaymentConfiguration{ UseBiometrics = true };
		}

		public async Task<HotelConfiguration> GetConfiguration()
		{
			HotelConfiguration hotelConfiguration = this.HotelConfigurationCache.Get();

			if (hotelConfiguration != null)
				return hotelConfiguration;

			var servicesConfiguration = await GetServicesConfiguration();
			var servicesLimitsConfiguration = await GetServicesLimitsConfiguration();
			var roomtypesConfiguration = GetRoomTypesConfiguration();
			var sundebServicesConfgiuration = await this.SunbedService.GetSunbedsConfiguration();
			var hotelShopConfiguration = GetHotelShopConfiguration();
			var hotelBarConfiguration = GetHotelBarConfiguration();
			var paymentConfiguration = GetPaymentConfiguration();

			HotelConfiguration hotelconfiguration =
				new HotelConfiguration
				{
					RoomTypesConfiguration = roomtypesConfiguration,
					ServicesConfiguration = servicesConfiguration,
					ServicesLimitsConfiguration = servicesLimitsConfiguration,
					SunbedsConfiguration = sundebServicesConfgiuration,
					HotelShopConfiguration = hotelShopConfiguration,
					HotelBarConfiguration = hotelBarConfiguration,
					PaymentConfiguration = paymentConfiguration
				};

			this.HotelConfigurationCache.Set(hotelConfiguration);

			return hotelconfiguration;
		}
	}
}
