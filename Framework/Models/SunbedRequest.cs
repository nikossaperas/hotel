using Framework.Common;
using Framework.Interfaces;
using Framework.Models.Attributes;
using Newtonsoft.Json;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator })]
	public class SunbedRequest : BasicServiceRequest, IThreadSafeRequest, IAggregateRootEntity
	{
		public string SunbedNumber { get; set; }
		public Enums.SunbedRequestTimeInterval TimeInterval { get; set; }
		public string Day { get; set; }

		public SunbedRequest()
		{

		}

		//TODO: Remove this ctr?
		//public SunbedRequest(BasicServiceRequest model) : base()
		//{
		//	this.ActionData = model.ActionData;
		//	this.Id = model.Id;
		//	this.InstallationId = model.InstallationId;
		//	this.Key = model.Key;
		//	this.RequestTime = model.RequestTime;
		//	this.ReservationCode = model.ReservationCode;
		//	this.RoomNumber = model.RoomNumber;
		//	this.Status = model.Status;
		//	this.UserIdentifier = model.UserIdentifier;
		//}

		[JsonIgnore]
		public string LockId => this.Day;

		public SunbedRequest Clone()
		{
			return new SunbedRequest
			{
				ActionData = this.ActionData,
				Day = this.Day,
				Id = this.Id,
				InstallationId = this.InstallationId,
				Key = this.Key,
				RequestTime = this.RequestTime,
				ReservationCode = this.ReservationCode,
				RoomNumber = this.RoomNumber,
				Status = this.Status,
				SunbedNumber = this.SunbedNumber,
				TimeInterval = this.TimeInterval,
				UserIdentifier = this.UserIdentifier
			};
		}		
	}	
}
