using System;
using System.Threading.Tasks;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	public class HotelServicesController : ControllerBase
	{
		private IHotelServices HotelServices { get; set; }

		public HotelServicesController(IHotelServices hotelServices)
		{
			this.HotelServices = hotelServices;
		}

		[Route("UpdateStatus/BasicService/{serviceType}/{requestKey}/{newStatus}/{partnerInstallationId}")]
		[HttpGet]
		[RequireHttps]
		public async Task<IActionResult> UpdateBasicServiceRequestStatus(string hotelServiceType, string requestKey, int newStatus, string partnerInstallationId)
		{
			try
			{
				bool result = await this.HotelServices.UpdateBasicServiceRequestStatus(hotelServiceType, requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
				return result ? (IActionResult)Ok() : Problem();
			}
			catch (UnauthorizedAccessException)
			{
				return StatusCode(StatusCodes.Status401Unauthorized);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}
	}
}
