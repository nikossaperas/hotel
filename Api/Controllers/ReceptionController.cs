using System;
using System.Linq;
using System.Threading.Tasks;
using Api.Filters;
using Api.Interfaces;
using FluentValidation.Results;
using Framework.Common;
using Framework.Models.Administration.ReceptionRequest;
using Framework.Models.Administration.ReceptionResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class ReceptionController : MultitenantControllerBase
    {
        private IIdentityService IdentityService { get; set; }

        public ReceptionController(IHotelServicesConfigurationService hotelServicesConfigurationService)
        {
            this.IdentityService = hotelServicesConfigurationService.GetIdentityService();
        }

        [HttpGet]
        [Route("LogIn")]
        //[RequireHttps] 
        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        [Route("RequestLogIn")]
        //[RequireHttps]
        public async Task<IActionResult> LogIn([FromBody] ReceptionLogInRequest logInRequest)
        {
            try
            {
                ReceptionLogInRequestValidator validator = new ReceptionLogInRequestValidator();
                ValidationResult validationResult = validator.Validate(logInRequest);

                if (validationResult.Errors.Any())
                {
                    ReceptionLogInResponse loginResult = new ReceptionLogInResponse
                    {
                        Success = false,
                        PartnerToken = string.Empty,
                        ErrorMessage = validationResult.Errors.First().ErrorMessage
                    };

                    return Json(loginResult);
                }
                else
                {
                    ReceptionLogInResponse loginResult = await this.IdentityService.Login(logInRequest.Email, logInRequest.Password);
                    return Json(loginResult);
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        [Route("Menu")]
        //[RequireHttps]
        [Authorize(Enums.Role.PartnersAdministrator)]
        public IActionResult Menu()
        {
            return View();
        }
    }
}
