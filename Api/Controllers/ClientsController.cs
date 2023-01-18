using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class ClientsController : Controller
    {
        [HttpGet]
        //[RequireHttps]
        [Route("Clients/AnatoliaHotel")]
        public IActionResult AnatoliaHotel()
        {
            ViewBag.ClientName = "Anatolia Hotel";
            ViewBag.ClientUrl = "https://saperasnikos-002-site1.itempurl.com/Reception/Login";
            return View("Client");
        }
    }
}

