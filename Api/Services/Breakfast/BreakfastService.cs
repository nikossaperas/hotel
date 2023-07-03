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
using System.Threading;
using Api.Helpers.Concurrency;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Globalization;
using Autofac.Features.Indexed;
using Framework.Common;
using Framework.Interfaces;

namespace Api.Services.Breakfast
{
    public class BreakfastService : MultitenantServiceBase, IBreakfastService
    {
        private BreakfastMenuCache BreakfastMenuCache { get; set; }
        private ILogger<BreakfastService> Logger { get; set; }
        private IFirebaseRestClientService FirebaseRestClientService { get; set; }
        private IKeyGenerator KeyGenerator { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private IThreadSafetyGuard<string, BreakfastMenuUpdate> ThreadSafetyGuard { get; set; }
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }
        //http://www.albahari.com/threading/part2.aspx#_ManualResetEvent
        private static ManualResetEvent MenuUpdateOperation { get; set; }

        static BreakfastService()
        {
            MenuUpdateOperation = new ManualResetEvent(true);
            //Open the gate
            MenuUpdateOperation.Set();
        }

        public BreakfastService(IHotelServicesConfigurationService hotelServicesConfigurationService, IWebHostEnvironment webHostEnvironment, IKeyGenerator keyGenerator, IInMemoryCache<BreakfastMenu> breakfastMenuCache, IThreadSafetyGuard<string, BreakfastMenuUpdate> threadSafetyGuard, ILogger<BreakfastService> logger, IFirebaseRestClientService firebaseRestClientService, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.FirebaseRestClientService = firebaseRestClientService;
            this.BreakfastMenuCache = (BreakfastMenuCache)breakfastMenuCache;
            this.ThreadSafetyGuard = threadSafetyGuard;
            this.WebHostEnvironment = webHostEnvironment;
            this.Logger = logger;
            this.KeyGenerator = keyGenerator;
            this.HotelServicesConfigurationService = hotelServicesConfigurationService;
        }

