using Framework.Common;
using Framework.Interfaces;
using Framework.Models.Attributes;
using Newtonsoft.Json.Linq;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator, Enums.Role.Driver })]
	public class TransferRequest : IRequestModel
	{
		public TransferRequest()
		{

		}

		public string Key { get; set; }

		public long RequestTime { get; set; }

		public string Id { get; set; }

		public string InstallationId { get; set; }

		public string PickUpLat { get; set; }

		public string PickUpLng { get; set; }

		public string DestinationLat { get; set; }

		public string DestinationLng { get; set; }

		public string ScheduleTime { get; set; }

		public string InProgressKey { get; set; }
		
		public string ClientLocation { get; set; }

		public string DriverLocation { get; set; }

		public string ReservationCode { get; set; }

		public string PartnerInstallationId { get; set; }

		public string PickUpAddress { get; set; }

		public string DestinationAddress { get; set; }

		public Enums.TransferRequestStatus Status { get; set; }

		public string Total { get; set; }

		public JToken PaymentInfo { get; set; }

		public string UserIdentifier { get; set; }
		public int RoomNumber { get; set; }

		public string Payment3DSecureRedirectUrl { get; set; } = "";
	}
}
