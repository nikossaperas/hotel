using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks; 
using Api.Filters;
using Framework.Common;

namespace Api.Controllers
{
	public class ComplaintsController : ControllerBase
	{
		private IComplaintsService ComplaintsService { get; set; }

		public ComplaintsController(IComplaintsService complaintsService)
		{
			this.ComplaintsService = complaintsService;
		}

		[Route("NewComplaint")]
		[HttpPost]
		[Authorize(new[] { Enums.Role.MobileClient })]
		[RequireHttps]
		public async Task<IActionResult> NewComplaint([FromBody] Complaint complaint)
		{
			try
			{
				await this.ComplaintsService.AddComplaint(complaint);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[Route("ReplyToComplaint")]
		[HttpPost]
		[Authorize(new[] { Enums.Role.PartnersAdministrator })]
		[RequireHttps]
		public async Task<IActionResult> ReplyToComplaint([FromBody] ComplaintResponse complaintResponse)
        {
            try
            {
				await this.ComplaintsService.ReplyToComplaint(complaintResponse);
				return Ok();
			}
			catch(Exception)
            {
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
        }        
	}
}
