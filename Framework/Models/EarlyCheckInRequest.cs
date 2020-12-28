namespace Framework.Models
{
	public class EarlyCheckInRequest : BasicServiceRequest
	{
        public EarlyCheckInRequest()
        {
	        
        }

        public EarlyCheckInRequest(BasicServiceRequest model) : base()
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
