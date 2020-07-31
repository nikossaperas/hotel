using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;

namespace Api.Controllers
{

	public class ImagesController : ControllerBase
	{
		private readonly IWebHostEnvironment _webHostEnvironment;
		public ImagesController(IWebHostEnvironment webHostEnvironment)
		{
			_webHostEnvironment = webHostEnvironment;
		}

		//http://localhost:65195/HouseImages/Landscape_Anthos_1/100/1200/800
		[Route("HouseImages/{imageName}/{quality}/{width}/{height}")]
		[HttpGet]
		//[ResponseCache(VaryByQueryKeys = new []{ "imageName", "quality", "width", "height" }, CacheProfileName = "ImagesCacheProfile" )]
		public IActionResult GetHouseImage(string imageName, int quality, int width, int height)
		{	
			string contentRootPath = _webHostEnvironment.ContentRootPath;
			string imagePath = Path.Combine(contentRootPath, "Images", "Hotel",imageName);
			//var imagePath = System.Web.HttpContext.Current.Server.MapPath(string.Format("~/Images/Hotel/{0}/{1}.jpg", imageName));
			byte[] result = GetImage(imagePath + ".jpg", width, height);
			return File(result, "image/jpeg");		
		}


		private byte[] GetImage(string imagePath, int? width, int? height)
		{
			byte[] photoBytes = System.IO.File.ReadAllBytes(imagePath);
			var inStream = new MemoryStream(photoBytes);
			var outStream = new MemoryStream();

			if (width != null && height != null)
			{
				IImageFormat format;
				using (Image image = Image.Load(inStream, out format))
				{
					using (Image copy = image.Clone(x => x.Resize(new Size { Width = (int)width, Height = (int)height }).BackgroundColor(Color.FromRgb(27, 49, 71))))
					{
						copy.Save(outStream, format);
					}
			    }
			}
			else
			{
				IImageFormat format;
				using (Image image = Image.Load(inStream, out format))
				{
					using (Image copy = image.Clone(x => x.BackgroundColor(Color.FromRgb(27, 49, 71))))
					{
						copy.Save(outStream, format);
					}
				}
			}

			inStream.Dispose();
			return outStream.ToArray();			
		}
	}
}
