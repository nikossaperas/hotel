using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Filters;
using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Framework.Common;
using Microsoft.AspNetCore.Identity;
using Framework.Models.Administration.AdministrationRequest;
using Framework.Models.Administration.AdministrationResponse;
using Microsoft.AspNetCore.Http;

namespace Api.Controllers
{
	[Route("[controller]")]
	public class AdministrationController : ControllerBase
	{
		private ILogger<AdministrationController> Logger { get; set; }
		private IIdentityService IdentityService { get; set; }

		public AdministrationController(IIdentityService identityService, ILogger<AdministrationController> logger)
		{
			IdentityService = identityService;
			Logger = logger;
		}
		[HttpPost, Route("CreateRole")]
		[Authorize(Enums.Role.Administrator)]
		public async Task<IActionResult> CreateRole([FromBody]  CreateRoleRequest createRoleRequest)
		{
			try
			{
				IdentityResult result = await this.IdentityService.CreateRole(createRoleRequest.RoleName);
				return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e => (object)e.Description).ToList() });
			}
			catch (Exception ex)
			{				
				return new JsonResult(new IdentityActionResponse { Succeeded = false, Errors = new List<object> { ex.GetType().ToString() } });
			}
		}

		[HttpPost, Route("AddUserInRole")]
		[Authorize(Enums.Role.Administrator)]
		public async Task<IActionResult> AddUserInRole([FromBody] AddUserInRoleRequest addUserInRoleRequest)
		{
			try
			{
				IdentityResult result = await this.IdentityService.AddUserInRole(addUserInRoleRequest.UserEmail,(Enums.Role)Enum.Parse(typeof(Enums.Role),addUserInRoleRequest.RoleName));
				return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e => (object)e.Description).ToList() });
			}
			catch (Exception ex)
			{				
				return new JsonResult(new IdentityActionResponse { Succeeded = false, Errors = new List<object> { ex.GetType().ToString() } });
			}
		}

		[HttpPost, Route("ActivateUser")]
		[Authorize(Enums.Role.Administrator)]
		public async Task<IActionResult> ActivateUser([FromBody]  ActivateUserRequest activateUserRequest)
		{
			try
			{
				IdentityResult result = await this.IdentityService.ActivateUser(activateUserRequest.UserEmail);
				return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e => (object)e.Description).ToList() });
			}
			catch (Exception ex)
			{				
				return new JsonResult(new IdentityActionResponse { Succeeded = false, Errors = new List<object> { ex.GetType().ToString() } });
			}
		}

		[HttpPost, Route("Register")]
		[Authorize(Enums.Role.Administrator)]
		public async Task<IActionResult> Register([FromBody] RegistrationRequest registrationRequest)
		{
			try
			{
				IdentityResult result = await this.IdentityService.Register(registrationRequest.Email, registrationRequest.Password);
				return new JsonResult(new IdentityActionResponse { Succeeded = result.Succeeded, Errors = result.Errors.Select(e=>(object)e.Description).ToList()});
			}
			catch (Exception ex)
			{			
				return new JsonResult(new IdentityActionResponse { Succeeded = false, Errors = new List<object> { ex.GetType().ToString() } });
			}
		}
	
		[HttpGet,Route("GetPartners")]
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
