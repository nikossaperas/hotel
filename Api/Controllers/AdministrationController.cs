using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Filters;
using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Framework.Common;
using Microsoft.AspNetCore.Identity;
using Framework.Models.Administration.AdministrationRequest;
using Framework.Models.Administration.AdministrationResponse;
using Microsoft.AspNetCore.Http;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class AdministrationController : MultitenantControllerBase
    {
        private IIdentityService IdentityService { get; set; }

        public AdministrationController(IHotelServicesConfigurationService hotelServicesConfigurationService)
        {
            IdentityService = hotelServicesConfigurationService.GetIdentityService();
        }

        [HttpPost, Route("CreateRole")]
        [Authorize(Enums.Role.Administrator)]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest createRoleRequest)
        {
            try
            {
                IdentityResult result = await this.IdentityService.CreateRole(createRoleRequest.RoleName);
                return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e => (object)e.Description).ToList() });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost, Route("AddUserInRole")]
        [Authorize(Enums.Role.Administrator)]
        public async Task<IActionResult> AddUserInRole([FromBody] AddUserInRoleRequest addUserInRoleRequest)
        {
            try
            {
                IdentityResult result = await this.IdentityService.AddUserInRole(addUserInRoleRequest.UserEmail, (Enums.Role)Enum.Parse(typeof(Enums.Role), addUserInRoleRequest.RoleName));
                return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e => (object)e.Description).ToList() });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost, Route("ActivateUser")]
        [Authorize(Enums.Role.Administrator)]
        public async Task<IActionResult> ActivateUser([FromBody] ActivateUserRequest activateUserRequest)
        {
            try
            {
                IdentityResult result = await this.IdentityService.ActivateUser(activateUserRequest.UserEmail);
                return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e => (object)e.Description).ToList() });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost, Route("Register")]
        [Authorize(Enums.Role.Administrator)]
        public async Task<IActionResult> Register([FromBody] RegistrationRequest registrationRequest)
        {
            try
            {
                IdentityResult result = await this.IdentityService.Register(registrationRequest.Email, registrationRequest.Password);
                return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e => (object)e.Description).ToList() });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet, Route("GetPartners")]
        [Authorize(Enums.Role.Administrator)]
        public async Task<IActionResult> GetPartners()
        {
            try
            {
                List<IdentityUser> result = await this.IdentityService.GetPartners();
                return new JsonResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
