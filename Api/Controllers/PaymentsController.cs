using Api.Filters;
using Api.Interfaces;
using Framework.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("[controller]")]
    public class PaymentsController :Controller
    {
        public PaymentsController()
        {

        }

        [HttpGet]
        [Route("PaymentsMonitor")]
        [Authorize(Enums.Role.PartnersAdministrator)]
        //[RequireHttps]
        public IActionResult PaymentsMonitor()
        {
            return View();
        }
    }
}

