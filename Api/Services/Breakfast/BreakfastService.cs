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

namespace Api.Services.Breakfast
{
    public class BreakfastService : IBreakfastService
    {
        private BreakfastMenuCache BreakfastMenuCache { get; set; }
        private ILogger<BreakfastService> Logger { get; set; }
        private IFirebaseRestClientService FirebaseRestClientService { get; set; }
        private IKeyGenerator KeyGenerator { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private ApiConfiguration ApiConfiguration { get; set; }
        private IThreadSafetyGuard<string, BreakfastMenuUpdate> ThreadSafetyGuard { get; set; }
        //http://www.albahari.com/threading/part2.aspx#_ManualResetEvent
        private static ManualResetEvent MenuUpdateOperation { get; set; }

        static BreakfastService()
        {
            MenuUpdateOperation = new ManualResetEvent(true);
            //Open the gate
            MenuUpdateOperation.Set();
        }

        public BreakfastService(IWebHostEnvironment webHostEnvironment, IKeyGenerator keyGenerator, IInMemoryCache<BreakfastMenu> breakfastMenuCache, IThreadSafetyGuard<string, BreakfastMenuUpdate> threadSafetyGuard, ILogger<BreakfastService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration, IFirebaseRestClientService firebaseRestClientService)
        {
            this.ApiConfiguration = apiConfiguration.Value;
            this.FirebaseRestClientService = firebaseRestClientService;
            this.BreakfastMenuCache = (BreakfastMenuCache)breakfastMenuCache;
            this.ThreadSafetyGuard = threadSafetyGuard;
            this.WebHostEnvironment = webHostEnvironment;
            this.Logger = logger;
            this.KeyGenerator = keyGenerator;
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

                    BreakfastMenu existingMenu = this.BreakfastMenuCache.Get();
                    int existingVersion = int.Parse(existingMenu.Version);
                    BreakfastMenuCategoryModel existingMenuCategory = existingMenu.MenuCategories.FirstOrDefault(category => category.Id == newMenuItem.CategoryId);

                    if (existingMenuCategory == null)
                        throw new InvalidOperationException();

                    string filename = this.KeyGenerator.GetUniqueId();
                    newMenuItem.Image = filename;

                    existingMenuCategory.CategoryItems.Add(newMenuItem);
                    existingMenu.Version = (++existingVersion).ToString();

                    BreakfastMenu newMenu = existingMenu;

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

            await this.FirebaseRestClientService.UpdateCollectionItem(Utils.GetFirebaseBreakfastMenuVersionCollectionPath(), jsonPatch);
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
                            @Value = Newtonsoft.Json.JsonConvert.SerializeObject(model)
                        });
            }
        }

        private async Task<BreakfastMenu> GetBreakfastMenuFromDataBase()
        {
            BreakfastMenu breakfastMenu;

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

        public BreakfastMenu GetBreakfastMenu()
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

        public async Task<SubmitBreakfastRequestResult> SubmitBreakfastRequest(BreakfastRequest breakfastRequest)
        {
            try
            {
                //Wait until any update operation on the menu completes
                MenuUpdateOperation.WaitOne();

                string jsonString = JsonConvert.SerializeObject(breakfastRequest);

                //Check that every item in the request is available
                string breakfastVersion = this.BreakfastMenuCache.Get().Version;
                List<BreakfastMenuItemFlatModel> latestBreakfastMenuItems = this.BreakfastMenuCache.Get().ToBreakfastMenuItemFlatModels();

                bool allItemsAreAvailable = breakfastRequest.BasketItems.Select(basketItem => basketItem.Value.Id).All(id => latestBreakfastMenuItems.FirstOrDefault(s => s.Id == id)?.IsAvailable ?? false);

                if (allItemsAreAvailable)
                {
                    string reuestKey = await this.FirebaseRestClientService.CreateCollectionItem<BreakfastRequest>(Utils.GetFirebaseCollectionPath<BreakfastRequest>(), jsonString);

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
            BreakfastMenu mealMenu = await GetBreakfastMenuFromDataBase();

            if (mealMenu != null)
                this.BreakfastMenuCache.Set(mealMenu);
        }
    }
}
