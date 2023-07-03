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
using System.Threading.Tasks;
using Dapper;
using Framework.Helpers;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using Newtonsoft.Json;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;

namespace Api.Services.MealMenu
{
    public class MealMenuService : MultitenantServiceBase, IMealMenuService
    {
        private MealMenuCache MealMenuCache { get; set; }
        private ILogger<MealMenuService> Logger { get; set; }
        private IFirebaseRestClientService FirebaseRestClientService { get; set; }
        private IKeyGenerator KeyGenerator { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

        public MealMenuService(IHotelServicesConfigurationService hotelServicesConfgiurationService, IWebHostEnvironment webHostEnvironment, IKeyGenerator keyGenerator, IInMemoryCache<Framework.Models.MealMenu> mealMenuCache, ILogger<MealMenuService> logger, IFirebaseRestClientService firebaseRestClientService, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.FirebaseRestClientService = firebaseRestClientService;
            this.MealMenuCache = (MealMenuCache)mealMenuCache;
            this.WebHostEnvironment = webHostEnvironment;
            this.Logger = logger;
            this.KeyGenerator = keyGenerator;
            this.HotelServicesConfigurationService = hotelServicesConfgiurationService;
        }

        public async Task Update(Framework.Models.MealMenu newMealMenu)
        {
            try
            {
                Framework.Models.MealMenu existingMenu = this.MealMenuCache.Get();
                int existingVersion = int.Parse(existingMenu.Version);
                newMealMenu.Version = (++existingVersion).ToString();

                await UpdateMealMenuToDatabase(newMealMenu);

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

        public async Task AddMealMenuItem(MealMenuItemModel newMenuItem)
        {
            try
            {
                Framework.Models.MealMenu existingMenu = this.MealMenuCache.Get();
                int existingVersion = int.Parse(existingMenu.Version);
                MealMenuCategoryModel existingMenuCategory = existingMenu.MenuCategories.FirstOrDefault(category => category.Id == newMenuItem.CategoryId);

                if (existingMenuCategory == null)
                    throw new InvalidOperationException();

                string filename = Utils.GetImageFileNameFromTitle(newMenuItem.Title);
                newMenuItem.Image = filename;

                existingMenuCategory.CategoryItems.Add(newMenuItem);
                existingMenu.Version = (++existingVersion).ToString();

                Framework.Models.MealMenu newMenu = existingMenu;

                await SaveImageToDisk(filename, newMenuItem.PhotoEncodedString);

                newMenuItem.PhotoEncodedString = string.Empty;

                await UpdateMealMenuToDatabase(newMenu);

                this.MealMenuCache.Set(newMenu);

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

        public async Task UpdateMealMenuCategories(IEnumerable<MealMenuCategoryModel> updatedMenuCategories)
        {
            try
            {
                Framework.Models.MealMenu existingMenu = this.MealMenuCache.Get();

                IEnumerable<MealMenuCategoryModel> newMenuCategories = updatedMenuCategories.Where(category => string.IsNullOrEmpty(category.Id));

                IEnumerable<MealMenuCategoryModel> removedCategories = existingMenu.MenuCategories.Where(existingCategory => !updatedMenuCategories.Any(updatedCategory => updatedCategory.Name == existingCategory.Name));

                //check if a category with the same name already exists (the new Categories will have no Id)
                bool newNameAlreadyExists = existingMenu.MenuCategories.Select(c => c.Name)
                                                            .Any(existingCateogryName => newMenuCategories.Select(newMenuCategory => newMenuCategory.Name)
                                                            .Any(newMenuCategoryName => newMenuCategoryName == existingCateogryName));

                if (newNameAlreadyExists)
                    throw new InvalidOperationException();

                //Remove any Categories
                existingMenu.MenuCategories.RemoveAll(i => removedCategories.Select(c => c.Name).Contains(i.Name));

                //Update the Ordering on the existing Cateogies
                IEnumerable<MealMenuCategoryModel> updatedExistingCatgories = updatedMenuCategories.Where(category => !string.IsNullOrEmpty(category.Id));
                foreach (MealMenuCategoryModel updatedExistingCatgory in updatedExistingCatgories)
                {
                    MealMenuCategoryModel matchingCategory = existingMenu.MenuCategories.FirstOrDefault(c => c.Id == updatedExistingCatgory.Id);
                    if (matchingCategory != null)
                        matchingCategory.Order = updatedExistingCatgory.Order;
                }

                //Add the new Categories
                foreach (MealMenuCategoryModel newMealMenuCategory in newMenuCategories)
                {
                    newMealMenuCategory.Id = this.KeyGenerator.GetUniqueId();
                    newMealMenuCategory.CategoryItems = new List<MealMenuItemModel>();
                    existingMenu.MenuCategories.Add(newMealMenuCategory);
                }

                existingMenu.MenuCategories.OrderBy(c => c.Order);

                Framework.Models.MealMenu newMenu = existingMenu;

                await UpdateMealMenuToDatabase(newMenu);

                this.MealMenuCache.Set(newMenu);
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
                string imagePath = contentRootPath + $"\\Images\\Meal\\{filename}.jpg";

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

        private async Task UpdateMenuVersionToFirebase(Framework.Models.MealMenu newMealMenu)
        {
            string jsonPatch = "{" + $"\"Version\":{newMealMenu.Version}" + "}";

            await this.FirebaseRestClientService.UpdateCollectionItem(Utils.GetFirebaseMealMenuVersionCollectionPath(this.HotelServicesConfigurationService.GetHotelConstants()), jsonPatch);
        }

        private async Task UpdateMealMenuToDatabase(Framework.Models.MealMenu model)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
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

            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement =
                    @"Select Value from Data 
					WHERE DataType = 'MealMenu';";

                string mealMenuJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
                mealMenu = Newtonsoft.Json.JsonConvert.DeserializeObject<Framework.Models.MealMenu>(mealMenuJson);
            }

            return mealMenu;
        }

        public async Task<Framework.Models.MealMenu> GetMealMenu()
        {
            try
            {
                var mealMenu = this.MealMenuCache.Get();
                if (mealMenu == null)
                    await Start();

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
