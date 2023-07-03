using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Api.Filters;
using Framework.Common;
using System.Linq;
using System.Collections.Generic;

namespace Api.Controllers
{
    [Route("{hotelName}/[controller]")]
    public class ComplaintsController : MultitenantControllerBase
    {
        private IComplaintsService ComplaintsService { get; set; }

        public ComplaintsController(IComplaintsService complaintsService)
        {
            this.ComplaintsService = complaintsService;
        }

        [Route("NewComplaint")]
        [HttpPost]
        [Authorize(new[] { Enums.Role.MobileClient })]
        //[RequireHttps]
        public async Task<IActionResult> NewComplaint([FromBody] Complaint complaint)
        {
            try
            {
                bool result = await this.ComplaintsService.AddComplaint(complaint);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("RespondToComplaint")]
        [HttpPost]
        [Authorize(new[] { Enums.Role.PartnersAdministrator })]
        //[RequireHttps]
        public async Task<IActionResult> RespondToComplaint([FromBody] ComplaintResponse complaintResponse)
        {
            try
            {
                bool result = await this.ComplaintsService.RespondToComplaint(complaintResponse);
                return result ? (IActionResult)Ok() : Problem();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [Route("Complaints/All")]
        [HttpGet]
        [Authorize(new[] { Enums.Role.PartnersAdministrator })]
        //[RequireHttps]
        public async Task<IActionResult> GetAllComplaints()
        {
            try
            {
                List<Complaint> allComplaints = (await this.ComplaintsService.GetComplaints()).ToList();
                return Ok(allComplaints);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
