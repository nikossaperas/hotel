using Framework.Common;
using Framework.Interfaces;

namespace Framework.Models
{
	public class BasicServiceRequestModel : IRequestModel
	{
		public string Key { get; set; }
		public long RequestTime { get; set; }
		public Enums.ServiceRequestStatus Status { get; set; }
		public string UserIdentifier { get; set; }
		public string Id { get; set; }
		public string InstallationId { get; set; }
		public string ReservationCode { get; set; }
		public string ActionData { get; set; }
	}
}
