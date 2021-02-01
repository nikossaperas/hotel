using Framework.Common;
using Framework.Models.Attributes;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator })]
	public class ACOnDemandRequest : BasicServiceRequest
	{
		public ACOnDemandRequest()
		{

		}

        public ACOnDemandRequest(BasicServiceRequest model) : base()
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
    }
}
