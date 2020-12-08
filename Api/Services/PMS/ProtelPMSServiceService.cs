using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProtelService;

namespace Api.Services.PMS
{
	public class ProtelPMSServiceService : IPMSService
	{
		private ILogger<ProtelPMSServiceService> Logger { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }

		private const string GetReservationsSOAPAction = "OTA_ReadRQ";

		public ProtelPMSServiceService(IOptionsSnapshot<ApiConfiguration> configuration, ILogger<ProtelPMSServiceService> logger)
		{
			this.Logger = logger;
			this.ApiConfiguration = configuration.Value;
		}

		public async Task<List<Reservation>> GetReservations(DateTime datetime)
		{
			try
			{
				ProtelPMSClient proxy = new ProtelPMSClient(ProtelApiSyncServicePortTypeClient.EndpointConfiguration.ProtelApiSyncServiceHttpsSoap12Endpoint, this.ApiConfiguration.Settings.PmsSettings.ProtelSettings.AuthorizationToken, GetReservationsSOAPAction);

				OTA_ReadRQReadRequestsHotelReadRequestSelectionCriteria selectionCreCriteria = new OTA_ReadRQReadRequestsHotelReadRequestSelectionCriteria();

				OTA_ReadRQ readRequest = new OTA_ReadRQ
				{
					ReadRequests =
						new OTA_ReadRQReadRequests
						{
							Items = new object[]
							{
								new OTA_ReadRQReadRequestsHotelReadRequest
								{
									SelectionCriteria = selectionCreCriteria
								}
							}
						},
					POS = new SourceType[]
					{
						new SourceType
						{
							RequestorID = new SourceTypeRequestorID
							{
								Type = "10",
								Instance = this.ApiConfiguration.Settings.PmsSettings.ProtelSettings
									.HotelId,
								ID_Context = "R.T. Mechanics"
							}
						}
					},
					CorrelationID = Guid.NewGuid().ToString()
				};


				OTA_ReadRQResponse readResponse = await proxy.OTA_ReadRQAsync(readRequest);

				List<Reservation> reservationRequests = new List<Reservation>();

				if (readResponse.OTA_ResRetrieveRS.Items != null && readResponse.OTA_ResRetrieveRS.Items.Length > 0)
				{
					string reservationId = null;

					foreach (var item in readResponse.OTA_ResRetrieveRS.Items)
					{
						if (item is HotelReservationType hotelReservation)
						{
							reservationId = hotelReservation.UniqueID.FirstOrDefault()?.ID_Context;

							DateTime reservationCheckInDate = default(DateTime);
							DateTime reservationCheckOutDate = default(DateTime);
							string reservationEmail;
							
							List<string> roomIds = new List<string>();
							if (hotelReservation.RoomStays != null && hotelReservation.RoomStays.Length > 0)
							{
								foreach (RoomStaysTypeRoomStay roomStay in hotelReservation.RoomStays)
								{
									reservationCheckInDate = DateTime.ParseExact(roomStay.TimeSpan.Start, "dd-MM-yyyy", CultureInfo.InvariantCulture);
									reservationCheckOutDate = DateTime.ParseExact(roomStay.TimeSpan.End, "dd-MM-yyyy", CultureInfo.InvariantCulture);

									foreach (RoomTypeType room in roomStay.RoomTypes)
									{
										roomIds.Add(room.RoomID);
									}
								}
							}

							List<CustomerTypeEmail> customerTypeMails = hotelReservation.ResGuests.SelectMany(res => res.Profiles.SelectMany(pr => pr.Profile.Customer?.Email)).ToList();
							reservationEmail = customerTypeMails.FirstOrDefault(em => !string.IsNullOrEmpty(em.Value))?.Value;

							if (reservationCheckInDate != default(DateTime) &&
							    reservationCheckOutDate != default(DateTime) &&
							    !string.IsNullOrEmpty(reservationEmail))
							{
								foreach (string roomId in roomIds)
								{
									Reservation newReservation = new Reservation
									{
										CheckInDate = reservationCheckInDate,
										CheckOutDate = reservationCheckOutDate,
										RoomNumber = roomId,
										EMail = reservationEmail
									};

									//TODO:Generate the NewReservationId from the KeyGeneratorService, replace the last chars from the reservationId variable and then add dashes to create the final reseravtion code
									//newReservation.ReservationCode = 

									reservationRequests.Add(newReservation);
								}
							}
						}
					}
				}

				return reservationRequests;

				//var ota_HotelResRQ = new OTA_HotelResRQ();
				//var htng_ReadRQ = new HTNG_ReadRQ();
				//HTNG_ReadRQResponse sd = await proxy.HTNG_ReadRQAsync(readRequest);
				//OTA_HotelResRQResponse response = await proxy.OTA_HotelResRQAsync(readRequest);
				//response.OTA_HotelResRS.
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				return null;
			}
		}
	}

	public class ProtelPMSClient : ProtelApiSyncServicePortTypeClient
	{
		public ProtelPMSClient(ProtelApiSyncServicePortTypeClient.EndpointConfiguration endpointConfiguration, string authorizationToken, string soapAction) : base(endpointConfiguration)
		{
			var headers = new Dictionary<string, string>
			{
				["Content-Type"] = "application/soap+xml",
				["Authorization"] = $"Bearer {authorizationToken}",
				["SOAPAction"] = soapAction,
				["CorrelationID"] = Guid.NewGuid().ToString()
			};

			var behaviour = new AddHttpHeaderMessageEndpointBehavior(headers);

			Endpoint.EndpointBehaviors.Add(behaviour);
		}
	}

	public class AddHttpHeaderMessageEndpointBehavior : IEndpointBehavior
	{
		private IClientMessageInspector HttpHeaderMessageInspector;

		public AddHttpHeaderMessageEndpointBehavior(Dictionary<string, string> headers)
		{
			HttpHeaderMessageInspector = new HttpHeaderMessageInspector(headers);
		}

		public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{

		}

		public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
			clientRuntime.ClientMessageInspectors.Add(HttpHeaderMessageInspector);
		}

		public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
		{

		}

		public void Validate(ServiceEndpoint endpoint)
		{

		}
	}

	public class HttpHeaderMessageInspector : IClientMessageInspector
	{
		private Dictionary<string, string> Headers;

		public HttpHeaderMessageInspector(Dictionary<string, string> headers)
		{
			Headers = headers;
		}

		public void AfterReceiveReply(ref Message reply, object correlationState)
		{

		}

		public object BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			// ensure the request header collection exists
			if (request.Properties.Count == 0 || request.Properties[HttpRequestMessageProperty.Name] == null)
			{
				request.Properties.Add(HttpRequestMessageProperty.Name, new HttpRequestMessageProperty());
			}

			// get the request header collection from the request
			WebHeaderCollection headersCollection = ((HttpRequestMessageProperty)request.Properties[HttpRequestMessageProperty.Name]).Headers;

			// add our headers
			foreach (var header in Headers)
			{
				headersCollection[header.Key] = header.Value;
			}

			return null;
		}
	}
}
