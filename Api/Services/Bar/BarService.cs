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
using Framework.Helpers;
using System.IO;
using System.Drawing;
using Microsoft.AspNetCore.Hosting;
using System.Drawing.Imaging;
using System.Linq;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;

namespace Api.Services.Bar
{
	public class BarService : MultitenantServiceBase, IBarService
	{
		private ILogger<BarService> Logger { get; set; }
		private BarProductsCache BarProductsCache { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }

		public BarService(IWebHostEnvironment webHostEnvironment, ILogger<BarService> logger, IInMemoryCache<BarProducts> barProductsCache, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.Logger = logger;
			this.BarProductsCache = (BarProductsCache)barProductsCache;
			this.WebHostEnvironment = webHostEnvironment;
		}

		public async Task<BarProducts> GetBarProducts()
		{
			try
			{
				var barProducts = this.BarProductsCache.Get();
				if (barProducts == null)
					await Start();
				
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

				using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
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

		public async Task Update(BarProducts barProducts)
		{
			try
			{
				BarProducts existingMenu = this.BarProductsCache.Get();

				if (existingMenu == null)
				{
					await Start();
					existingMenu = this.BarProductsCache.Get();
				}

				await UpdateBarProductsToDatabase(barProducts);

				this.BarProductsCache.Set(barProducts);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public async Task AddBarMenuMenuItem(BarProduct newbarProduct)
		{
			try
			{
				BarProducts existingMenu = this.BarProductsCache.Get();
				if (existingMenu == null)
				{
					await Start();
					existingMenu = this.BarProductsCache.Get();
				}

				BarProductCategory existingMenuCategory = existingMenu.ProductCategories.FirstOrDefault(category => category.Id == newbarProduct.CategoryId);
				if (existingMenuCategory == null)
					throw new InvalidOperationException();

				string filename = Utils.GetImageFileNameFromTitle(newbarProduct.Title);
				newbarProduct.Image = filename;
				await SaveImageToDisk(filename, newbarProduct.PhotoEncodedString);

				newbarProduct.PhotoEncodedString = string.Empty;

				existingMenuCategory.Products.Add(newbarProduct);

				await UpdateBarProductsToDatabase(existingMenu);

				this.BarProductsCache.Set(existingMenu);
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
				string imagePath = contentRootPath + $"\\Images\\Bar\\{filename}.jpg";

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

		private async Task UpdateBarProductsToDatabase(BarProducts model)
		{
			using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
			{
				await connection.ExecuteAsync("Update Data " +
						"SET Value = @Value" +
						" WHERE DataType = @DataType",
						new
						{
							@DataType = "BarProducts",
							@Value = JsonConvert.SerializeObject(model)
						});
			}
		}
	}
}
