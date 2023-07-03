using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class PartnersController : MultitenantControllerBase
    {
        IPartnersService PartnersService { get; set; }

        public PartnersController(IPartnersService partnersService)
        {
            this.PartnersService = partnersService;
        }

        [Route("VerifyPartner/{email}/{password}/{installationId}")]
        [HttpGet]
        [RequireHttps] 
        public async Task<IActionResult> VerifyPartner(string email, string password, string installationId)
        {
            try
            {
                Authorization authorizationModel = await this.PartnersService.VerifyPartner(email, password, installationId);

                return new JsonResult(authorizationModel);
            }
            catch (UnauthorizedAccessException)
            {
                return new ContentResult { Content = null, StatusCode = StatusCodes.Status401Unauthorized };
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
