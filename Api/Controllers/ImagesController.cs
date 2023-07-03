using System;
using System.IO;
using Api.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class ImagesController : MultitenantControllerBase
    {
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private IImageService ImageService { get; set; }

        public ImagesController(IImageService imageService, IWebHostEnvironment webHostEnvironment)
        {
            this.ImageService = imageService;
            this.WebHostEnvironment = webHostEnvironment;
        }

        [Route("ECheckIn/IdentificationDocument/{filename}")]
        [HttpGet]
        public IActionResult GetIdentificationDocumentImages(string filename)
        {
            return StatusCode(StatusCodes.Status401Unauthorized);
        }

        [Route("ECheckIn/TermsOfService/{filename}")]
        [HttpGet]
        public IActionResult GetTermsOfServiceImages(string filename)
        {
            return StatusCode(StatusCodes.Status401Unauthorized);
        }

        //TODO: Add the tenant name on the file paths!
        //http://localhost:65195/HouseImages/Landscape_Anthos_1/100/1200/800
        [Route("HouseImages/{imageName}/{quality}/{width}/{height}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetHouseImage(string imageName, int quality, int width, int height)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Hotel", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg", width, height);
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        //http://localhost:65195/HouseImages/Landscape_Anthos_1
        [Route("HouseImages/{imageName}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetHouseImage(string imageName)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Hotel", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg");
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        //http://localhost:65195/HouseImages/Landscape_Anthos_1/100/1200/800
        [Route("MealImages/{imageName}/{width}/{height}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetMealImage(string imageName, int width, int height)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Meal", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg", width, height);
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        //http://localhost:65195/EventsImages/blabla
        [Route("EventsImages/{imageName}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetEventsImage(string imageName)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Events", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg");
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("BreakfastImages/{imageName}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetBreakfastImage(string imageName)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Breakfast", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg");
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("BreakfastImages/{imageName}/{width}/{height}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetBreakfastImage(string imageName, int width, int height)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Breakfast", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg", width, height);
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("HotelShopProductImages/{imageName}/{width}/{height}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetHotelShopProductImage(string imageName, int width, int height)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "HotelShop", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg", width, height);
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("BarProductImages/{imageName}/{width}/{height}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetBarProductImage(string imageName, int width, int height)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Bar", imageName);
                byte[] result = this.ImageService.GetImageWithoutBackground(imagePath + ".png", width, height);
                return File(result, "image/png");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("InfoItemsImages/{imageName}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetInfoItemImage(string imageName)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Information", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg");
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("InfoItemsImages/{imageName}/{width}/{height}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetInfoItemImage(string imageName, int width, int height)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "Information", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg", width, height);
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("ThingsToDoItemsImages/{imageName}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetThingsToDoItemImage(string imageName)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images", (string)ViewBag.hotelName, "ThingsToDo", imageName);
                byte[] result = this.ImageService.GetImage(imagePath + ".jpg");
                return File(result, "image/jpeg");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("GifImages/{imageName}/{width}/{height}")]
        [HttpGet]
        //[ResponseCache(VaryByQueryKeys = new[] { "*" }, CacheProfileName = "ImagesCacheProfile")]
        public IActionResult GetGifImage(string imageName, int width, int height)
        {
            try
            {
                string contentRootPath = WebHostEnvironment.ContentRootPath;
                string imagePath = Path.Combine(contentRootPath, "Images",(string)ViewBag.hotelName, "Gifs", imageName);
                byte[] result = this.ImageService.GetImageWithoutBackground(imagePath + ".gif", width, height);
                return File(result, "image/gif");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
