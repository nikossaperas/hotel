using Framework.Common;
using Framework.Interfaces;
using Framework.Models.Attributes;
using static Framework.Common.Enums;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator })]
	public class SunbedRequest : BasicServiceRequest, IThreadSafeRequest, IAggregateRootEntity
	{
		public string SunbedNumber { get; set; }
		public SunbedRequestTimeInterval SunbedRequestTimeInterval { get; set; }
		public string Day { get; set; }

		public SunbedRequest()
		{

		}

		public SunbedRequest(BasicServiceRequest model) : base()
		{
			this.ActionData = model.ActionData;
			this.Id = model.Id;
			this.InstallationId = model.InstallationId;
			this.Key = model.Key;
			this.RequestTime = model.RequestTime;
			this.ReservationCode = model.ReservationCode;
			this.RoomNumber = model.RoomNumber;
			this.Status = model.Status;
			this.UserIdentifier = model.UserIdentifier;
		}

		public string LockId => this.Day;
	}
}
