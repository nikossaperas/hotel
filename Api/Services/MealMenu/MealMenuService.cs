using Api.Interfaces;
using System;
using Api.Services.InMemoryCache;
using Microsoft.Extensions.Logging;
using System.Data.SqlClient;
using Api.Configuration;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Dapper;
using Framework.Helpers;

namespace Api.Services.MealMenu
{
	public class MealMenuService : IMealMenuService
	{
		MealMenuCache MealMenuCache;
		private ILogger<MealMenuService> Logger { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public MealMenuService(IInMemoryCache<Framework.Models.MealMenu> mealMenuCache, ILogger<MealMenuService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration, IFirebaseRestClientService firebaseRestClientService)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.MealMenuCache = (MealMenuCache)mealMenuCache;
			this.Logger = logger;
		}

		public async Task Update(Framework.Models.MealMenu newMealMenu)
		{
			try
			{
				Framework.Models.MealMenu existingMenu = this.MealMenuCache.Get();
				var existingVersion = int.Parse(existingMenu.Version);
				newMealMenu.Version = (++existingVersion).ToString();

				await UpdateMealMenuToDatabase(newMealMenu);

				// ReSharper disable once AssignmentIsFullyDiscarded
				_ = Task.Run(async () =>
				{
					await UpdateMenuVersionToFirebase(newMealMenu);
				});

				this.MealMenuCache.Set(newMealMenu);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task AddMealMenuItem(Framework.Models.MealMenuItem mealMenuItem)
		{
			try
			{
				//Get existing Menu
				//Get existing Version
				//Get the Category the item should be inserted
				Framework.Models.MealMenu existingMenu = this.MealMenuCache.Get();
				var existingVersion = int.Parse(existingMenu.Version);
				await Task.CompletedTask;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex,ex.Message);
				throw;
			}
		}

		private async Task UpdateMenuVersionToFirebase(Framework.Models.MealMenu newMealMenu)
		{
			string jsonPatch = "{" + $"\"Version\":{newMealMenu.Version}" + "}";

			await this.FirebaseRestClientService.UpdateCollectionItem(Utils.GetFirebaseMealMenuVersionCollectionPath(), jsonPatch);
		}

		private async Task UpdateMealMenuToDatabase(Framework.Models.MealMenu model)
		{
			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.ExecuteAsync("Update Data " +
						"SET Value = @Value" +
						" WHERE DataType = @DataType",
						new
						{
							@DataType = "MealMenu",
							@Value = Newtonsoft.Json.JsonConvert.SerializeObject(model)
						});
			}
		}

		private async Task<Framework.Models.MealMenu> GetMealMenuFromDataBase()
		{
			Framework.Models.MealMenu mealMenu;

			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"Select Value from Data 
					WHERE DataType = 'MealMenu';";

				var mealMenuJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
				mealMenu = Newtonsoft.Json.JsonConvert.DeserializeObject<Framework.Models.MealMenu>(mealMenuJson);
			}

			return mealMenu;
		}

		public Framework.Models.MealMenu GetMealMenu()
		{
			try
			{
				return this.MealMenuCache.Get();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task Start()
		{
			Framework.Models.MealMenu mealMenu = await GetMealMenuFromDataBase();

			if (mealMenu != null)
				this.MealMenuCache.Set(mealMenu);
		}
	}
}