        public async Task Update(BreakfastMenu newBreakfastMenu)
        {
            using IDisposable access = await this.ThreadSafetyGuard.Admit(new BreakfastMenuUpdate());
            {
                try
                {
                    //Close the gate so that any thread calling WaitOne need to wait
                    MenuUpdateOperation.Reset();

                    BreakfastMenu existingMenu = this.BreakfastMenuCache.Get();

                    if (existingMenu == null)
                    {
                        await Start();
                        existingMenu = this.BreakfastMenuCache.Get();
                    }

                    int existingVersion = int.Parse(existingMenu.Version);
                    newBreakfastMenu.Version = (++existingVersion).ToString();

                    SetMenuCategoriesVersions(oldBreakfastMenu: this.BreakfastMenuCache.Get(), newBreakfastMenu: newBreakfastMenu);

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
                finally
                {
                    //Re Open the gate if no more Breakfast Updates are waiting
                    if (!(this.ThreadSafetyGuard.WaitingThreads >= 1))
                        MenuUpdateOperation.Set();
                }
            }
        }

        public async Task AddBreakfastMenuItem(BreakfastMenuItemModel newMenuItem)
        {
            using IDisposable access = await this.ThreadSafetyGuard.Admit(new BreakfastMenuUpdate());
            {
                try
                {
                    //Close the gate so that any thread calling WaitOne need to wait
                    MenuUpdateOperation.Reset();

                    string filename = Utils.GetImageFileNameFromTitle(newMenuItem.Title);
                    newMenuItem.Image = filename;
                    await SaveImageToDisk(filename, newMenuItem.PhotoEncodedString);

                    BreakfastMenu existingMenu = this.BreakfastMenuCache.Get();
                    if (existingMenu == null)
                    {
                        await Start();
                        existingMenu = this.BreakfastMenuCache.Get();
                    }

                    int existingVersion = int.Parse(existingMenu.Version);

                    BreakfastMenuCategoryModel existingMenuCategory = existingMenu.MenuCategories.FirstOrDefault(category => category.Id == newMenuItem.CategoryId);

                    if (existingMenuCategory == null)
                        throw new InvalidOperationException();

                    int existingCategoryVersion = int.Parse(existingMenuCategory.Version);

                    existingMenuCategory.CategoryItems.Add(newMenuItem);
                    existingMenuCategory.Version = (++existingCategoryVersion).ToString();
                    existingMenu.Version = (++existingVersion).ToString();

                    newMenuItem.PhotoEncodedString = string.Empty;

                    await UpdateBreakfastMenuToDatabase(existingMenu);

                    this.BreakfastMenuCache.Set(existingMenu);

                    _ = Task.Run(async () =>
                    {
                        await UpdateMenuVersionToFirebase(existingMenu);
                    });
                }
                catch (Exception ex)
                {
                    this.Logger.LogError(ex, ex.Message);
                    throw;
                }
                finally
                {
                    //Re Open the gate if no more Breakfast Updates are waiting
                    if (!(this.ThreadSafetyGuard.WaitingThreads >= 1))
                        MenuUpdateOperation.Set();
                }
            }
        }

        public async Task AddBreakfastCategoryPhoto(BreakfastMenuCategoryModel categoryModel)
        {
            try
            {
                string filename = Utils.GetImageFileNameFromTitle(categoryModel.Name);
                await SaveImageToDisk(filename, categoryModel.PhotoEncodedString);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
        }

        public async Task UpdateBreakfastMenuCategories(IEnumerable<BreakfastMenuCategoryModel> updatedMenuCategories)
        {
            using IDisposable access = await this.ThreadSafetyGuard.Admit(new BreakfastMenuUpdate());
            {
                try
                {
                    //Close the gate so that any thread calling WaitOne need to wait
                    MenuUpdateOperation.Reset();

                    BreakfastMenu existingMenu = this.BreakfastMenuCache.Get();

                    int existingVersion = int.Parse(existingMenu.Version);

                    IEnumerable<BreakfastMenuCategoryModel> newMenuCategories = updatedMenuCategories.Where(category => string.IsNullOrEmpty(category.Id));

                    IEnumerable<BreakfastMenuCategoryModel> removedCategories = existingMenu.MenuCategories.Where(existingCategory => !updatedMenuCategories.Any(updatedCategory => updatedCategory.Name == existingCategory.Name));

                    //check if a category with the same name already exists (the new Categories will have no Id)
                    bool newNameAlreadyExists = existingMenu.MenuCategories.Select(c => c.Name)
                                                                .Any(existingCateogryName => newMenuCategories.Select(newMenuCategory => newMenuCategory.Name)
                                                                .Any(newMenuCategoryName => newMenuCategoryName == existingCateogryName));
                    if (newNameAlreadyExists)
                        throw new InvalidOperationException();

                    //Remove any Categories
                    existingMenu.MenuCategories.RemoveAll(i => removedCategories.Select(c => c.Name).Contains(i.Name));

                    //Update the Ordering on the existing Cateogies
                    IEnumerable<BreakfastMenuCategoryModel> updatedExistingCatgories = updatedMenuCategories.Where(category => !string.IsNullOrEmpty(category.Id));
                    foreach (BreakfastMenuCategoryModel updatedExistingCatgory in updatedExistingCatgories)
                    {
                        BreakfastMenuCategoryModel matchingCategory = existingMenu.MenuCategories.FirstOrDefault(c => c.Id == updatedExistingCatgory.Id);
                        if (matchingCategory != null)
                            matchingCategory.Order = updatedExistingCatgory.Order;
                    }

                    //Add the new Categories
                    foreach (BreakfastMenuCategoryModel newMealMenuCategory in newMenuCategories)
                    {
                        newMealMenuCategory.Id = this.KeyGenerator.GetUniqueId();
                        newMealMenuCategory.CategoryItems = new List<BreakfastMenuItemModel>();
                        newMealMenuCategory.Version = "0";
                        existingMenu.MenuCategories.Add(newMealMenuCategory);
                    }

                    existingMenu.MenuCategories.OrderBy(c => c.Order);
                    existingMenu.Version = (++existingVersion).ToString();

                    await UpdateBreakfastMenuToDatabase(existingMenu);

                    this.BreakfastMenuCache.Set(existingMenu);

                    _ = Task.Run(async () =>
                    {
                        await UpdateMenuVersionToFirebase(existingMenu);
                    });
                }
                catch (Exception ex)
                {
                    this.Logger.LogError(ex, ex.Message);
                    throw;
                }
                finally
                {
                    //Re Open the gate if no more Breakfast Updates are waiting
                    if (!(this.ThreadSafetyGuard.WaitingThreads >= 1))
                        MenuUpdateOperation.Set();
                }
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

        private async Task UpdateMenuVersionToFirebase(BreakfastMenu newBreakfastMenu)
        {
            string jsonPatch = "{" + $"\"Version\":{newBreakfastMenu.Version}" + "}";

            await this.FirebaseRestClientService.UpdateCollectionItem(Utils.GetFirebaseBreakfastMenuVersionCollectionPath(this.HotelServicesConfigurationService.GetHotelConstants()), jsonPatch);
        }

        private void SetMenuCategoriesVersions(BreakfastMenu oldBreakfastMenu, BreakfastMenu newBreakfastMenu)
        {
            foreach (BreakfastMenuCategoryModel category in newBreakfastMenu.MenuCategories)
            {
                BreakfastMenuCategoryModel oldCategory = oldBreakfastMenu.MenuCategories.FirstOrDefault(c => c.Id == category.Id);

                string currentVersion = oldCategory?.Version;
                string nextVersion;
                if (string.IsNullOrEmpty(currentVersion))
                {
                    nextVersion = "1";
                }
                else
                {
                    string oldCategoryJsonString = JsonConvert.SerializeObject(oldCategory.CategoryItems, new JsonSerializerSettings { Culture = CultureInfo.InvariantCulture });
                    string newCategoryJsonString = JsonConvert.SerializeObject(category.CategoryItems, new JsonSerializerSettings { Culture = CultureInfo.InvariantCulture });
                    if (oldCategoryJsonString != newCategoryJsonString)
                    {
                        nextVersion = (int.Parse(currentVersion) + 1).ToString();
                    }
                    else
                    {
                        nextVersion = currentVersion;
                    }
                }

                category.Version = nextVersion;
            }
        }

        private async Task UpdateBreakfastMenuToDatabase(BreakfastMenu model)
        {
            using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.ExecuteAsync("Update Data " +
                        "SET Value = @Value" +
                        " WHERE DataType = @DataType",
                        new
                        {
                            @DataType = "BreakfastMenu",
                            @Value = JsonConvert.SerializeObject(model)
                        });
            }
        }

        private async Task<BreakfastMenu> GetBreakfastMenuFromDataBase()
        {
            try
            {
                BreakfastMenu breakfastMenu;

                using (SqlConnection connection = new SqlConnection(this.ApiConfiguration.Settings.ConnectionStrings.RTHotelConnectionString))
                {
                    await connection.OpenAsync();

                    string sqlStatement =
                        @"Select Value from Data 
					WHERE DataType = 'BreakfastMenu';";

                    string mealMenuJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
                    breakfastMenu = JsonConvert.DeserializeObject<BreakfastMenu>(mealMenuJson);
                }

                return breakfastMenu;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<BreakfastMenu> GetBreakfastMenu()
        {
            try
            {
                var breakfastMenu = this.BreakfastMenuCache.Get();
                if (breakfastMenu == null)
                    await Start();

                return this.BreakfastMenuCache.Get();
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<SubmitBreakfastRequestResult> SubmitBreakfastRequest(BreakfastRequest breakfastRequest)
        {
            try
            {
                //Wait until any update operation on the menu completes
                //Comments: The thread is been blocked - async support is possible
                //https://stackoverflow.com/questions/18756354/wrapping-manualresetevent-as-awaitable-task
                //https://github.com/StephenCleary/AsyncEx
                MenuUpdateOperation.WaitOne();

                string jsonString = JsonConvert.SerializeObject(breakfastRequest);

                //Check that every item in the request is available
                string breakfastVersion = this.BreakfastMenuCache.Get().Version;
                List<BreakfastMenuItemFlatModel> latestBreakfastMenuItems = this.BreakfastMenuCache.Get().ToBreakfastMenuItemFlatModels();

                bool allItemsAreAvailable = breakfastRequest.BasketItems.Select(basketItem => basketItem.Value.Id).All(id => latestBreakfastMenuItems.FirstOrDefault(s => s.Id == id)?.IsAvailable ?? false);

                if (allItemsAreAvailable)
                {
                    string reuestKey = await this.FirebaseRestClientService.CreateCollectionItem<BreakfastRequest>(Utils.GetFirebaseCollectionPath<BreakfastRequest>(this.HotelServicesConfigurationService.GetHotelConstants()), jsonString);

                    //Check the version if after the post on firebase the menu has been updated
                    if (breakfastVersion != this.BreakfastMenuCache.Get().Version)
                    {
                        return new SubmitBreakfastRequestResult { Key = null, MenuChanged = true };
                    }

                    return new SubmitBreakfastRequestResult { Key = reuestKey, MenuChanged = false };
                }
                else
                {
                    return new SubmitBreakfastRequestResult { Key = null, MenuChanged = true };
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task Start()
        {
            BreakfastMenu breakfastMenu = await GetBreakfastMenuFromDataBase();

            if (breakfastMenu != null)
                this.BreakfastMenuCache.Set(breakfastMenu);
        }
    }
}
