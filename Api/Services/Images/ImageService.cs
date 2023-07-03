using Api.Interfaces;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
using Microsoft.Extensions.Logging;
using System;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using System.Collections.Generic;
using Framework.Helpers;
using Framework.Common;
using System.Threading.Tasks;
using System.Net.Http;
using Dasync.Collections;
using Autofac.Features.Indexed;
using Framework.Interfaces;

namespace Api.Services.Images
{
    public class ImageService : MultitenantServiceBase, IImageService
    {
        private ILogger<ImageService> Logger { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

        public ImageService(ILogger<ImageService> logger, IWebHostEnvironment webHostEnvironment, IHotelServicesConfigurationService hotelServicesConfigurationService, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.Logger = logger;
            this.WebHostEnvironment = webHostEnvironment;
            this.HotelServicesConfigurationService = hotelServicesConfigurationService;
        }

        public byte[] GetImage(string imagePath, int? width = null, int? height = null)
        {
            try
            {
                byte[] photoBytes = File.ReadAllBytes(imagePath);
                MemoryStream inStream = new MemoryStream(photoBytes, 0, photoBytes.Length, true, true);
                MemoryStream outStream = new MemoryStream();

                if (width != null && height != null)
                {
                    IImageFormat format = Image.DetectFormat(inStream);
                    using (Image image = Image.Load(inStream))
                    {
                        if ((int)width > (int)height)
                        {
                            image.Mutate(x => x.Resize(new Size { Width = (int)width, Height = 0 }).BackgroundColor(Color.FromRgb(27, 49, 71)));
                            image.Save(outStream, format);
                        }
                        else
                        {
                            image.Mutate(x => x.Resize(new Size { Width = 0, Height = (int)height }).BackgroundColor(Color.FromRgb(27, 49, 71)));
                            image.Save(outStream, format);
                        }
                    }
                }
                else
                {
                    IImageFormat format = Image.DetectFormat(inStream);
                    using (Image image = Image.Load(inStream))
                    {
                        image.Mutate(x => x.BackgroundColor(Color.FromRgb(27, 49, 71)));
                        image.Save(outStream, format);
                    }
                }

                Array.Clear(photoBytes, 0, photoBytes.Length);

                ClearMemoryStream(inStream);
                inStream.Dispose();

                byte[] result = outStream.ToArray();

                ClearMemoryStream(outStream);
                outStream.Dispose();

                return result;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                GC.Collect();
            }
        }

        public byte[] GetImageWithoutBackground(string imagePath, int? width = null, int? height = null)
        {
            try
            {
                byte[] photoBytes = File.ReadAllBytes(imagePath);
                MemoryStream inStream = new MemoryStream(photoBytes, 0, photoBytes.Length, true, true);
                MemoryStream outStream = new MemoryStream();

                if (width != null && height != null)
                {
                    IImageFormat format = Image.DetectFormat(inStream);
                    using (Image image = Image.Load(inStream))
                    {
                        if ((int)width > (int)height)
                        {
                            image.Mutate(x => x.Resize(new Size { Width = (int)width, Height = 0 }));
                            image.Save(outStream, format);
                        }
                        else
                        {
                            image.Mutate(x => x.Resize(new Size { Width = 0, Height = (int)height }));
                            image.Save(outStream, format);
                        }
                    }
                }
                else
                {
                    IImageFormat format = Image.DetectFormat(inStream);
                    using (Image image = Image.Load(inStream))
                    {
                        image.Save(outStream, format);
                    }
                }

                Array.Clear(photoBytes, 0, photoBytes.Length);

                ClearMemoryStream(inStream);
                inStream.Dispose();

                byte[] result = outStream.ToArray();

                ClearMemoryStream(outStream);
                outStream.Dispose();

                return result;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                throw;
            }
            finally
            {
                GC.Collect();
            }
        }

        private void ClearMemoryStream(MemoryStream ms)
        {
            try
            {
                var buffer = ms.GetBuffer();
                Array.Clear(buffer, 0, buffer.Length);
                ms.Position = 0;
                ms.SetLength(0);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex.Message);
            }
        }

        public async Task CacheImages()
        {
            Func<string, Func<string, string>, List<string>> GetUrls = (imagesSubfolder, getUrlFunc) =>
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagesDirectory = Path.Combine(contentRootPath, "Images", TenantName, imagesSubfolder);
                return Directory.GetFiles(imagesDirectory).Select(Path.GetFileNameWithoutExtension).Select(getUrlFunc).ToList();
            };

            List<string> allUrls = new List<string>();
            foreach (int width in Enum.GetValues(typeof(Enums.ImageWidthRoundedDimensions)))
            {
                allUrls.AddRange(GetUrls("Meal", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetMealImageUrl(fileName, width, 0); }));
                allUrls.AddRange(GetUrls("Bar", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetBarProductImageUrl(fileName, width, 0); }));
                allUrls.AddRange(GetUrls("HotelShop", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetHotelShopProductImageUrl(fileName, width, 0); }));
                allUrls.AddRange(GetUrls("Breakfast", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetBreakfastImageUrl(fileName, width, 0); }));
            }

            foreach (int height in Enum.GetValues(typeof(Enums.ImageHeightRoundedDimensions)))
            {
                allUrls.AddRange(GetUrls("Meal", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetMealImageUrl(fileName, 0, height); }));
                allUrls.AddRange(GetUrls("Bar", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetBarProductImageUrl(fileName, 0, height); }));
                allUrls.AddRange(GetUrls("HotelShop", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetHotelShopProductImageUrl(fileName, 0, height); }));
                allUrls.AddRange(GetUrls("Breakfast", (fileName) => { return this.HotelServicesConfigurationService.GetHotelUrls().GetBreakfastImageUrl(fileName, 0, height); }));
            }

            HttpClient httpClient = new HttpClient();
            try
            {
                int groupsCount = 48;

                List<List<string>> allUrlsLists = Utils.SplitListIntoSubListsOfNSize(allUrls, (int)Math.Ceiling((decimal)(allUrls.Count / groupsCount)));

                //Sequesntial Batches of urls - Each Batch will make Maximum urlSubList.Count Requests(threads)
                int i = 0;
                foreach (List<string> urlsSubList in allUrlsLists)
                {
                    //this.Logger.LogInformation($"CDN Image Caching Processing Batch {i + 1}");
                    await urlsSubList.ParallelForEachAsync(async url => await httpClient.GetAsync(url), maxDegreeOfParallelism: 4);
                    TriggerGarbageCollection();
                    await Task.Delay(TimeSpan.FromSeconds(10));
                    i++;
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
            }
            finally
            {
                httpClient.Dispose();
            }
        }

        private void TriggerGarbageCollection()
        {
            GC.Collect();
        }
    }
}
