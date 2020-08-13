using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
	public class PartnersController : ControllerBase
	{
		IPartnersService PartnersService { get; set; }

		public PartnersController(IPartnersService partnersService)
		{
			this.PartnersService = partnersService;
		}

		[Route("VerifyPartner/{email}/{installationId}")]
		[HttpGet]
		//[RequireHttps]
		public async Task<IActionResult> VerifyPartner(string email, string installationId)
		{
			try
			{
				AuthorizationModel authorizationModel = await this.PartnersService.VerifyPartner(email, installationId);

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
