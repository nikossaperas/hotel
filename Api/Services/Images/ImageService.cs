using Api.Interfaces;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
using Microsoft.Extensions.Logging;
using System;
using SixLabors.ImageSharp.Memory;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using System.Collections.Generic;
using Framework.Helpers;
using Framework.Common;
using System.Threading.Tasks;
using System.Net.Http;

namespace Api.Services.Images
{
	public class ImageService : IImageService
	{
		private ILogger<ImageService> Logger { get; set; }
		private IWebHostEnvironment WebHostEnvironment { get; set; }
	
		public ImageService(ILogger<ImageService> logger, IWebHostEnvironment webHostEnvironment)
		{
			this.Logger = logger;
			this.WebHostEnvironment = webHostEnvironment;
			
			//https://docs.sixlabors.com/articles/imagesharp/memorymanagement.html
			//TODO: comment the line below and check memory consumption and performance again
			SixLabors.ImageSharp.Configuration.Default.MemoryAllocator = ArrayPoolMemoryAllocator.CreateWithModeratePooling();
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
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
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
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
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
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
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
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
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

		public void CacheImages()
		{
			//GetHouseImageUrl
			//GetBreakfastImageUrl
			//GetHotelShopProductImageUrl
			//GetBarProductImageUrl
			//GetMealImageUrl

			Func<string, Func<string, string>, List<string>> GetUrls = (imagesSubfolder, getUrlFunc) =>
			{
				string contentRootPath = WebHostEnvironment.ContentRootPath;
				string imagesDirectory = Path.Combine(contentRootPath, "Images", imagesSubfolder);
				return Directory.GetFiles(imagesDirectory).Select(Path.GetFileNameWithoutExtension).Select(getUrlFunc).ToList();
			};

			List<string> allUrls = new List<string>();
			foreach (int width in Enum.GetValues(typeof(Enums.ImageWidthRoundedDimensions)))
			{
				allUrls.AddRange(GetUrls("Meal", (fileName) => { return Urls.GetMealImageUrl(fileName, width, 0); }));
				allUrls.AddRange(GetUrls("Bar", (fileName) => { return Urls.GetBarProductImageUrl(fileName, width, 0); }));
				allUrls.AddRange(GetUrls("HotelShop", (fileName) => { return Urls.GetHotelShopProductImageUrl(fileName, width, 0); }));
				allUrls.AddRange(GetUrls("Breakfast", (fileName) => { return Urls.GetBreakfastImageUrl(fileName, width, 0); }));
			}

			foreach (int height in Enum.GetValues(typeof(Enums.ImageHeightRoundedDimensions)))
			{
				allUrls.AddRange(GetUrls("Meal", (fileName) => { return Urls.GetMealImageUrl(fileName, 0, height); }));
				allUrls.AddRange(GetUrls("Bar", (fileName) => { return Urls.GetBarProductImageUrl(fileName, 0, height); }));
				allUrls.AddRange(GetUrls("HotelShop", (fileName) => { return Urls.GetHotelShopProductImageUrl(fileName, 0, height); }));
				allUrls.AddRange(GetUrls("Breakfast", (fileName) => { return Urls.GetBreakfastImageUrl(fileName, 0, height); }));
				//allUrls.AddRange(GetUrls("Hotel", (fileName) => { return Urls.GetHouseImageUrl(fileName, 100, width, height); }));
			}

			Task.Run(async () =>
			{
				HttpClient httpClient = new HttpClient();
				try
				{
					//int totalSeconds = (int)Math.Ceiling((double)(60*60)*(1.8)); //1.5hours
					//int delayPerRequest = (int)Math.Ceiling((double)totalSeconds/allUrls.Count);
					//foreach (string url in allUrls)
					//{
						//check the cf-cache-status value on the header of the response
						//https://getfishtank.ca/blog/cloudflare-cdn-cf-cache-status-headers-explained
						//This will set the Cache status to MISS
						//await httpClient.GetAsync(url);
						//This will set the Cache status to HIT
						//HttpResponseMessage response = await httpClient.GetAsync(url);
						//if (response.Headers.Contains("cf-cache-status"))
						//{
					    //   string hit = response.Headers.GetValues("cf-cache-status").FirstOrDefault();
						//	if (hit != null && string.Equals(hit,"HIT",StringComparison.InvariantCultureIgnoreCase))
						//		this.Logger.LogInformation($"{url} cached");
						//}

						//await Task.Delay(TimeSpan.FromSeconds(delayPerRequest));
					//}
					//this.Logger.LogInformation("Cache Images completed");
				}
				catch(Exception ex)
				{
					this.Logger.LogError(ex,ex.Message);
				}
				finally
				{
					httpClient.Dispose();
				}
			});
		}
	}
}
