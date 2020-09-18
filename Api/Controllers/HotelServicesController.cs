using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Interfaces;
using Framework.Helpers;
using Framework.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers
{
	public class HotelServicesController : ControllerBase
	{
		private IHotelServices HotelServices { get; set; }
		private ILogger<HotelServicesController> Logger { get; set; }

		public HotelServicesController(IHotelServices hotelServices, ILogger<HotelServicesController> logger)
		{
			this.HotelServices = hotelServices;
			this.Logger = logger;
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


		[Route("UpdateStatus/MealRequest/{requestKey}/{newStatus}/{partnerInstallationId}")]
		[HttpGet]
		[RequireHttps]
		public async Task<IActionResult> UpdateMealRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
		{
			try
			{
				bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(MealRequest), requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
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

		[Route("UpdateStatus/TransferRequest/{requestKey}/{newStatus}/{partnerInstallationId}")]
		[HttpGet]
		[RequireHttps]
		public async Task<IActionResult> UpdateTransferRequestStatus(string requestKey, int newStatus, string partnerInstallationId)
		{
			try
			{
				bool result = await this.HotelServices.UpdateServiceRequestStatus(nameof(TransferRequest), requestKey, newStatus, partnerInstallationId, Request.Headers["FirebaseUserToken"]);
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
		
		[HttpPost]
		[Route("GetBaggageRequestsForRoomNumber")]
		public async Task<IActionResult> GetBaggageRequestsForRoomNumber([FromBody] BaggageRequest baggageRequest)
		{
			try
			{
				IRequestModel result = await this.HotelServices.GetTodaysAcceptedBaggageRequest(baggageRequest.RoomNumber.ToString());
				return new JsonResult(result);
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("CreateInProgressBaggageRequest")]
		public async Task<IActionResult> CreateInProgressBaggageRequest([FromBody] InProgressBaggageRequest inProgressBaggageRequest)
		{
			try
			{
				bool result = await this.HotelServices.CreateInProgressRequest<InProgressBaggageRequest>(inProgressBaggageRequest);
				return result ? (IActionResult)Ok() : Problem();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}


		[HttpPost]
		[Route("UpdateInProgressBaggageRequest")]
		public IActionResult UpdateInProgressBaggageRequest([FromBody] InProgressBaggageRequest baggageRequest)
		{
			try
			{
				//TODO: Update the baggage Request with lat and long to firebase!
				string currentDateTimeString = "baggageRequest Update on: " + Utils.GetGreeceLocalDateTime().ToString("dd/MM/yyyy HH:mm");
				string baggageLocation = " baggage Lat:" + baggageRequest.BaggageLat + "baggage Lng:" + baggageRequest.BaggageLng;
				this.Logger.LogInformation(currentDateTimeString + baggageLocation);
				return Ok();
			}
			catch (Exception)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}
		}

		[HttpPost]
		[Route("UpdateStatus/Error")]
		public IActionResult UpdateStatusError([FromBody] BaggageRequest baggageRequest)
		{
			this.Logger.LogInformation(baggageRequest.Key);
			return Ok();
		}
	}
}
