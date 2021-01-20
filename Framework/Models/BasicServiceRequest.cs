using Framework.Common;
using Framework.Interfaces;
using Framework.Models.Attributes;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(Enums.Role.PartnersAdministrator)]
	public class BasicServiceRequest : IRequestModel
	{
		public BasicServiceRequest()
		{

		}

		public string Key { get; set; }
		public long RequestTime { get; set; }
		public Enums.BasicServiceRequestsStatus Status { get; set; }
		public string UserIdentifier { get; set; }
		public string Id { get; set; }
		public string InstallationId { get; set; }
		public string ReservationCode { get; set; }
		public string ActionData { get; set; }
		public int RoomNumber { get; set; }
		public static class Factory
		{
			public static BasicServiceRequest FromFirebaseObject(string status, string key)
			{
				return new BasicServiceRequest
				{
					Key = key,
					Status = (Enums.BasicServiceRequestsStatus)int.Parse(status),
				};
			}
		}
	}
}
