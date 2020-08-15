using Api.Interfaces;
using System;
using Api.Services.InMemoryCache;
using Microsoft.Extensions.Logging;
using System.Data.SqlClient;
using Api.Configuration;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Dapper;
using System.Linq;
using Api.Helpers;
using Framework.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Services.MealMenu
{
	public class MealMenuService : IMealMenuService
	{
		MealMenuCache MealMenuCache;
		private ILogger<MealMenuService> Logger { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public MealMenuService(IFirebaseRestClientService firebaseRestClientService, IInMemoryCache<Framework.Models.MealMenu> mealMenuCache, ILogger<MealMenuService> logger)
		{
			using (var scope = AppDependencyResolver.Current.GetScope())
			{
				this.ApiConfiguration = (scope.ServiceProvider.GetService<IOptionsSnapshot<ApiConfiguration>>()).Value;
			}

			this.MealMenuCache = (MealMenuCache)mealMenuCache;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.Logger = logger;
		}

		public async Task Update(Framework.Models.MealMenu newMealMenu)
		{
			try
			{
				Framework.Models.MealMenu existingMenu = this.MealMenuCache.Get();
				var existingVersion = int.Parse(existingMenu.Version);
				newMealMenu.Version = (++existingVersion).ToString();

				await UpdateMealMenuToDB(newMealMenu);

				_ = Task.Run(async () => {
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

		private async Task UpdateMenuVersionToFirebase(Framework.Models.MealMenu newMealMenu)
		{
			string jsonPatch = "{" + $"\"Version\":{newMealMenu.Version}" + "}";

			await this.FirebaseRestClientService.UpdateCollectionItem(Utils.GetFirebaseMealMenuVersionCollectionPath(),jsonPatch);
		}

		private async Task UpdateMealMenuToDB(Framework.Models.MealMenu model)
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

		private async Task<Framework.Models.MealMenu> GetMealMenuFromDB()
		{
			Framework.Models.MealMenu mealMenu = null;

			using (var connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"Select * from Data 
					WHERE DataType = @MealMenu;";

				var mealMenuJson = (await connection.QueryAsync<string>(sqlStatement, param: new { @MealMenu = "MealMenu" })).FirstOrDefault();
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
			Framework.Models.MealMenu mealMenu = await GetMealMenuFromDB();

			if (mealMenu != null)
				this.MealMenuCache.Set(mealMenu);
		}
	}
}
