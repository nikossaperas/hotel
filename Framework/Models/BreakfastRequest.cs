using Framework.Common;
using Framework.Models.Attributes;
using System.Collections.Generic;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator,Enums.Role.Chef })]
	public class BreakfastRequest : BasicServiceRequest
	{
		public Dictionary<string, BreakfastRequestBasketItem> BasketItems { get; set; }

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
		public string Notes { get; set; }
	}
}
