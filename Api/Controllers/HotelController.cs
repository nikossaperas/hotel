using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class HotelController : MultitenantControllerBase
    {
        private IStringLocalizer<HotelController> Localizer { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }

        public HotelController(IStringLocalizer<HotelController> localizer, IWebHostEnvironment webHostEnvironment)
        {
            Localizer = localizer;
            WebHostEnvironment = webHostEnvironment;
        }

        //TODO:Check these methods for multitenancy
        [HttpGet]
        [Route("literals")]
        public IActionResult Literals()
        {
            var houses = new List<House>();

            List<string> allImages = Directory
                .GetFiles(Path.Combine(WebHostEnvironment.ContentRootPath, "Images", (string)ViewBag.hotelName, "Hotel"))
                .Select(f => Path.GetFileNameWithoutExtension(f)).ToList();

            //Main
            var mainPage = new House();
            mainPage.Name = "Main";
            mainPage.Images = allImages.Where(i => i.Contains("Main")).ToList();

            //Anthos
            var AnthosHouse = new House();
            AnthosHouse.Name = "Anthos";
            AnthosHouse.GeneralDescription = Localizer["Anthos_House_General_Description"];
            AnthosHouse.Ammentities = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Anthos_House_Amentities_Json"]);
            AnthosHouse.GettingAround = Localizer["Anthos_House_Getting_Around"];
            AnthosHouse.GuestAccess = Localizer["Anthos_House_Guest_Access"];
            AnthosHouse.HouseAccessibility = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Anthos_House_House_Accessibility_Json"]);
            AnthosHouse.Neighborhood = Localizer["Anthos_House_Neighborhood"];
            AnthosHouse.SleepigArrangments = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Anthos_House_Sleeping_Arrangements_Json"]);
            AnthosHouse.TheSpace = Localizer["Anthos_House_The_Space"];
            AnthosHouse.Images = allImages.Where(i => i.Contains("Anthos")).OrderBy(i => int.Parse(i.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries).Last())).ToList();

            //Helios
            var HeliosHouse = new House();
            HeliosHouse.Name = "Helios";
            HeliosHouse.GeneralDescription = Localizer["Helios_House_General_Description"];
            HeliosHouse.Ammentities = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_Amentities_Json"]);
            HeliosHouse.GettingAround = Localizer["Helios_House_Getting_Around"];
            HeliosHouse.GuestAccess = Localizer["Helios_House_Guest_Access"];
            HeliosHouse.HouseAccessibility = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_House_Accessibility_Json"]);
            HeliosHouse.Neighborhood = Localizer["Helios_House_Neighborhood"];
            HeliosHouse.SleepigArrangments = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_Sleeping_Arrangements_Json"]);
            HeliosHouse.TheSpace = Localizer["Helios_House_The_Space"];
            HeliosHouse.Images = allImages.Where(i => i.Contains("Helios")).OrderBy(i => int.Parse(i.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries).Last())).ToList();

            //Faethon
            var FaethonHouse = new House();
            FaethonHouse.Name = "Faethon";
            FaethonHouse.GeneralDescription = Localizer["Faethon_House_General_Description"];
            FaethonHouse.Ammentities = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Helios_House_Amentities_Json"]);
            FaethonHouse.GettingAround = Localizer["Faethon_House_Getting_Around"];
            FaethonHouse.GuestAccess = Localizer["Faethon_House_Guest_Access"];
            FaethonHouse.HouseAccessibility = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Faethon_House_House_Accessibility_Json"]);
            FaethonHouse.Neighborhood = Localizer["Faethon_House_Neighborhood"];
            FaethonHouse.SleepigArrangments = Newtonsoft.Json.JsonConvert.DeserializeObject<Ammentities>(Localizer["Faethon_House_Sleeping_Arrangements_Json"]);
            FaethonHouse.TheSpace = Localizer["Faethon_House_The_Space"];
            FaethonHouse.Images = allImages.Where(i => i.Contains("Faethon")).OrderBy(i => int.Parse(i.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries).Last())).ToList();

            houses.Add(mainPage);
            houses.Add(AnthosHouse);
            houses.Add(HeliosHouse);
            houses.Add(FaethonHouse);

            return Json(houses);
        }
    }
}
