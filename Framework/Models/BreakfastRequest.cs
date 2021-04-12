using Framework.Common;
using Framework.Interfaces;
using Framework.Models.Attributes;
using System.Collections.Generic;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator, Enums.Role.Chef })]
	public class BreakfastRequest : IRequestModel
	{
		public string Id { get; set; }
		public string Key { get; set; }
		public long RequestTime { get; set; }
		public string InstallationId { get; set; }
		public Dictionary<string, BreakfastRequestBasketItem> BasketItems { get; set; }
		public Enums.BasicServiceRequestsStatus Status { get; set; }
		public string Notes { get; set; }
		public string RoomNumber { get; set; }
		public string ReservationCode { get; set; }
		public string UserIdentifier { get; set; }

		public BreakfastRequest()
		{

		}

		public BreakfastRequest(BasicServiceRequest model) : base()
		{

		}
	}
	public class BreakfastRequestBasketItem
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public int Quantity { get; set; }
	}
}
