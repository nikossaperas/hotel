using Api.Interfaces;
using System;
using Api.Services.InMemoryCache;
using Microsoft.Extensions.Logging;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Api.Configuration;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Dapper;
using Framework.Helpers;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;

namespace Api.Services.BreakfastMenu
{
	public class BreakfastMenuService: IBreakfastMenuService
	{
		private BreakfastMenuCache BreakfastMenuCache { get; set; }
		private ILogger<BreakfastMenuService> Logger { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private IKeyGenerator KeyGenerator { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		public BreakfastMenuService(IWebHostEnvironment webHostEnvironment, IKeyGenerator keyGenerator, IInMemoryCache<Framework.Models.BreakfastMenu> breakfastMenuCache, ILogger<BreakfastMenuService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration, IFirebaseRestClientService firebaseRestClientService)
		{
			this.ApiConfiguration = apiConfiguration.Value;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.BreakfastMenuCache = (BreakfastMenuCache)breakfastMenuCache;
			this.WebHostEnvironment = webHostEnvironment;
			this.Logger = logger;
			this.KeyGenerator = keyGenerator;
		}

		public async Task Update(Framework.Models.BreakfastMenu newBreakfastMenu)
		{
			try
			{
				Framework.Models.BreakfastMenu existingMenu = this.BreakfastMenuCache.Get();
				int existingVersion = int.Parse(existingMenu.Version);
				newBreakfastMenu.Version = (++existingVersion).ToString();

				await UpdateBreakfastMenuToDatabase(newBreakfastMenu);

				_ = Task.Run(async () =>
				{
					await UpdateMenuVersionToFirebase(newBreakfastMenu);
				});

				this.BreakfastMenuCache.Set(newBreakfastMenu);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task AddBreakfastMenuItem(BreakfastMenuItemModel newMenuItem)
		{
			try
			{
				Framework.Models.BreakfastMenu existingMenu = this.BreakfastMenuCache.Get();
				int existingVersion = int.Parse(existingMenu.Version);
				BreakfastMenuCategoryModel existingMenuCategory = existingMenu.MenuCategories.FirstOrDefault(category => category.Id == newMenuItem.CategoryId);

				if (existingMenuCategory == null)
					throw new InvalidOperationException();

				string filename = this.KeyGenerator.GetUniqueId();
				newMenuItem.Image = filename;

				existingMenuCategory.CategoryItems.Add(newMenuItem);
				existingMenu.Version = (++existingVersion).ToString();

				Framework.Models.BreakfastMenu newMenu = existingMenu;

				await SaveImageToDisk(filename, newMenuItem.PhotoEncodedString);

				newMenuItem.PhotoEncodedString = string.Empty;

				await UpdateBreakfastMenuToDatabase(newMenu);

				this.BreakfastMenuCache.Set(newMenu);

				_ = Task.Run(async () =>
				{
					await UpdateMenuVersionToFirebase(newMenu);
				});
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task SaveImageToDisk(string filename, string photoEncodedString)
		{
			if (string.IsNullOrWhiteSpace(photoEncodedString))
				return;

			byte[] data = Convert.FromBase64String(photoEncodedString);

			Image bitmap;
			using (MemoryStream inStream = new MemoryStream(data))
			{
				bitmap = Image.FromStream(inStream);
			}

			try
			{
				string contentRootPath = this.WebHostEnvironment.ContentRootPath;
				string imagePath = contentRootPath + $"\\Images\\Breakfast\\{filename}.jpg";

				using (MemoryStream memory = new MemoryStream())
				{
					Bitmap copy = new Bitmap(bitmap);
					copy.Save(memory, ImageFormat.Jpeg);

					memory.Position = 0;
					byte[] image = new byte[memory.Length + 1];
					memory.Read(image, 0, image.Length);

					using (FileStream fs = new FileStream(imagePath, FileMode.Create, FileAccess.ReadWrite))
					{
						await fs.WriteAsync(image, 0, image.Length);
					}

					copy.Dispose();
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
			finally
			{
				bitmap.Dispose();
			}
		}

		private async Task UpdateMenuVersionToFirebase(Framework.Models.BreakfastMenu newBreakfastMenu)
		{
			string jsonPatch = "{" + $"\"Version\":{newBreakfastMenu.Version}" + "}";

			await this.FirebaseRestClientService.UpdateCollectionItem(Utils.GetFirebaseBreakfastMenuVersionCollectionPath(), jsonPatch);
		}

		private async Task UpdateBreakfastMenuToDatabase(Framework.Models.BreakfastMenu model)
		{
			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.ExecuteAsync("Update Data " +
						"SET Value = @Value" +
						" WHERE DataType = @DataType",
						new
						{
							@DataType = "BreakfastMenu",
							@Value = Newtonsoft.Json.JsonConvert.SerializeObject(model)
						});
			}
		}

		private async Task<Framework.Models.BreakfastMenu> GetBreakfastMenuFromDataBase()
		{
			Framework.Models.BreakfastMenu breakfastMenu;

			using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.OpenAsync();

				string sqlStatement =
					@"Select Value from Data 
					WHERE DataType = 'BreakfastMenu';";

				string mealMenuJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
				breakfastMenu = Newtonsoft.Json.JsonConvert.DeserializeObject<Framework.Models.BreakfastMenu>(mealMenuJson);
			}

			return breakfastMenu;
		}

		public Framework.Models.BreakfastMenu GetBreakfastMenu()
		{
			try
			{
				return this.BreakfastMenuCache.Get();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task Start()
		{
			Framework.Models.BreakfastMenu mealMenu = await GetBreakfastMenuFromDataBase();

			if (mealMenu != null)
				this.BreakfastMenuCache.Set(mealMenu);
		}
	}
}
